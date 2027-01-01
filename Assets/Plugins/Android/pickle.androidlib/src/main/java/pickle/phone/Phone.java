package pickle.phone;

import android.app.Activity;
import android.app.AlarmManager;
import android.app.NotificationManager;
import android.app.PendingIntent;
import android.content.ClipData;
import android.content.Context;
import android.content.Intent;
import android.net.Uri;
import android.os.Build;
import android.os.VibrationEffect;
import android.os.Vibrator;
import com.google.android.play.core.review.ReviewManager;
import com.google.android.play.core.review.ReviewManagerFactory;

/** Chia sẻ ảnh và hẹn lời nhắc, gọi từ Phone.cs. */
public class Phone {
    public static void share(Activity a, String text) {
        Uri u = Uri.parse("content://" + a.getPackageName() + ".pickle/share.png");
        Intent i = new Intent(Intent.ACTION_SEND).setType("image/png").putExtra(Intent.EXTRA_STREAM, u).putExtra(Intent.EXTRA_TEXT, text).addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
        i.setClipData(ClipData.newRawUri("", u)); a.startActivity(Intent.createChooser(i, null));
    }

    /** Gửi lời mời kèm link, không kèm ảnh. */
    public static void invite(Activity a, String text) { a.startActivity(Intent.createChooser(new Intent(Intent.ACTION_SEND).setType("text/plain").putExtra(Intent.EXTRA_TEXT, text), null)); }

    /** Rung theo cú đánh: 0 nhẹ, 1 vừa, 2 mạnh. Máy không có mô-tơ rung thì thôi. */
    public static void buzz(Activity a, int k) {
        Vibrator v = (Vibrator) a.getSystemService(Context.VIBRATOR_SERVICE); if (v == null || !v.hasVibrator()) return;
        v.vibrate(VibrationEffect.createOneShot(k == 2 ? 55 : k == 1 ? 24 : 12, v.hasAmplitudeControl() ? (k == 2 ? 255 : k == 1 ? 150 : 80) : VibrationEffect.DEFAULT_AMPLITUDE));
    }

    public static void ask(Activity a) {
        if (Build.VERSION.SDK_INT >= 33 && a.checkSelfPermission("android.permission.POST_NOTIFICATIONS") != 0) a.requestPermissions(new String[] { "android.permission.POST_NOTIFICATIONS" }, 71);
    }

    /** Bảng chấm sao của Google ngay trong game; Google tự quyết có hiện hay không và không báo lại. */
    public static void rate(Activity a) {
        ReviewManager m = ReviewManagerFactory.create(a);
        m.requestReviewFlow().addOnCompleteListener(t -> { if (t.isSuccessful() && !a.isFinishing()) m.launchReviewFlow(a, t.getResult()); });
    }

    static PendingIntent bell(Context c, int id, String title, String body) {
        Intent i = new Intent(c, Bell.class).putExtra("title", title).putExtra("body", body).putExtra("id", id);
        return PendingIntent.getBroadcast(c, id, i, PendingIntent.FLAG_UPDATE_CURRENT | PendingIntent.FLAG_IMMUTABLE);
    }

    /** Hẹn trong vòng một tiếng nên không phải xin quyền báo thức; để hệ thống tự chọn thì có thể trễ tới nửa đêm. */
    public static void remind(Activity a, int id, int seconds, String title, String body) {
        ((AlarmManager) a.getSystemService(Context.ALARM_SERVICE)).setWindow(AlarmManager.RTC, System.currentTimeMillis() + seconds * 1000L, 3600000L, bell(a, id, title, body));
    }

    public static void quiet(Activity a, int n) {
        AlarmManager m = (AlarmManager) a.getSystemService(Context.ALARM_SERVICE); for (int i = 0; i < n; i++) m.cancel(bell(a, i, "", ""));
        ((NotificationManager) a.getSystemService(Context.NOTIFICATION_SERVICE)).cancelAll();
    }
}
