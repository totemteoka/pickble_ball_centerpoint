package pickle.phone;

import android.app.Activity;
import android.os.Handler;
import android.os.Looper;
import android.os.SystemClock;
import com.google.android.gms.ads.AdError;
import com.google.android.gms.ads.AdRequest;
import com.google.android.gms.ads.FullScreenContentCallback;
import com.google.android.gms.ads.LoadAdError;
import com.google.android.gms.ads.MobileAds;
import com.google.android.gms.ads.RequestConfiguration;
import com.google.android.gms.ads.interstitial.InterstitialAd;
import com.google.android.gms.ads.interstitial.InterstitialAdLoadCallback;
import com.google.android.gms.ads.rewarded.RewardedAd;
import com.google.android.gms.ads.rewarded.RewardedAdLoadCallback;
import com.google.android.ump.ConsentInformation;
import com.google.android.ump.ConsentRequestParameters;
import com.google.android.ump.UserMessagingPlatform;
import java.util.concurrent.ConcurrentLinkedQueue;

/** Quảng cáo AdMob. Hỏi đồng ý trước (UMP), được phép mới khởi động và tải. Kết quả xếp hàng thành chữ để Ads.cs đọc ở luồng của game: open, reward, shut, fail. */
public class Ads {
    static final int POP = 0, GIFT = 1; static final long FRESH = 55 * 60 * 1000L;   // Google bỏ quảng cáo tải quá một tiếng
    static final ConcurrentLinkedQueue<String> out = new ConcurrentLinkedQueue<>(); static final Handler ui = new Handler(Looper.getMainLooper());
    static final String[] ids = new String[2]; static final int[] misses = new int[2]; static final boolean[] busy = new boolean[2]; static final long[] at = new long[2];
    static final Object[] ad = new Object[2]; static final boolean[] have = new boolean[2]; static volatile boolean choices; static boolean asked, on; static Activity act;

    public static String next() { String s = out.poll(); return s == null ? "" : s; }
    public static boolean choices() { return choices; }

    public static void start(Activity a, String pop, String gift) {
        a.runOnUiThread(() -> {
            act = a; if (asked) return; asked = true; ids[POP] = pop; ids[GIFT] = gift; ConsentInformation c = UserMessagingPlatform.getConsentInformation(a);
            c.requestConsentInfoUpdate(a, new ConsentRequestParameters.Builder().build(),
                () -> UserMessagingPlatform.loadAndShowConsentFormIfRequired(a, e -> { if (e != null) android.util.Log.w("PickleAds", "consent " + e.getMessage()); settle(c); }),
                e -> { android.util.Log.w("PickleAds", "consent " + e.getMessage()); settle(c); });
            settle(c);   // lần trước đã trả lời rồi thì không phải đợi mạng
        });
    }

    static void settle(ConsentInformation c) {
        choices = c.getPrivacyOptionsRequirementStatus() == ConsentInformation.PrivacyOptionsRequirementStatus.REQUIRED; if (on || !c.canRequestAds()) return; on = true;
        MobileAds.setRequestConfiguration(new RequestConfiguration.Builder().setMaxAdContentRating(RequestConfiguration.MAX_AD_CONTENT_RATING_PG).build());
        new Thread(() -> MobileAds.initialize(act.getApplicationContext(), s -> ui.post(() -> { load(POP); load(GIFT); }))).start();
    }

    /** Người chơi đổi ý về quảng cáo: bảng của Google, mở từ Cài đặt. */
    public static void choose(Activity a) { a.runOnUiThread(() -> UserMessagingPlatform.showPrivacyOptionsForm(a, e -> settle(UserMessagingPlatform.getConsentInformation(a)))); }

    public static boolean ready(int k) {
        synchronized (ad) { if (have[k] && SystemClock.elapsedRealtime() - at[k] < FRESH) return true; if (!have[k]) return false; have[k] = false; ad[k] = null; } ui.post(() -> load(k)); return false;
    }

    static void load(int k) {
        if (busy[k] || have[k] || act == null) return; busy[k] = true; AdRequest r = new AdRequest.Builder().build();
        if (k == POP) InterstitialAd.load(act.getApplicationContext(), ids[k], r, new InterstitialAdLoadCallback() {
            @Override public void onAdLoaded(InterstitialAd x) { keep(POP, x); } @Override public void onAdFailedToLoad(LoadAdError e) { miss(POP, e); }
        }); else RewardedAd.load(act.getApplicationContext(), ids[k], r, new RewardedAdLoadCallback() {
            @Override public void onAdLoaded(RewardedAd x) { keep(GIFT, x); } @Override public void onAdFailedToLoad(LoadAdError e) { miss(GIFT, e); }
        });
    }
    static void keep(int k, Object x) { synchronized (ad) { ad[k] = x; have[k] = true; at[k] = SystemClock.elapsedRealtime(); } busy[k] = false; misses[k] = 0; android.util.Log.i("PickleAds", "ready " + k); }
    /** Hết quảng cáo hoặc mất mạng: thử lại thưa dần, 30 giây tới 16 phút. */
    static void miss(int k, LoadAdError e) { busy[k] = false; android.util.Log.w("PickleAds", "load " + k + " " + e.getCode() + " " + e.getMessage()); ui.postDelayed(() -> load(k), 30000L << Math.min(5, misses[k]++)); }

    public static void show(Activity a, int k) {
        a.runOnUiThread(() -> {
            Object x; synchronized (ad) { x = ad[k]; ad[k] = null; have[k] = false; } if (x == null) { out.add("fail"); load(k); return; }
            FullScreenContentCallback cb = new FullScreenContentCallback() {
                @Override public void onAdShowedFullScreenContent() { out.add("open"); }
                @Override public void onAdDismissedFullScreenContent() { out.add("shut"); load(k); }
                @Override public void onAdFailedToShowFullScreenContent(AdError e) { out.add("fail"); load(k); }
            };
            if (k == POP) { InterstitialAd i = (InterstitialAd) x; i.setFullScreenContentCallback(cb); i.show(a); } else { RewardedAd g = (RewardedAd) x; g.setFullScreenContentCallback(cb); g.show(a, w -> out.add("reward")); }
        });
    }
}
