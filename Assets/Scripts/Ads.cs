#if PICKLE_ADS
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Pickle
{
    /// Quảng cáo AdMob: Android ở Ads.java, iPhone ở Ads.mm. Hỏi đồng ý theo luật từng nước trước, được phép rồi mới tải.
    /// PICKLE_ADS_TEST dùng mã thử của Google: bấm vào quảng cáo thật của chính mình có thể làm AdMob khoá tài khoản.
    /// Trong editor và bản web ADS=1 là quảng cáo giả để thử giao diện, không đăng bản đó.
    public static class Ads
    {
        public const int Pop = 0, Gift = 1;
#if UNITY_ANDROID && !UNITY_EDITOR
#if PICKLE_ADS_TEST
        const string PopId = "ca-app-pub-3940256099942544/1033173712", GiftId = "ca-app-pub-3940256099942544/5224354917";
#else
        const string PopId = "ca-app-pub-1336792636417695/4770086578", GiftId = "ca-app-pub-1336792636417695/1760779850";
#endif
        static AndroidJavaClass java; static AndroidJavaObject Screen => new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
        public static void Start() { java ??= new AndroidJavaClass("pickle.phone.Ads"); java.CallStatic("start", Screen, PopId, GiftId); }
        public static bool Ready(int kind) => java != null && java.CallStatic<bool>("ready", kind);
        public static void Show(int kind) => java.CallStatic("show", Screen, kind);
        public static bool Choices => java != null && java.CallStatic<bool>("choices");
        public static void Choose() => java.CallStatic("choose", Screen);
        public static string Next() => java == null ? "" : java.CallStatic<string>("next");
#elif UNITY_IOS && !UNITY_EDITOR
        // Ads.mm tự đổi sang mã thử khi cài từ Xcode hoặc TestFlight
        const string PopId = "ca-app-pub-1336792636417695/9820689546", GiftId = "ca-app-pub-1336792636417695/3401164582";
        [DllImport("__Internal")] static extern void Pk_AdsStart(string pop, string gift);
        [DllImport("__Internal")] static extern int Pk_AdsReady(int kind);
        [DllImport("__Internal")] static extern void Pk_AdsShow(int kind);
        [DllImport("__Internal")] static extern int Pk_AdsChoices();
        [DllImport("__Internal")] static extern void Pk_AdsChoose();
        [DllImport("__Internal")] static extern string Pk_AdsNext();
        public static void Start() => Pk_AdsStart(PopId, GiftId); public static bool Ready(int kind) => Pk_AdsReady(kind) != 0; public static void Show(int kind) => Pk_AdsShow(kind);
        public static bool Choices => Pk_AdsChoices() != 0; public static void Choose() => Pk_AdsChoose(); public static string Next() => Pk_AdsNext() ?? "";
#else
        static readonly Queue<string> q = new Queue<string>(); static bool on;
        public static void Start() => on = true; public static bool Ready(int kind) => on;
        public static void Show(int kind) { Debug.Log("[ADS] giả " + kind); q.Enqueue("open"); if (kind == Gift) q.Enqueue("reward"); q.Enqueue("shut"); }
        public static bool Choices => on; public static void Choose() => Debug.Log("[ADS] giả lựa chọn"); public static string Next() => q.Count > 0 ? q.Dequeue() : "";
#endif
    }
}
#endif
