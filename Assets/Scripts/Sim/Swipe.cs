using System;
using UnityEngine;

namespace Pickle
{
    /// Một vệt vuốt đổi ra cú đánh: vuốt lên mạnh, vuốt ngắn hoặc chạm nhẹ, vuốt xuống bổng; nghiêng sang đâu bóng bay sang đó.
    public struct Swipe
    {
        public const float Tap = 0.045f, Short = 0.17f, Full = 0.50f, Fire = 0.36f;
        public int btn; public float power, side; public bool tap;
        /// d là quãng vuốt tính theo cạnh ngắn màn hình, high là đang có bóng bổng đập được.
        public static Swipe Read(Vector2 d, bool high)
        {
            float len = d.magnitude; var s = new Swipe { tap = len < Tap, power = 0.45f }; if (s.tap) { s.btn = high ? 0 : 1; return s; }
            bool down = d.y < -0.5f * len; s.btn = down ? 2 : len < Short && !high ? 1 : 0; s.power = Mathf.Lerp(0.35f, 0.95f, Mathf.InverseLerp(Tap, Full, len));
            s.side = Mathf.Clamp(d.x / Mathf.Max(Mathf.Abs(d.y), 0.35f * len) * 1.25f, -1, 1); return s;
        }
        /// Điểm nhắm trên sân bên kia: vuốt thẳng thì bóng đi thẳng từ chỗ đứng, chạm nhẹ thì để máy chọn bên trống.
        public Vector2 Aim(float from, bool serving) { if (tap) return Vector2.zero; float x = serving ? side : Mathf.Clamp(from / Court.HalfW * 0.75f + side, -1, 1); return new Vector2(Mathf.Abs(x) < 0.15f ? 0.15f * (x < 0 ? -1 : 1) : x, 0); }
    }

    /// Menu mở dần: người mới chỉ thấy vài nút, lên cấp hoặc chơi thêm trận thì thấy thêm.
    public static class MenuPlan
    {
        static readonly int[] Games = { 0, 0, 1, 3, 5, 8 };
        /// Cấp mở của từng nút ở màn chính; nút không có ở đây thì luôn mở.
        public static int Opens(string act)
        {
            switch (act) { case "shop": case "play": case "one": case "duo": return 2; case "daily": case "medals": return 3; case "cup": case "watch": case "league": case "club": return 4; default: return 1; }
        }
        public static readonly string[] Gated = { "shop", "play", "one", "daily", "medals", "duo", "cup", "watch", "league" };
        public static readonly string[] Names = { "Shop", "Quick match", "1 vs 1", "Challenge", "Medals", "2 players", "Cup", "Watch AI", "League" };
        public const int Top = 4;
        public static int Level(Progress p) { int l = 1; while (l < Top && (p.Level > l || p.total[0] >= Games[l + 1])) l++; return l; }
        public static int GamesFor(int level) => Games[Math.Min(level, Games.Length - 1)];
    }

    public partial class Progress
    {
        /// Nút PLAY: chặng chưa thắng, hết chặng thì chặng còn thiếu sao, đủ hết thì một chặng bất kỳ.
        public int PlayNext(int any) { int u = Unlocked; if ((stars[u] & 1) == 0) return u; for (int i = 0; i < Career.Count; i++) if (Career.Stars(stars[i]) < 3) return i; return Math.Abs(any % Career.Count); }
    }
}
