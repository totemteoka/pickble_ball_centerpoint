using System.IO;
using UnityEngine;
#if !UNITY_EDITOR && (UNITY_WEBGL || UNITY_IOS)
using System.Runtime.InteropServices;
#endif

namespace Pickle
{
    /// Những việc phải nhờ điện thoại hoặc trình duyệt: đánh giá, chia sẻ, lời nhắc, chép và dán mã.
    public static class Phone
    {
        public const int Bells = Nudge.Most;
#if UNITY_EDITOR || !(UNITY_WEBGL || UNITY_IOS || UNITY_ANDROID)
        public static void Buzz(int k) { }
        public static bool CanRemind => false; public static bool CanRate => false; public static bool AskFirst => true;
        public static void Rate() { } public static void AskRemind() { } public static void Remind(int id, int seconds, string title, string body) { } public static void Quiet() { } public static void Push(bool on, string lang, string old) { }
        public static void Share(byte[] png, string text) => File.WriteAllBytes(Path.Combine(Application.temporaryCachePath, "share.png"), png);
        public static void Copy(string s) => GUIUtility.systemCopyBuffer = s; public static string Paste(string title) => GUIUtility.systemCopyBuffer; public static bool Invite(string text, string url) { Copy(text + "\n" + url); return false; }
#elif UNITY_WEBGL
        [DllImport("__Internal")] static extern void Page_Share(byte[] p, int n, string text);
        [DllImport("__Internal")] static extern void Page_Copy(string s);
        [DllImport("__Internal")] static extern string Page_Ask(string title);
        [DllImport("__Internal")] static extern int Page_Invite(string text, string url);
        /// Mời bạn: mở bảng chia sẻ của máy, không có thì chép vào bộ nhớ tạm và trả về false.
        public static bool Invite(string text, string url) => Page_Invite(text, url) == 1;
        public static void Buzz(int k) { }
        public static bool CanRemind => false; public static bool CanRate => false; public static bool AskFirst => true;
        public static void Rate() { } public static void AskRemind() { } public static void Remind(int id, int seconds, string title, string body) { } public static void Quiet() { } public static void Push(bool on, string lang, string old) { }
        public static void Share(byte[] png, string text) => Page_Share(png, png.Length, text);
        public static void Copy(string s) => Page_Copy(s); public static string Paste(string title) => Page_Ask(title);
#elif UNITY_IOS
        [DllImport("__Internal")] static extern void Pk_Review();
        [DllImport("__Internal")] static extern void Pk_Share(string path, string text);
        [DllImport("__Internal")] static extern void Pk_Ask();
        [DllImport("__Internal")] static extern void Pk_Invite(string text); public static bool Invite(string text, string url) { Pk_Invite(text + "\n" + url); return true; }
        [DllImport("__Internal")] static extern void Pk_Remind(int id, int seconds, string title, string body);
        [DllImport("__Internal")] static extern void Pk_Quiet();
        [DllImport("__Internal")] static extern void Pk_Push(int on, string lang, string old);
        /// iPhone tự hiện bảng chấm sao của Apple và tự giới hạn số lần, không được hỏi trước.
        [DllImport("__Internal")] static extern void Pk_Buzz(int k);
        /// Rung nhẹ, vừa, mạnh.
        public static void Buzz(int k) => Pk_Buzz(k);
        public static bool CanRemind => true; public static bool CanRate => true; public static bool AskFirst => false;
        public static void Rate() => Pk_Review(); public static void AskRemind() => Pk_Ask(); public static void Remind(int id, int seconds, string title, string body) => Pk_Remind(id, seconds, title, body); public static void Quiet() => Pk_Quiet(); public static void Push(bool on, string lang, string old) => Pk_Push(on ? 1 : 0, lang, old);
        public static void Share(byte[] png, string text) { var f = Path.Combine(Application.temporaryCachePath, "share.png"); File.WriteAllBytes(f, png); Pk_Share(f, text); }
        public static void Copy(string s) => GUIUtility.systemCopyBuffer = s; public static string Paste(string title) => GUIUtility.systemCopyBuffer;
#else
        static AndroidJavaObject Screen => new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
        static void Call(string f, params object[] a) { using (var c = new AndroidJavaClass("pickle.phone.Phone")) { var all = new object[a.Length + 1]; all[0] = Screen; a.CopyTo(all, 1); c.CallStatic(f, all); } }
        /// Google Play cũng tự hiện bảng chấm sao ngay trong game và tự giới hạn số lần, không được hỏi trước.
        static AndroidJavaClass hand; static AndroidJavaObject self;
        /// Rung nhẹ, vừa, mạnh.
        public static void Buzz(int k) { hand ??= new AndroidJavaClass("pickle.phone.Phone"); self ??= Screen; hand.CallStatic("buzz", self, k); }
        public static bool CanRemind => true; public static bool CanRate => true; public static bool AskFirst => false;
        public static void Rate() => Call("rate"); public static void AskRemind() => Call("ask"); public static void Remind(int id, int seconds, string title, string body) => Call("remind", id, seconds, title, body); public static void Quiet() => Call("quiet", Bells);
        public static void Share(byte[] png, string text) { using (var d = Screen.Call<AndroidJavaObject>("getCacheDir")) File.WriteAllBytes(Path.Combine(d.Call<string>("getAbsolutePath"), "share.png"), png); Call("share", text); }
        public static void Copy(string s) => GUIUtility.systemCopyBuffer = s; public static string Paste(string title) => GUIUtility.systemCopyBuffer;
        public static bool Invite(string text, string url) { Call("invite", text + "\n" + url); return true; }
        public static void Push(bool on, string lang, string old) { using (var c = new AndroidJavaClass("pickle.phone.Push")) c.CallStatic("set", Screen, on, lang, old); }
#endif
    }
}
