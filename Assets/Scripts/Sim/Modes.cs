using System;
using System.Collections.Generic;
using System.Linq;

namespace Pickle
{
    /// Thử thách mỗi ngày: một tình huống khó, ai mở game cùng ngày cũng gặp đúng tình huống đó.
    public class Daily
    {
        public string name; public int target, a, b, need, venue, time; public Level level; public bool solo; public Goal goal; public int[] cast;
        static Daily D(string n, Level l, int target, int a, int b, Goal g = Goal.Win, int need = 0, bool solo = false) => new Daily { name = n, level = l, target = target, a = a, b = b, goal = g, need = need, solo = solo };
        public static readonly Daily[] Kinds =
        {
            D("Comeback", Level.Easy, 11, 7, 10), D("Smash party", Level.Easy, 7, 0, 0, Goal.Smashes, 4), D("One on one", Level.Normal, 7, 3, 4, solo: true), D("Fortress", Level.Easy, 7, 0, 0, Goal.HoldTo, 3),
            D("Match point down", Level.Normal, 11, 9, 10), D("Marathon match", Level.Normal, 7, 0, 0, Goal.Rally, 14), D("Uphill", Level.Easy, 11, 4, 8),
        };
        public static Daily Get(int day, int you, int mate)
        {
            var k = Kinds[(day * 3 + day / 7) % Kinds.Length]; var d = (Daily)k.MemberwiseClone(); d.venue = day * 5 % 4; d.time = day % 3; var rng = new Random(day * 31 + 7);
            var o = Enumerable.Range(0, GameConfig.Roster.Length).Where(x => x != you && x != mate).OrderBy(_ => rng.Next()).ToList(); d.cast = new[] { you, mate, o[0], o[1] }; return d;
        }
        /// Hai bit: thắng trận, và đạt điều kiện thêm.
        public int Judge(bool win, int theirs, int smashes, int rally) => (win ? 1 : 0) | (goal == Goal.Win || goal == Goal.Smashes && smashes >= need || goal == Goal.HoldTo && theirs <= need || goal == Goal.Rally && rally >= need ? 2 : 0);
    }

    /// Mùa giải theo tháng: sáu câu lạc bộ, gặp nhau hai lượt; hai đội đầu lên hạng, hai đội cuối xuống hạng.
    public class Season
    {
        public const int Teams = 6, Rounds = 10, Fields = 16, Divisions = 3;
        public static readonly string[] Clubs = { "Your team", "Harbor Club", "Riverside", "Palm Court", "Night Owls", "Old Town" };
        static readonly int[] Prize = { 250, 160, 100, 70, 50, 40 };
        public int month, div, round, rank; public int[] won = new int[Teams], diff = new int[Teams];   // rank 0 là chưa xong mùa
        public static int Month(DateTime d) => d.Year * 12 + d.Month - 1;
        public static int DaysLeft(DateTime d) => DateTime.DaysInMonth(d.Year, d.Month) - d.Day + 1;
        public bool Over => rank > 0; public Level Level => (Level)div; public int Target => 7; public int Venue => (Foe + round / 5) % 4; public int Time => round % 3;
        /// Sang tháng mới: lên hoặc xuống hạng theo mùa vừa xong. Mùa bỏ dở thì giữ nguyên hạng.
        public bool Sync(int now)
        {
            if (month == now) return false; if (rank == 1 || rank == 2) div = Math.Min(Divisions - 1, div + 1); else if (rank >= Teams - 1) div = Math.Max(0, div - 1);
            month = now; round = rank = 0; won = new int[Teams]; diff = new int[Teams]; return true;
        }
        /// Ba cặp của một vòng, đội 0 là đội bạn và luôn ở cặp đầu.
        static (int, int)[] Pairs(int r) { int O(int i) => 1 + (i + r) % 5; return new[] { (0, O(0)), (O(1), O(4)), (O(2), O(3)) }; }
        public int Foe => Pairs(Math.Min(round, Rounds - 1))[0].Item2;
        /// Hai người đại diện của một đội.
        public int[] Faces(int team, int you, int mate)
        {
            var rng = new Random(month); var o = Enumerable.Range(0, GameConfig.Roster.Length).Where(x => x != you && x != mate).OrderBy(_ => rng.Next()).ToArray(); if (team == 0) return new[] { you, mate };
            var p = new[] { (0, 1), (2, 3), (4, 5), (0, 2), (1, 4) }[team - 1]; return new[] { o[p.Item1], o[p.Item2] };
        }
        public int[] Table() => Enumerable.Range(0, Teams).OrderByDescending(t => won[t]).ThenByDescending(t => diff[t]).ThenBy(t => t).ToArray();
        void Book(int a, int b, bool first, int by) { won[first ? a : b]++; diff[first ? a : b] += by; diff[first ? b : a] -= by; }
        /// Ghi kết quả trận của bạn, hai trận còn lại của vòng tự tính.
        public void Play(bool win, int by)
        {
            if (Over || round >= Rounds) return; var rng = new Random(month * 101 + round); var p = Pairs(round); Book(0, p[0].Item2, win, Math.Abs(by));
            for (int i = 1; i < 3; i++) { double S(int t) => new Random(month * 13 + t).NextDouble(); double odds = 0.5 + (S(p[i].Item1) - S(p[i].Item2)) * 0.5; Book(p[i].Item1, p[i].Item2, rng.NextDouble() < odds, rng.Next(2, 6)); }
            if (++round == Rounds) rank = Array.IndexOf(Table(), 0) + 1;
        }
        public int Coins => rank == 0 ? 0 : Prize[rank - 1] * (2 + div) / 2;
        /// Bộ đồ của mùa: xuân, hạ, thu, đông theo tháng.
        public int Outfit => (month % 12 + 10) % 12 / 3;
        public int[] Save() => new[] { month, div, round, rank }.Concat(won).Concat(diff).ToArray();
        public static Season Load(int[] a) => new Season { month = a[0], div = Math.Max(0, Math.Min(Divisions - 1, a[1])), round = Math.Max(0, Math.Min(Rounds, a[2])), rank = Math.Max(0, Math.Min(Teams, a[3])), won = a.Skip(4).Take(Teams).ToArray(), diff = a.Skip(10).Take(Teams).ToArray() };
    }

    /// Đội của câu lạc bộ: khách quen được mời vào đội, tập bằng xu, rồi đi đánh với câu lạc bộ khác.
    public class Crew
    {
        public const int Size = 12, Max = 5, Fields = Size + 3;
        public static readonly Character[] Guests =
        {
            new Character("Ben", 4, 4, 4), new Character("Mia", 5, 3, 5), new Character("Leo", 4, 6, 3), new Character("Zoe", 6, 3, 5), new Character("Sam", 5, 5, 5), new Character("Ivy", 5, 4, 7),
            new Character("Max", 5, 7, 4), new Character("Lily", 7, 4, 5), new Character("Noah", 6, 6, 5), new Character("Ruby", 6, 5, 7), new Character("Tom", 6, 8, 5), new Character("Nora", 7, 5, 7),
        };
        static readonly int[] Meet = { 0, 0, 20, 50, 90, 140, 200, 280, 380, 500, 650, 800 }, Hire = { 30, 30, 45, 60, 75, 90, 110, 130, 150, 180, 210, 250 }, Train = { 50, 90, 140, 200, 280 };
        public int[] lv = new int[Size]; public int a = -1, b = -1, wins;   // lv 0 là chưa mời, 1 là mới vào đội
        public static int Needs(int i) => Meet[i];
        public bool In(int i) => lv[i] > 0; public bool Starts(int i) => i == a || i == b; public bool Ready => a >= 0 && b >= 0; public int Count => lv.Count(x => x > 0);
        /// Giá mời hoặc giá tập bậc kế, 0 là hết bậc.
        public int Cost(int i) => lv[i] == 0 ? Hire[i] : lv[i] > Max ? 0 : Train[lv[i] - 1];
        public bool Pay(int i, Progress p)
        {
            int c = Cost(i); if (c == 0 || p.coins < c || lv[i] == 0 && p.total[(int)Stat.Served] < Meet[i]) return false; p.coins -= c; lv[i]++; if (lv[i] == 1) { if (a < 0) a = i; else if (b < 0) b = i; } return true;
        }
        /// Cho vào đội hình; người ra sân lâu hơn nhường chỗ.
        public bool Pick(int i) { if (!In(i) || Starts(i)) return false; if (a < 0) a = i; else { if (b >= 0) a = b; b = i; } return true; }
        /// Chỉ số sau khi tập: mỗi bậc nhích lên một chút, đủ năm bậc thì mỗi mục hơn 3.
        public static Character At(int i, int level) { var g = Guests[i]; int N(int v, int k) => Math.Min(10, v + (level * 3 + k) / 5); return new Character(g.name, N(g.speed, 0), N(g.power, 1), N(g.control, 2)); }
        public Character Of(int i) => At(i, Math.Max(0, lv[i] - 1));
        // ---------- Câu lạc bộ bạn sắp gặp ----------
        public int FoeClub => 1 + wins % 5; public int FoeLevel => Math.Min(Max, wins / 3); public Level Level => wins < 6 ? Level.Easy : wins < 16 ? Level.Normal : Level.Pro; public int Venue => wins % 4; public int Target => 7;
        public int[] Foes { get { var rng = new Random(wins * 17 + 5); var o = Enumerable.Range(0, Size).Where(i => !Starts(i)).OrderBy(_ => rng.Next()).ToArray(); return new[] { o[0], o[1] }; } }
        public int Prize(bool win) => win ? 25 + 3 * Math.Min(wins, 15) : 8;
        public int[] Save() => lv.Concat(new[] { a, b, wins }).ToArray();
        public static Crew Load(int[] x)
        {
            var c = new Crew { wins = Math.Max(0, x[14]) }; for (int i = 0; i < Size; i++) c.lv[i] = Math.Max(0, Math.Min(Max + 1, x[i])); bool Ok(int i) => i >= 0 && i < Size && c.lv[i] > 0; if (Ok(x[12])) c.a = x[12]; if (Ok(x[13]) && x[13] != c.a) c.b = x[13]; if (c.a < 0) { c.a = c.b; c.b = -1; } return c;
        }
    }

    /// Trang trí câu lạc bộ: màu sân, cây, biển hiệu, đồng phục. Kiểu đầu có sẵn, còn lại mua bằng xu.
    public static class Decor
    {
        public const int Kinds = 4, Styles = 5; public static readonly string[] Names = { "Court colors", "Trees", "Sign", "Uniform" }; static readonly int[] Price = { 0, 80, 140, 220, 320 };
        /// Hai màu của mỗi kiểu, dùng cho cả ô chọn lẫn khu sân 3D.
        public static readonly (int, int)[][] Paint =
        {
            new[] { (0x1F8A84, 0x1F5FA8), (0x2B6CB8, 0x57A7E8), (0x7A4A8C, 0xE77FA0), (0xC9622F, 0x1F7F8A), (0x23262E, 0xB98A22) },
            new[] { (0x4E8F3A, 0x6BA544), (0xE88FB0, 0xF7C4D6), (0xD9772B, 0xF0B03A), (0x3E8F4E, 0x8CC63F), (0xDCEBF0, 0x9CC4D4) },
            new[] { (0x14746F, 0xF7B82C), (0xC8282C, 0xF4F1E8), (0x24406A, 0x57A7E8), (0xD8608C, 0xFBF2F4), (0x1E2026, 0xE0B040) },
            new[] { (0x14746F, 0xF7B82C), (0xC8282C, 0xF4F1E8), (0x2B5FB0, 0xBFE0F5), (0xD8608C, 0xFBF2F4), (0x1E2026, 0xE0B040) },
        };
        public static int Cost(int style) => Price[style];
    }

    public partial class Progress
    {
        /// Đồ không bán: bốn bộ đầu ở cuối mùa giải, bốn bộ sau ở sự kiện, theo thứ tự Fest.
        public static readonly Item[] Prizes = { new Item(Wear.Outfit, 8, "Spring bloom", 0), new Item(Wear.Outfit, 9, "Summer wave", 0), new Item(Wear.Outfit, 10, "Autumn leaf", 0), new Item(Wear.Outfit, 11, "Winter frost", 0),
            new Item(Wear.Outfit, 12, "Midnight sparkle", 0), new Item(Wear.Outfit, 13, "Lucky red", 0), new Item(Wear.Outfit, 14, "Sunny splash", 0), new Item(Wear.Outfit, 15, "Santa suit", 0) };
        public Crew crew = new Crew(); public Season season = new Season(); public int dailyDay, dailyRun; public int[] decor = new int[Decor.Kinds], decorOwn = { 1, 1, 1, 1 };

        // ---------- Thử thách ngày ----------
        public bool DailyDone(int today) => dailyDay == today; public int DailyStreak(int today) => dailyDay >= today - 1 ? dailyRun : 0;
        public int DailyPrize(int today) => 60 + 10 * Math.Min(4, DailyDone(today) ? dailyRun - 1 : DailyStreak(today));
        public int WinDaily(int today) { if (DailyDone(today)) return 0; int c = DailyPrize(today); dailyRun = DailyStreak(today) + 1; dailyDay = today; coins += c; total[(int)Stat.Daily]++; Track(Task.Challenge, 1); return c; }

        // ---------- Mùa giải ----------
        /// Ghi một trận mùa giải; trả về xu thưởng cuối mùa, fresh là vừa nhận bộ đồ mới.
        public int PlaySeason(bool win, int by, out bool fresh)
        {
            fresh = false; if (season.Over) return 0; season.Play(win, by); if (!season.Over) return 0; int c = season.Coins; if (season.rank == 1) total[(int)Stat.Titles]++;
            if (season.rank <= 2) { fresh = owned.Add(Prizes[season.Outfit].Key); if (!fresh) c += 150; } coins += c; return c;
        }

        // ---------- Đội câu lạc bộ ----------
        public int PlayCrew(bool win) { int c = crew.Prize(win); coins += c; club.rating = Math.Max(5, Math.Min(100, club.rating + (win ? 2 : 0))); if (win) { crew.wins++; total[(int)Stat.TeamWins]++; } Track(Task.Team, 1); return c; }

        // ---------- Trang trí ----------
        public bool Has(int kind, int style) => (decorOwn[kind] >> style & 1) != 0;
        public bool Paint(int kind, int style) { if (!Has(kind, style)) { if (coins < Decor.Cost(style)) return false; coins -= Decor.Cost(style); decorOwn[kind] |= 1 << style; } decor[kind] = style; return true; }
        public int DecorSum { get { int n = 0; foreach (int m in decorOwn) for (int s = 1; s < Decor.Styles; s++) n += m >> s & 1; return n; } }
        void LoadDecor(int[] x) { for (int k = 0; k < Decor.Kinds; k++) { decorOwn[k] = x[4 + k] & 31 | 1; decor[k] = x[k] >= 0 && x[k] < Decor.Styles && Has(k, x[k]) ? x[k] : 0; } }
    }
}
