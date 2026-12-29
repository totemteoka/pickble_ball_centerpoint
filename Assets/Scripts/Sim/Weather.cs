using System;
using UnityEngine;

namespace Pickle
{
    public enum Sky { Clear, Wind, Rain, Snow }

    /// Thời tiết của một trận: gió đẩy lệch bóng, sân ướt hoặc có tuyết thì bóng nảy thấp hơn. Hai đội chịu như nhau.
    public struct Weather
    {
        public Sky sky; public float wind;   // gió ngang, m/s², dương là thổi sang phải màn hình
        public float Bounce => sky == Sky.Rain ? 0.93f : sky == Sky.Snow ? 0.90f : 1;
        public Vector3 Push => new Vector3(wind, 0, 0);
        /// Tay người chơi tự bù chừng này phần gió, phần còn lại làm bóng lệch thật.
        public const float Correct = 0.6f;
        // phần trăm gió, mưa, tuyết theo tháng 1..12, còn lại là trời đẹp
        static readonly (int, int, int)[] Odds = { (15, 5, 50), (20, 10, 35), (25, 20, 0), (25, 20, 0), (20, 25, 0), (20, 25, 0), (20, 30, 0), (20, 30, 0), (25, 30, 0), (30, 30, 0), (35, 20, 5), (15, 5, 55) };
        public static Weather Make(Sky s, int seed) { var r = new System.Random(seed); double k = s == Sky.Wind ? 1.0 + r.NextDouble() * 0.7 : s == Sky.Rain ? 0.35 : s == Sky.Snow ? 0.25 : 0; return new Weather { sky = s, wind = (float)(r.Next(2) == 0 ? -k : k) }; }
        /// Thời tiết ngẫu nhiên hợp mùa. Trong nhà thi đấu thì luôn đẹp trời.
        public static Weather Pick(int month, int seed, int venue)
        {
            if (venue == 1) return default; var (w, r, s) = Odds[Math.Max(1, Math.Min(12, month)) - 1]; int x = new System.Random(seed).Next(100); return Make(x < w ? Sky.Wind : x < w + r ? Sky.Rain : x < w + r + s ? Sky.Snow : Sky.Clear, seed + 1);
        }
    }

    /// Các dịp trong năm. Tự bật theo ngày trên máy, không cần mạng.
    public enum Fest { None, NewYear, Tet, Summer, Christmas }
    public struct Festival
    {
        public Fest kind; public int id, left;   // id: năm và dịp, để tính điểm riêng từng lần; left: số ngày còn lại, tính cả hôm nay
        public static readonly string[] Names = { "", "Winter games", "Lunar New Year", "Summer splash", "Christmas cup" };
        public static readonly int[] Need = { 3, 8, 15 }; public static readonly int[] Coins = { 60, 150, 250 };   // mốc cuối tặng bộ đồ, có rồi thì tặng xu
        // mùng một Tết theo lịch Việt Nam
        static readonly DateTime[] Tet = { new DateTime(2027, 2, 6), new DateTime(2028, 1, 26), new DateTime(2029, 2, 13), new DateTime(2030, 2, 2), new DateTime(2031, 1, 23), new DateTime(2032, 2, 11), new DateTime(2033, 1, 31), new DateTime(2034, 2, 19), new DateTime(2035, 2, 8), new DateTime(2036, 1, 28) };
        static Festival Of(Fest k, int year, DateTime now, DateTime end) => new Festival { kind = k, id = year * 10 + (int)k, left = (end - now).Days + 1 };
        public static Festival At(DateTime t)
        {
            t = t.Date; int y = t.Year; foreach (var d in Tet) if (t >= d.AddDays(-14) && t <= d.AddDays(10)) return Of(Fest.Tet, d.Year, t, d.AddDays(10));
            if (t.Month == 12) return t.Day <= 26 ? Of(Fest.Christmas, y, t, new DateTime(y, 12, 26)) : Of(Fest.NewYear, y + 1, t, new DateTime(y + 1, 1, 14));
            if (t.Month == 1 && t.Day <= 14) return Of(Fest.NewYear, y, t, new DateTime(y, 1, 14));
            return t.Month >= 6 && t.Month <= 8 ? Of(Fest.Summer, y, t, new DateTime(y, 8, 31)) : default;
        }
        public Sky Mood => kind == Fest.NewYear || kind == Fest.Christmas ? Sky.Snow : Sky.Clear;
        public Item Prize => kind == Fest.None ? null : Progress.Prizes[3 + (int)kind];
    }

    /// Chỉ số của tám cây vợt bán trong cửa hàng: lực, xoáy, độ chuẩn, mỗi mục 0..5.
    public static class Paddles
    {
        public static readonly string[] Names = { "Power", "Spin", "Control" }; public const int Max = 5;
        static readonly int[][] Stat = { new[] { 1, 0, 1 }, new[] { 2, 0, 0 }, new[] { 0, 1, 2 }, new[] { 1, 2, 0 }, new[] { 4, 1, 0 }, new[] { 0, 4, 2 }, new[] { 3, 2, 2 }, new[] { 3, 3, 3 },
            new[] { 2, 1, 1 }, new[] { 1, 1, 3 }, new[] { 1, 3, 1 }, new[] { 2, 3, 1 }, new[] { 2, 2, 3 }, new[] { 2, 4, 1 }, new[] { 5, 1, 1 }, new[] { 1, 3, 4 } };
        static readonly int[] Plain = new int[3]; public static int[] Of(int id) => id >= 0 && id < Stat.Length ? Stat[id] : Plain;
        /// Xoáy làm người đỡ quả tiếp theo dễ hỏng tay hơn.
        public static void Apply(int id, Skill s) { var p = Of(id); s.pace *= 1 + 0.008f * p[0]; s.spin += 0.025f * p[1]; s.sloppy *= 1 - 0.018f * p[2]; }
    }

    /// Mã sao lưu: chép sang máy khác để lấy lại tiến độ, dùng chung cho Android, iPhone và web.
    public static class Backup
    {
        const string Head = "PK1-";
        static uint Sum(string s) { uint h = 2166136261; foreach (char c in s) h = (h ^ c) * 16777619; return h; }
        public static string Write(string body) => Head + Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(body)) + "." + Sum(body).ToString("X8");
        /// Trả về null nếu mã sai hoặc thiếu chữ.
        public static string Read(string code)
        {
            code = (code ?? "").Trim(); int a = code.IndexOf(Head, StringComparison.Ordinal); if (a < 0) return null; code = string.Concat(code.Substring(a + Head.Length).Split(' ', '\n', '\r', '\t')); int dot = code.IndexOf('.'); if (dot < 0 || code.Length < dot + 9) return null;
            try { string body = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(code.Substring(0, dot))); return Sum(body).ToString("X8") == code.Substring(dot + 1, 8) ? body : null; } catch (FormatException) { return null; }
        }
    }

    public partial class Progress
    {
        public int festId, festPts, festGot;
        /// Đổi dịp thì đếm lại từ đầu.
        public void Join(Festival f) { if (f.kind != Fest.None && festId != f.id) { festId = f.id; festPts = festGot = 0; } }
        public void Celebrate(Festival f, bool win) { if (f.kind == Fest.None) return; Join(f); festPts = Math.Min(Festival.Need[2], festPts + (win ? 2 : 1)); }
        public bool FestReady(int i) => festId > 0 && festPts >= Festival.Need[i] && (festGot >> i & 1) == 0;
        /// Nhận quà một mốc; trả về số xu, fresh là vừa nhận bộ đồ.
        public int TakeFest(Festival f, int i, out bool fresh)
        {
            fresh = false; if (f.kind == Fest.None || f.id != festId || !FestReady(i)) return 0; festGot |= 1 << i; if (i == 2 && owned.Add(f.Prize.Key)) { fresh = true; return 0; } coins += Festival.Coins[i]; return Festival.Coins[i];
        }
    }
}
