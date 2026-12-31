#if PICKLE_PACKS
using System.Collections.Generic;
using UnityEngine;

namespace Pickle
{
    /// Cửa hàng thật của điện thoại. Android dùng thẳng Google Play Billing (Store.java). iPhone chưa nối nên không bán.
    /// Trong editor và bản web dựng PACKS=1 là cửa hàng giả để thử giao diện, không bao giờ đăng bản đó.
    public static class Store
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaClass java; static AndroidJavaObject Screen => new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
        public static void Start(string ids) { java ??= new AndroidJavaClass("pickle.phone.Store"); java.CallStatic("start", Screen, ids); }
        public static void Buy(string id) => java.CallStatic("buy", Screen, id);
        public static void Restore() => java.CallStatic("restore", Screen);
        public static string Next() => java.CallStatic<string>("next");
#elif UNITY_EDITOR || UNITY_WEBGL
        static readonly Queue<string> q = new Queue<string>(); static readonly HashSet<string> got = new HashSet<string>();
        public static void Start(string ids) { foreach (var i in ids.Split(',')) q.Enqueue("price|" + i + "|$0.00"); }
        public static void Buy(string id) { got.Add(id); q.Enqueue("sold|" + id); }
        public static void Restore() { foreach (var i in got) q.Enqueue("own|" + i); q.Enqueue("back|" + got.Count); }
        public static string Next() => q.Count > 0 ? q.Dequeue() : "";
#else
        public static void Start(string ids) { } public static void Buy(string id) { } public static void Restore() { } public static string Next() => "";
#endif
    }
}
#endif
