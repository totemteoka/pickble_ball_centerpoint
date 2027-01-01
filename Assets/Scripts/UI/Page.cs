using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Pickle.UI
{
    /// Nói chuyện với trang web chứa game: ngôn ngữ, vị trí nút toàn màn hình, vùng tai thỏ.
    public static class Page
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void Page_State(string lang, float play);
        [DllImport("__Internal")] static extern float Page_Inset(int i);
        [DllImport("__Internal")] static extern int Page_Room(); public static int Room() => Page_Room();
        public static void State(string lang, float play) => Page_State(lang, play);   // play: phần bề ngang bên phải đã có nút tạm dừng, 0 là ngoài trận
        /// Phần màn hình bị tai thỏ, góc bo che: tỉ lệ trái, dưới, phải, trên.
        public static Rect Safe { get { float l = Page_Inset(0), b = Page_Inset(1); return new Rect(l * Screen.width, b * Screen.height, (1 - l - Page_Inset(2)) * Screen.width, (1 - b - Page_Inset(3)) * Screen.height); } }
#else
        public static int Room() => 0;
        public static void State(string lang, float play) { }
        public static Rect Safe => Screen.safeArea;
#endif
    }
}
