using System;
using System.Collections.Generic;
using System.Linq;

namespace Pickle
{
    public enum Task { Play, Win, Smash, Winner, Rally, Drill, Star, Serve, Lesson, Pro, Upgrade, Team, Challenge }
    public enum Wear { Outfit, Paddle, Hat }

    /// Món trong cửa hàng; id không đổi để lưu lại được.
    public class Item { public Wear kind; public int id, price; public string name; public Item(Wear k, int i, string n, int p) { kind = k; id = i; name = n; price = p; } public string Key => (int)kind + "." + id; }

    /// Những gì người chơi tích được: xu, sao, đồ, nhiệm vụ. Lưu thành một chuỗi.
    public partial class Progress
    {
        public static readonly Item[] Shop =
        {
            new Item(Wear.Outfit, 0, "Ocean", 120), new Item(Wear.Outfit, 1, "Lotus", 150), new Item(Wear.Outfit, 2, "Forest", 180), new Item(Wear.Outfit, 3, "Red star", 220),
            new Item(Wear.Outfit, 4, "Neon", 280), new Item(Wear.Outfit, 5, "Lavender", 320), new Item(Wear.Outfit, 6, "Midnight", 420), new Item(Wear.Outfit, 7, "Royal gold", 600),
            new Item(Wear.Paddle, 0, "Sunny", 80), new Item(Wear.Paddle, 1, "Cherry", 100), new Item(Wear.Paddle, 2, "Mint", 120), new Item(Wear.Paddle, 3, "Sky", 150),
            new Item(Wear.Paddle, 4, "Volcano", 200), new Item(Wear.Paddle, 5, "Violet", 240), new Item(Wear.Paddle, 6, "Carbon", 320), new Item(Wear.Paddle, 7, "Gold", 500),
            new Item(Wear.Hat, 0, "White band", 40), new Item(Wear.Hat, 1, "Red band", 60), new Item(Wear.Hat, 2, "Gold band", 100), new Item(Wear.Hat, 3, "Black cap", 100),
            new Item(Wear.Hat, 4, "Red cap", 120), new Item(Wear.Hat, 5, "Blue cap", 120), new Item(Wear.Hat, 6, "Pink cap", 120), new Item(Wear.Hat, 7, "Conical hat", 200),
        };
        // việc, số cần đạt, thưởng
        static readonly (Task, int, int)[] Pool = { (Task.Play, 2, 30), (Task.Win, 3, 70), (Task.Smash, 6, 35), (Task.Winner, 6, 35), (Task.Rally, 10, 30), (Task.Drill, 25, 35), (Task.Star, 2, 45), (Task.Win, 2, 50),
            (Task.Serve, 30, 35), (Task.Lesson, 1, 30), (Task.Pro, 2, 35), (Task.Upgrade, 1, 30), (Task.Team, 1, 35), (Task.Challenge, 1, 40) };   // bản lưu giữ số thứ tự: chỉ nối thêm vào cuối
        public static readonly int[] Gift = { 20, 25, 30, 40, 50, 60, 100 };

        public int coins; public int[] stars = new int[Career.Count], wear = { -1, -1, -1 }, best = new int[2], lesson = new int[Lesson.Count + 1], pro = new int[ProDrill.Count], proBest = new int[ProDrill.Count], self = new int[4]; public Club club = new Club();
        public readonly HashSet<string> owned = new HashSet<string>();
        public int day, giftDay, giftRun; public int[] task = new int[3], got = new int[3], paid = new int[3];

        public int Unlocked { get { int i = 0; while (i < Career.Count && (stars[i] & 1) != 0) i++; return Math.Min(i, Career.Count - 1); } }
        public int StarSum => stars.Sum(Career.Stars);
        /// Ghi kết quả một chặng, trả về số xu thưởng.
        public int Finish(int stage, int mask)
        {
            int fresh = Career.Stars(mask & ~stars[stage]); stars[stage] |= mask; int c = fresh * (stage % Career.Per == Career.Per - 1 ? 50 : 25); coins += c; if (fresh > 0) Track(Task.Star, fresh); return c;
        }
        /// Ghi sao bài học của thầy (vị trí cuối là bài kiểm tra), trả về xu thưởng cho sao mới.
        public int Learned(int k, int got) { int fresh = Math.Max(0, got - lesson[k]); if (got > 0) Track(Task.Lesson, 1); lesson[k] += fresh; coins += fresh * 10; return fresh * 10; }
        /// Ghi kết quả bài kiểu pro, trả về xu thưởng cho sao mới.
        public int Drilled(int k, int score, int got) { proBest[k] = Math.Max(proBest[k], score); Track(Task.Pro, 1); int fresh = Math.Max(0, got - pro[k]); pro[k] += fresh; coins += fresh * 15; return fresh * 15; }
        public bool Buy(Item it) { if (it.price <= 0 || owned.Contains(it.Key) || coins < it.price) return false; coins -= it.price; owned.Add(it.Key); return true; }
        /// Mặc món đang có; bấm lần nữa thì cởi ra.
        public bool Use(Item it) { if (!owned.Contains(it.Key)) return false; int k = (int)it.kind; wear[k] = wear[k] == it.id ? -1 : it.id; return true; }

        /// Sang ngày mới thì đổi ba nhiệm vụ. today đếm theo số ngày.
        public void Today(int today)
        {
            if (day == today) return; day = today; var rng = new System.Random(today); var o = Enumerable.Range(0, Pool.Length).OrderBy(_ => rng.Next()).ToList(); var pick = new List<int>();
            foreach (int i in o) if (pick.Count < 3 && Doable(Pool[i].Item1) && !pick.Any(p => Pool[p].Item1 == Pool[i].Item1)) pick.Add(i);
            task = pick.ToArray(); got = new int[3]; paid = new int[3];
        }
        /// Việc không còn làm được nữa (đã đủ sao, đã nâng hết) thì không giao.
        bool Doable(Task k) => k == Task.Star ? StarSum + 2 <= Career.Count * 3 : k != Task.Upgrade || self.Any(x => x < Training.Max) || Enumerable.Range(0, 6).Any(f => club.Cost(f) > 0);
        public (Task kind, int need, int coins) TaskAt(int i) => Pool[task[i]];
        public void Track(Task k, int n) { for (int i = 0; i < 3; i++) { var t = Pool[task[i]]; if (t.Item1 != k) continue; got[i] = Math.Min(t.Item2, k == Task.Rally || k == Task.Drill ? Math.Max(got[i], n) : got[i] + n); } }
        public bool Ready(int i) => paid[i] == 0 && got[i] >= Pool[task[i]].Item2;
        public int Claim(int i) { if (!Ready(i)) return 0; paid[i] = 1; int c = Pool[task[i]].Item3; coins += c; return c; }
        public bool GiftReady(int today) => giftDay != today;
        /// Quà hôm nay là ngày thứ mấy trong chuỗi (0..6); bỏ một ngày thì đếm lại.
        public int GiftStep(int today) => giftDay == today ? (giftRun + 6) % 7 : giftDay == today - 1 ? giftRun % 7 : 0;
        public int TakeGift(int today) { if (!GiftReady(today)) return 0; int s = GiftStep(today); giftRun = s + 1; giftDay = today; coins += Gift[s]; return Gift[s]; }

        public string Pack()
        {
            string J(IEnumerable<int> a) => string.Join(",", a);
            return string.Join("|", "1", coins, J(stars), J(wear), J(best), string.Join(",", owned.OrderBy(x => x)), day + "," + giftDay + "," + giftRun, J(task), J(got), J(paid), J(total), J(medal), J(lesson), J(pro), J(proBest), J(club.Save()), J(self), J(crew.Save()), J(season.Save()), dailyDay + "," + dailyRun, J(decor.Concat(decorOwn)), festId + "," + festPts + "," + festGot);
        }
        public static Progress Unpack(string s)
        {
            var p = new Progress(); var f = (s ?? "").Split('|'); if (f.Length != 10 && f.Length != 12 && f.Length != 17 && f.Length != 21 && f.Length != 22 || f[0] != "1") return p;
            try
            {
                int[] A(string x, int n, int old = 0) { var a = x.Split(',').Select(int.Parse).ToArray(); if (a.Length > n || a.Length < (old > 0 ? old : n)) throw new FormatException(); Array.Resize(ref a, n); return a; }   // old: số mục của bản đầu tiên, thiếu thì coi như 0
                var g = A(f[6], 3); var q = new Progress { coins = Math.Max(0, int.Parse(f[1])), stars = A(f[2], Career.Count), wear = A(f[3], 3), best = A(f[4], 2), day = g[0], giftDay = g[1], giftRun = g[2], task = A(f[7], 3), got = A(f[8], 3), paid = A(f[9], 3) };
                if (f.Length >= 22) { var fe = A(f[21], 3); q.festId = Math.Max(0, fe[0]); q.festPts = Math.Max(0, Math.Min(Festival.Need[2], fe[1])); q.festGot = fe[2] & 7; }
                if (f.Length >= 21) { q.crew = Crew.Load(A(f[17], Crew.Fields)); q.season = Season.Load(A(f[18], Season.Fields)); var dy = A(f[19], 2); q.dailyDay = dy[0]; q.dailyRun = dy[1]; q.LoadDecor(A(f[20], Decor.Kinds * 2)); } if (f.Length >= 17) { q.club = Club.Load(A(f[15], Club.Fields)); q.self = A(f[16], 4).Select(x => Math.Max(0, Math.Min(Training.Max, x))).ToArray(); q.lesson = A(f[12], Lesson.Count + 1); q.pro = A(f[13], ProDrill.Count); q.proBest = A(f[14], ProDrill.Count); } if (f.Length >= 12) { q.total = A(f[10], Counted, 7); q.medal = A(f[11], Medals.Length, 12); }   // bản cũ chưa có danh hiệu
                foreach (var o in f[5].Split(',')) if (Shop.Any(i => i.Key == o) || Prizes.Any(i => i.Key == o)) q.owned.Add(o);
                for (int k = 0; k < 3; k++) if (!q.owned.Contains(k + "." + q.wear[k])) q.wear[k] = -1;
                if (q.task.Any(t => t < 0 || t >= Pool.Length)) q.day = 0;
                if (q.day == 0) q.task = new int[3];
                return q;
            }
            catch (Exception e) when (e is FormatException || e is OverflowException) { return p; }
        }
    }
}
