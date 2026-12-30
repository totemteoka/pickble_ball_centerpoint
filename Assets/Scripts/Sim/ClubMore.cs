using System;
using System.Linq;

namespace Pickle
{
    /// Phần sâu của câu lạc bộ: thuê nhân viên, mở khu mới, khách VIP và các mục tiêu dài hơi. Mỗi thứ mở theo cấp nhân vật.
    public partial class Club
    {
        public class Extra { public string name, what; public int level, cost; }
        static Extra X(string n, string w, int l, int c) => new Extra { name = n, what = w, level = l, cost = c };
        public static readonly Extra[] Staff =
        {
            X("Ball kid", "Picks up tips for you", 5, 60), X("Receptionist", "Guests wait longer", 7, 110), X("Groundskeeper", "Guests rate you higher", 10, 170), X("Barista", "Drinks earn more", 13, 230), X("Manager", "Earns more while you are away", 18, 340),
        };
        public static readonly Extra[] Areas = { X("Gym", "Guests warm up here", 8, 220), X("Kids corner", "Families stay longer", 12, 340), X("Pool", "Guests relax after a game", 16, 480) };
        public const int Top = 3, VipLevel = 9, VipPay = 5;
        public readonly int[] staff = new int[Staff.Length], area = new int[Areas.Length], goal = new int[6]; public int cups, vips;

        static int Price(Extra x, int at) => at >= Top ? 0 : at == 0 ? x.cost : at == 1 ? x.cost * 5 / 2 : x.cost * 5;
        public int StaffCost(int i) => Price(Staff[i], staff[i]); public int AreaCost(int i) => Price(Areas[i], area[i]);
        static bool Buy(int cost, int level, ref int at, Progress p) { if (cost == 0 || p.Level < level || p.coins < cost) return false; p.coins -= cost; at++; p.Track(Task.Upgrade, 1); return true; }
        public bool Hire(int i, Progress p) => Buy(StaffCost(i), Staff[i].level, ref staff[i], p);
        public bool Expand(int i, Progress p) => Buy(AreaCost(i), Areas[i].level, ref area[i], p);
        /// Khu đất phía sau hiện ra khi tới cấp mở khu đầu tiên.
        public bool Annex(Progress p) => p.Level >= Areas[0].level || area.Sum() > 0;

        // ---------- Tác dụng ----------
        public float Patience => 40 + 14 * staff[1]; public float DrinkPay => CafePay * (1 + 0.25f * staff[3]);
        public int AwayCap => AwayMax + 60 * staff[4]; public float AwayBoost => 1 + 0.4f * staff[4];
        public static readonly float[] AreaPay = { 0.7f, 0.9f, 1.2f }; public float AreaOdds(int i) => 0.045f * area[i];
        public float AreaRate { get { float s = 0; for (int i = 0; i < area.Length; i++) s += AreaOdds(i) * AreaPay[i]; return s; } }
        public int VipTip => (int)Math.Round((5 + rating / 20f) * Scale);

        // ---------- Mục tiêu nhiều nấc ----------
        public static readonly string[] Aims = { "Guests served", "Club earnings", "Tournaments hosted", "VIP guests", "Club upgrades", "Days open" };
        static readonly int[][] Need = { new[] { 50, 200, 600, 1500, 4000, 10000 }, new[] { 100, 500, 2000, 6000, 15000, 40000 }, new[] { 1, 3, 8, 20, 45, 100 }, new[] { 1, 5, 15, 40, 100, 250 }, new[] { 3, 8, 16, 26, 38, 50 }, new[] { 3, 7, 15, 30, 60, 120 } };
        static readonly int[] Prize = { 20, 45, 90, 170, 300, 500 }; public const int Steps = 6;
        public int Now(int g, Progress p) => g == 0 ? p.total[(int)Stat.Served] : g == 1 ? earned : g == 2 ? cups : g == 3 ? vips : g == 4 ? Sum + staff.Sum() + area.Sum() + land : day;
        public int Aim(int g) => Need[g][Math.Min(goal[g], Steps - 1)]; public int Reward(int g) => goal[g] >= Steps ? 0 : Prize[goal[g]];
        public bool Ready(int g, Progress p) => goal[g] < Steps && Now(g, p) >= Aim(g);
        public int Claim(int g, Progress p) { if (!Ready(g, p)) return 0; int c = Reward(g); goal[g]++; p.coins += c; return c; }
        /// Có việc nào làm được ngay ở thẻ này không (0 xây, 1 nhân viên, 2 khu mới, 3 mục tiêu), để hiện chấm báo.
        public bool Hot(int tab, Progress p)
        {
            if (tab == 3) return Enumerable.Range(0, goal.Length).Any(g => Ready(g, p));
            if (tab == 1) return Enumerable.Range(0, Staff.Length).Any(i => staff[i] == 0 && p.Level >= Staff[i].level && p.coins >= StaffCost(i));
            return tab == 2 && Enumerable.Range(0, Areas.Length).Any(i => area[i] == 0 && p.Level >= Areas[i].level && p.coins >= AreaCost(i)) || tab == 2 && land < Lots && p.Level >= NextLot && p.coins >= LandCost;
        }
        /// Tên những thứ ở sân vừa mở khi lên cấp.
        public static string[] OpenAt(int from, int to) => Staff.Concat(Areas).Append(X("VIP guests", "", VipLevel, 0)).Append(X("Sponsors", "", DealLevel, 0)).Append(X("Student", "", KidLevel, 0)).Concat(LotLevel.Select(l => X("More land", "", l, 0))).Where(x => x.level > from && x.level <= to).Select(x => x.name).ToArray();

        int[] SaveMore() => staff.Concat(area).Concat(goal).Concat(new[] { cups, vips }).Concat(SaveBrand()).ToArray();
        void LoadMore(int[] a, int k)
        {
            foreach (var (to, top) in new[] { (staff, Top), (area, Top), (goal, Steps) }) for (int i = 0; i < to.Length; i++) to[i] = Math.Max(0, Math.Min(top, a[k++])); cups = Math.Max(0, a[k++]); vips = Math.Max(0, a[k++]); LoadBrand(a, k);
        }
    }
}
