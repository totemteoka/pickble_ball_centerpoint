#if PICKLE_PACKS
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Pickle
{
    /// Cửa hàng thật của điện thoại. Android dùng thẳng Google Play Billing (Store.java), iPhone dùng StoreKit 2 (Store.swift).
    /// Trong editor và bản web dựng PACKS=1, hoặc APK cài thử dựng SHOPTEST=1, là cửa hàng giả để thử giao diện, không bao giờ đăng bản đó.
    public static class Store
    {
#if UNITY_ANDROID && !UNITY_EDITOR && !PICKLE_SHOP_TEST
        static AndroidJavaClass java; static AndroidJavaObject Screen => new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
        public static void Start(string ids) { java ??= new AndroidJavaClass("pickle.phone.Store"); java.CallStatic("start", Screen, ids); }
        public static void Buy(string id) => java.CallStatic("buy", Screen, id);
        public static void Restore() => java.CallStatic("restore", Screen);
        public static string Next() => java.CallStatic<string>("next");
#elif UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void Pk_StoreStart(string ids);
        [DllImport("__Internal")] static extern void Pk_StoreBuy(string id);
        [DllImport("__Internal")] static extern void Pk_StoreRestore();
        [DllImport("__Internal")] static extern string Pk_StoreNext();
        public static void Start(string ids) => Pk_StoreStart(ids); public static void Buy(string id) => Pk_StoreBuy(id); public static void Restore() => Pk_StoreRestore(); public static string Next() => Pk_StoreNext() ?? "";
#elif UNITY_EDITOR || UNITY_WEBGL || PICKLE_SHOP_TEST
        static readonly Queue<string> q = new Queue<string>(); static readonly HashSet<string> got = new HashSet<string>();
        public static void Start(string ids) { foreach (var i in ids.Split(',')) q.Enqueue("price|" + i + (i == "pack.all" ? "|$4.99" : i == Packs.NoAds ? "|$2.99" : "|$1.99")); }
        public static void Buy(string id) { got.Add(id); q.Enqueue("sold|" + id); }
        public static void Restore() { foreach (var i in got) q.Enqueue("own|" + i); q.Enqueue("back|" + got.Count); }
        public static string Next() => q.Count > 0 ? q.Dequeue() : "";
#else
        public static void Start(string ids) { } public static void Buy(string id) { } public static void Restore() { } public static string Next() => "";
#endif
    }
}
#endif
