using System;
using System.Collections.Generic;
using System.Linq;

namespace Pickle
{
    /// Kinh nghiệm và cấp của nhân vật tự tạo.
    public static class Growth
    {
        public const int Max = 30, StatMax = 10;
        /// EXP cần để từ cấp này lên cấp kế tiếp, và tổng EXP để đạt một cấp.
        public static int Need(int level) => 60 + 40 * (level - 1);
        public static int Total(int level) { int n = 0; for (int i = 1; i < level; i++) n += Need(i); return n; }
        public static int LevelAt(int exp) { int l = 1; while (l < Max && exp >= Total(l + 1)) l++; return l; }
        /// Xu tặng khi lên tới cấp này; cấp chẵn 5 thì tặng nhiều.
        public static int Gift(int level) => level % 5 == 0 ? 150 : 30 + 2 * level;
        /// EXP một trận trước khi nhân thưởng ngày: thắng hơn thua, đánh hay được cộng tối đa 20, trận khó được nhiều hơn.
        public static int Match(bool win, int smashes, int winners, int rally, Level lv) => (int)Math.Round(((win ? 60 : 35) + Math.Min(20, smashes * 2 + winners * 2 + rally / 4)) * (lv == Level.Easy ? 1 : lv == Level.Normal ? 1.15 : 1.3));
        public static int Practice(int stars, int extra = 0) => Math.Min(40, 20 + 5 * stars + extra);
        public const int Task = 30;
        /// Cấp mở phần quản lý sân.
        public const int Club = 5;
        public static float Bonus(int run) => 1 + 0.1f * Math.Max(0, Math.Min(5, run - 1));
        /// Món đắt cần đạt cấp mới mua được.
        public static int Open(Item it) => it.price >= 600 ? 12 : it.price >= 500 ? 10 : it.price >= 450 ? 8 : it.price >= 400 ? 6 : it.price >= 320 ? 4 : 1;

        /// Điểm cấp cộng vào kỹ thuật, cùng thứ tự với Training.Kinds.
        public static void Apply(Progress p, Skill s) { s.speed *= 1 + 0.006f * p.up[0]; s.pace *= 1 + 0.005f * p.up[1]; s.sloppy *= 1 - 0.022f * p.up[2]; s.reach += 0.010f * p.up[3]; }
        /// Đối thủ ở cúp và mùa giải cũng khá dần theo cấp của bạn, nhưng chậm hơn.
        public static void Foe(int level, Skill s) { float k = (level - 1f) / (Max - 1); s.speed *= 1 + 0.025f * k; s.pace *= 1 + 0.015f * k; s.sloppy *= 1 - 0.08f * k; }
    }

    public enum Trait { None, Start, Point, Smash, Long, Exp }

    /// Chỉ số của đồ đang mặc. Giày: tốc độ, mũ: tập trung, áo: năng lượng, phụ kiện: tầm với. Vợt tính ở Paddles.
    public class Kit
    {
        public const int Max = 5;
        static readonly int[] Out = { 1, 1, 1, 2, 2, 2, 3, 4, 3, 3, 3, 3, 3, 3, 3, 3, 1, 1, 2, 2, 3, 3, 3, 3 }, Hat = { 1, 1, 2, 1, 1, 1, 1, 2, 1, 1, 2, 2, 2, 3, 3, 4 }, Shoe = { 1, 1, 2, 3, 3, 2, 3, 5 }, Extra = { 1, 1, 2, 2, 2, 2, 1, 4 };
        public static string StatName(Wear k) => k == Wear.Outfit ? "Energy" : k == Wear.Hat ? "Focus" : k == Wear.Shoes ? "Speed" : k == Wear.Extra ? "Reach" : null;
        public static int Pips(Wear k, int id) { var a = k == Wear.Outfit ? Out : k == Wear.Hat ? Hat : k == Wear.Shoes ? Shoe : k == Wear.Extra ? Extra : null; return a == null || id < 0 ? 0 : id < a.Length ? a[id] : 3; }
        /// Vài món hiếm có tác dụng riêng.
        public static Trait TraitOf(Wear k, int id) => k == Wear.Outfit && id == 20 ? Trait.Start : k == Wear.Outfit && id == 21 ? Trait.Long : k == Wear.Hat && id == 15 ? Trait.Point : k == Wear.Paddle && id == 14 ? Trait.Smash : k == Wear.Shoes && id == 7 ? Trait.Exp : Trait.None;
        public static readonly string[] TraitText = { "", "Start with 30% energy", "Points won give more energy", "Smashes give more energy", "Long skills last 3 seconds more", "10% more EXP" };

        public int energy, focus, speed, reach; readonly HashSet<Trait> traits = new HashSet<Trait>(); public bool Has(Trait t) => traits.Contains(t);
        public Kit(int[] wear) { int P(Wear k) => Pips(k, wear[(int)k]); energy = P(Wear.Outfit); focus = P(Wear.Hat); speed = P(Wear.Shoes); reach = P(Wear.Extra); for (int k = 0; k < wear.Length; k++) traits.Add(TraitOf((Wear)k, wear[k])); }
        public void Apply(Skill s) { s.speed *= 1 + 0.005f * speed; s.sloppy *= 1 - 0.012f * focus; s.reach += 0.012f * reach; }
    }

    public partial class Progress
    {
        /// Kinh nghiệm, điểm đã cộng, ngày thắng trận đầu, ngày chơi gần nhất và số ngày chơi liền.
        public int exp, winDay, expDay, expRun; public int[] up = new int[4];
        public int Level => Growth.LevelAt(exp); /// Đủ cấp thì mở sân; ai đã vào sân từ bản trước thì giữ nguyên.
        public bool ClubOpen => Level >= Growth.Club || club.seen > 0 || club.Sum > 0; public bool ClubNew => ClubOpen && club.seen == 0 && club.Sum == 0;
        public int Points => Math.Max(0, Level - 1 - up.Sum());
        public bool Raise(int k) { if (Points == 0 || up[k] >= Growth.StatMax) return false; up[k]++; return true; }
        /// Cộng EXP, trả về số cấp vừa lên; xu tặng đã vào ví.
        public int AddExp(int n) { int was = Level; exp = Math.Min(Growth.Total(Growth.Max), exp + n); int now = Level; for (int l = was + 1; l <= now; l++) coins += Growth.Gift(l); return now - was; }
        /// Thưởng thêm cho chơi nhiều ngày liền, trận thắng đầu ngày và giày vàng.
        public int Earn(int n, bool win, int today, out bool first)
        {
            if (expDay != today) { expRun = expDay == today - 1 ? expRun + 1 : 1; expDay = today; }
            float k = Growth.Bonus(expRun) * (new Kit(wear).Has(Trait.Exp) ? 1.1f : 1); first = win && winDay != today; if (first) { winDay = today; k *= 2; } return (int)Math.Round(n * k);
        }

        const int GrowFields = 8 + (Supers.Count - Supers.Basic) + 1;
        string SaveGrowth() => string.Join(",", new[] { exp }.Concat(up).Concat(new[] { winDay, expDay, expRun }).Concat(skill.Skip(Supers.Basic)).Append(using_));
        void LoadGrowth(int[] a)
        {
            int lim(int v, int hi) => Math.Max(0, Math.Min(hi, v));
            exp = lim(a[0], Growth.Total(Growth.Max)); for (int i = 0; i < 4; i++) up[i] = lim(a[1 + i], Growth.StatMax); if (up.Sum() > Level - 1) up = new int[4]; winDay = a[5]; expDay = a[6]; expRun = Math.Max(0, a[7]);
            for (int i = Supers.Basic; i < Supers.Count; i++) skill[i] = lim(a[8 + i - Supers.Basic], Supers.Max); int u = a[GrowFields - 1]; if (u >= 0 && u < Supers.Count && skill[u] > 0) using_ = u;
        }
    }
}
