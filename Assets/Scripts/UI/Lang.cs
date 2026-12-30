using System.Collections.Generic;
using UnityEngine;

namespace Pickle.UI
{
    /// Chữ trong mã viết bằng tiếng Anh; các tiếng khác nằm ở Resources/Lang/<mã>.txt, mỗi dòng "tiếng Anh|bản dịch".
    public static class Lang
    {
        public static readonly string[] Codes = { "en", "vi", "es", "pt", "fr", "de", "id", "ja", "ko" };
        public static readonly string[] Names = { "English", "Tiếng Việt", "Español", "Português", "Français", "Deutsch", "Bahasa Indonesia", "日本語", "한국어" };
        public static string code = "en"; static Dictionary<string, string> words = new Dictionary<string, string>();
        public static string Name => Names[System.Array.IndexOf(Codes, code)];
        public static string T(string s) => words.TryGetValue(s, out var o) ? o : s;
        public static Dictionary<string, string> Read(string c)
        {
            var d = new Dictionary<string, string>(); var t = c == "en" ? null : Resources.Load<TextAsset>("Lang/" + c); if (!t) return d;
            foreach (var ln in t.text.Split('\n')) { int i = ln.IndexOf('|'); if (i > 0) d[ln.Substring(0, i)] = ln.Substring(i + 1).TrimEnd('\r'); }
            return d;
        }
        public static void Set(string c) { code = System.Array.IndexOf(Codes, c) < 0 ? "en" : c; words = Read(code); }
        /// Mặc định tiếng Anh. Máy đã chơi bản cũ thì giữ tiếng đang dùng.
        public static void Load() => Set(PlayerPrefs.GetString("language", PlayerPrefs.GetInt("vi", 0) == 1 ? "vi" : "en"));
    }

    /// Chữ dài hơn khung thì thu nhỏ lại cho vừa, để tiếng nào cũng không tràn.
    [RequireComponent(typeof(UnityEngine.UI.Text))]
    public class FitText : MonoBehaviour
    {
        UnityEngine.UI.Text t; string seen; int size, put; float wide;
        void Awake() => t = GetComponent<UnityEngine.UI.Text>();
        void LateUpdate()
        {
            if (t.fontSize != put) { size = t.fontSize; seen = null; }
            float w = t.rectTransform.rect.width; if (w == wide && (ReferenceEquals(seen, t.text) || seen == t.text)) return; wide = w; seen = t.text; t.fontSize = size; float need = t.preferredWidth;
            if (w > 1 && need > w) t.fontSize = Mathf.Max(8, Mathf.FloorToInt(size * w / need)); put = t.fontSize;
        }
    }
}
