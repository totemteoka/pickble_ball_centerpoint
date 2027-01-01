package pickle.phone;

import android.app.Activity;
import android.util.Log;
import com.google.firebase.FirebaseApp;
import com.google.firebase.messaging.FirebaseMessaging;

/** Thông báo đẩy từ Firebase. Máy chỉ đăng ký khi người chơi bật Lời nhắc, theo chủ đề "news" và "news_<ngôn ngữ>"; tắt thì xoá mã máy. */
public class Push {
    public static void set(Activity a, boolean on, String lang, String old) {
        if (FirebaseApp.getApps(a).isEmpty()) { Log.w("PicklePush", "no config"); return; } FirebaseMessaging m = FirebaseMessaging.getInstance(); m.setAutoInitEnabled(on);
        if (!on) { m.deleteToken(); return; }
        Bell.channel(a); m.subscribeToTopic("news").addOnCompleteListener(t -> Log.i("PicklePush", t.isSuccessful() ? "ready" : "failed " + t.getException()));
        if (!old.isEmpty() && !old.equals(lang)) m.unsubscribeFromTopic("news_" + old); m.subscribeToTopic("news_" + lang);
    }
}
