package pickle.phone;

import android.app.Notification;
import android.app.NotificationChannel;
import android.app.NotificationManager;
import android.app.PendingIntent;
import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;

/** Tới giờ thì hiện một lời nhắc; bấm vào là mở game. */
public class Bell extends BroadcastReceiver {
    static void channel(Context c) { ((NotificationManager) c.getSystemService(Context.NOTIFICATION_SERVICE)).createNotificationChannel(new NotificationChannel("remind", c.getApplicationInfo().loadLabel(c.getPackageManager()), NotificationManager.IMPORTANCE_DEFAULT)); }

    @Override public void onReceive(Context c, Intent in) {
        NotificationManager m = (NotificationManager) c.getSystemService(Context.NOTIFICATION_SERVICE);
        channel(c);
        Intent open = c.getPackageManager().getLaunchIntentForPackage(c.getPackageName());
        Notification n = new Notification.Builder(c, "remind").setSmallIcon(R.drawable.pickle_bell).setColor(0xFFF7B82C).setContentTitle(in.getStringExtra("title")).setContentText(in.getStringExtra("body")).setAutoCancel(true)
            .setContentIntent(PendingIntent.getActivity(c, 0, open, PendingIntent.FLAG_UPDATE_CURRENT | PendingIntent.FLAG_IMMUTABLE)).build();
        m.notify(1, n);
    }
}
