using System;
using System.Collections.Generic;
using System.Linq;

namespace Pickle
{
    /// Đời sống câu lạc bộ: khách quen thân dần, hoạt động do bạn tổ chức, hợp đồng tài trợ và một học trò nhỏ tập mỗi ngày.
    public partial class Club
    {
        // ---------- Khách quen: chính là 12 người có thể mời vào đội ----------
        public const int Hearts = 5; static readonly int[] Bond = { 2, 6, 14, 26, 44 }, BondPrize = { 8, 15, 25, 40, 80 };
        public static readonly string[] Bio =
        {
            "Always first through the gate.", "Plays a game before work every day.", "Smashes first, says sorry later.", "Runs here from across town.", "Brings snacks for everyone.", "Has the softest hands in the club.",
            "Talks to the ball. It listens.", "Teaches dance, and moves like it too.", "Keeps score for every court.", "Collects paddles of every color.", "Retired, but not from pickleball.", "Won a cup once and never brags.",
        };
        /// Hoạt động mà từng người thích nhất.
        public static readonly int[] Loves = { 0, 2, 1, 5, 1, 3, 4, 4, 0, 5, 2, 3 };
        public readonly int[] bond = new int[Crew.Size], bondGot = new int[Crew.Size];
        /// Khách quen bắt đầu ghé sân khi sân đã phục vụ đủ số khách.
        public static bool Known(int i, Progress p) => p.total[(int)Stat.Served] >= Crew.Needs(i);
        public int Heart(int i) { int h = 0; while (h < Hearts && bond[i] >= Bond[h]) h++; return h; }
        public int HeartSum => Enumerable.Range(0, Crew.Size).Sum(Heart);
        public int BondNext(int i) => Bond[Math.Min(Heart(i), Hearts - 1)];
        public void Warm(int i, int n) => bond[i] = Math.Min(Bond[Hearts - 1], bond[i] + n);
        public bool BondReady(int i) => bondGot[i] < Heart(i); public int BondCoins(int i) => bondGot[i] >= Hearts ? 0 : BondPrize[bondGot[i]];
        public int ClaimBond(int i, Progress p) { if (!BondReady(i)) return 0; int c = BondCoins(i); bondGot[i]++; p.coins += c; return c; }

        // ---------- Hoạt động ----------
        public class Fun { public string name, what, icon; public int level, rate, warm; public float crowd, spend, cost; }
        static Fun F(string n, string w, string icon, int level, float cost, float crowd, float spend, int rate, int warm = 0) => new Fun { name = n, what = w, icon = icon, level = level, cost = cost, crowd = crowd, spend = spend, rate = rate, warm = warm };
        public static readonly Fun[] Funs =
        {
            F("Free trial day", "Brings in many new faces", "ball", 5, 0.25f, 1.7f, 1, 2), F("Barbecue night", "Hungry guests spend more", "flame", 6, 0.3f, 1.2f, 1.6f, 3), F("Family day", "Bouncy castle for the kids", "people", 8, 0.4f, 1.4f, 1.3f, 4),
            F("Regulars' party", "All regulars like you more", "heart", 10, 0.4f, 1.1f, 1.1f, 3, 3), F("Music night", "A live band on stage", "s_wind", 13, 0.6f, 1.6f, 1.5f, 4), F("Fireworks show", "The whole town comes", "star", 17, 0.8f, 2, 1.6f, 6),
        };
        public const int FunRest = 4; public const float FunTime = 45; public readonly int[] funDay = new int[Funs.Length]; public int funs;   // funDay: ngày sân được tổ chức lại
        public int FunCost(int i) => Math.Max(5, (int)Math.Round(Rate * Funs[i].cost)); public int FunWait(int i) => Math.Max(0, funDay[i] - day);
        public bool CanHost(int i, Progress p) => p.Level >= Funs[i].level && FunWait(i) == 0 && p.coins >= FunCost(i);
        /// Tiền bán vé cuối buổi: luôn hơn vốn, sân được đánh giá cao thì hơn nhiều.
        public int FunPay(int cost) => (int)Math.Ceiling(cost * (1.3f + rating * 0.006f));

        // ---------- Tài trợ ----------
        public enum Ask { Serve, Earn, Host, Team }
        public class Sponsor { public string name, icon; public int color; }
        public static readonly Sponsor[] Sponsors =
        {
            new Sponsor { name = "Zesty Fizz", icon = "s_drop", color = 0x45B36B }, new Sponsor { name = "Puddle Shoes", icon = "s_dive", color = 0x2F9BE0 }, new Sponsor { name = "Bigga Bounce", icon = "ball", color = 0xE8743A },
            new Sponsor { name = "Oven & Crumb", icon = "flame", color = 0xD8363C }, new Sponsor { name = "Kitebird Trips", icon = "s_wind", color = 0x7A4A8C }, new Sponsor { name = "Moonlite Lamps", icon = "s_moon", color = 0x24406A },
        };
        public class Deal { public int who, need, days, coins; public Ask ask; }
        public const int DealLevel = 9; public Deal deal; public int dealFrom, dealEnd, deals;   // deals: số hợp đồng đã làm trọn
        /// Ba lời mời đang có, đổi sau mỗi hợp đồng và ba ngày một lần.
        public Deal[] Offers()
        {
            var rng = new Random(deals * 97 + day / 3 * 13 + 5); var who = Enumerable.Range(0, Sponsors.Length).OrderBy(_ => rng.Next()).ToArray(); var ask = Enumerable.Range(0, 4).OrderBy(_ => rng.Next()).ToArray();
            return Enumerable.Range(0, 3).Select(i =>
            {
                var d = new Deal { who = who[i], ask = (Ask)ask[i], days = 3 + rng.Next(3) }; float open = d.days * 1.3f, hard = 0.45f + 0.2f * (float)rng.NextDouble(), pay = Rate * open * (0.12f + hard * 0.25f);   // một ngày sân mở chừng 1,3 phút
                if (d.ask == Ask.Serve) d.need = Math.Max(10, (int)Math.Round(Math.Min(Arrivals, lv[0] * PerCourt) * open * hard / 5) * 5); else if (d.ask == Ask.Earn) d.need = Math.Max(20, (int)Math.Round(Rate * open * hard / 10) * 10); else if (d.ask == Ask.Host) { d.need = 2; d.days = 6; } else { d.need = 2 + rng.Next(2); d.days = 8; pay = 30 * d.need; }
                d.coins = (int)Math.Round((20 + pay) * (1 + 0.05f * Math.Min(10, deals)) / 5) * 5; return d;
            }).ToArray();
        }
        int Count(Ask a, Progress p) => a == Ask.Serve ? p.total[(int)Stat.Served] : a == Ask.Earn ? earned : a == Ask.Host ? funs : p.total[(int)Stat.TeamWins];
        public int DealNow(Progress p) => deal == null ? 0 : Math.Max(0, Math.Min(deal.need, Count(deal.ask, p) - dealFrom)); public bool DealReady(Progress p) => deal != null && DealNow(p) >= deal.need;
        public int DealDays => Math.Max(0, dealEnd - day);
        public bool Sign(int i, Progress p) { if (deal != null || p.Level < DealLevel || i < 0 || i > 2) return false; deal = Offers()[i]; dealFrom = Count(deal.ask, p); dealEnd = day + deal.days; return true; }
        public int ClaimDeal(Progress p) { if (!DealReady(p)) return 0; int c = deal.coins; p.coins += c; deal = null; deals++; return c; }
        /// Hết hạn mà chưa đủ thì mất hợp đồng; đủ rồi mà chưa nhận thì vẫn giữ.
        public bool DealLapsed(Progress p) { if (deal == null || day <= dealEnd || DealReady(p)) return false; deal = null; return true; }

        // ---------- Học trò ----------
        public const int KidLevel = 11, PerDay = 3, Course = 9, KidTop = 20; public static readonly string[] Medal = { "Bronze medal", "Silver medal", "Gold medal" }; static readonly int[] KidPrize = { 50, 90, 150 };
        public class Kid { public int name, love; public int[] skill = new int[4]; public int done; public int Sum => skill.Sum();
            /// Sức của học trò trong trận thật: môn nào tập nhiều thì chạy, đánh, đặt bóng hay với bóng tốt lên thấy rõ.
            public Skill Play => new Skill { speed = 0.90f + 0.013f * skill[0], pace = 0.92f + 0.011f * skill[1], sloppy = 1.25f - 0.026f * skill[2], reach = 0.008f * skill[3] };
        }
        /// Hai học trò của câu lạc bộ khác trong trận tốt nghiệp, đã tập đủ khoá như học trò của bạn.
        public Kid[] Rivals() { var rng = new Random(grads * 17 + 3); return Enumerable.Range(0, Persona.Names.Length).Where(n => kid == null || n != kid.name).OrderBy(_ => rng.Next()).Take(2).Select(n => new Kid { name = n, skill = new[] { 8, 8, 8, 8 } }).ToArray(); }
        public Kid kid; public int kidDay, kidUsed, grads, golds;   // kidDay: ngày thật của buổi tập gần nhất
        public bool KidOpen(Progress p) => p.Level >= KidLevel && lv[4] > 0;
        public Kid[] Kids() { var rng = new Random(grads * 31 + 11); var n = Enumerable.Range(0, Persona.Names.Length).OrderBy(_ => rng.Next()).ToArray(); var l = Enumerable.Range(0, 4).OrderBy(_ => rng.Next()).ToArray(); return Enumerable.Range(0, 3).Select(i => new Kid { name = n[i], love = l[i] }).ToArray(); }
        public bool Adopt(int i, Progress p) { if (kid != null || !KidOpen(p) || i < 0 || i > 2) return false; kid = Kids()[i]; return true; }
        public int KidLeft(int today) => kid == null ? 0 : kidDay == today ? Math.Max(0, PerDay - kidUsed) : PerDay;
        /// Một buổi tập: hợp năng khiếu thì tiến nhanh hơn. Trả về số điểm tăng, 0 là hôm nay hết buổi.
        public int Teach(int k, int today)
        {
            if (KidLeft(today) == 0 || kid.done >= Course) return 0; if (kidDay != today) { kidDay = today; kidUsed = 0; } kidUsed++; kid.done++; int n = 2 + new Random(grads * 1009 + kid.done * 31 + k * 7 + kid.name).Next(3) + (k == kid.love ? 1 : 0); n = Math.Min(n, KidTop - kid.skill[k]); kid.skill[k] += n; return n;
        }
        /// Tập đều cả bốn môn thì điểm cao hơn hẳn dồn vào một môn.
        public int KidScore => kid == null ? 0 : kid.Sum + 3 * kid.skill.Min() + lv[4];
        /// Thắng trận tốt nghiệp thì được cộng thêm điểm, nhưng tập đều vẫn quan trọng nhất.
        public int Graduate(Progress p, bool won, out int medal) { medal = -1; if (kid == null || kid.done < Course) return 0; int score = KidScore + (won ? 5 : 0); medal = score >= 49 ? 2 : score >= 42 ? 1 : 0; kid = null; grads++; if (medal == 2) golds++; int c = KidPrize[medal]; p.coins += c; rating = Math.Min(100, rating + 1 + medal); return c; }

        /// Có việc làm được ngay ở thẻ này không: 0 khách quen, 1 hoạt động, 2 tài trợ, 3 học trò.
        public bool TownHot(int tab, Progress p, int today) => tab == 0 ? Enumerable.Range(0, Crew.Size).Any(BondReady) : tab == 1 ? Enumerable.Range(0, Funs.Length).Any(i => funs == 0 && CanHost(i, p)) : tab == 2 ? p.Level >= DealLevel && (deal == null || DealReady(p)) : KidOpen(p) && (kid == null || KidLeft(today) > 0);

        // ---------- Lưu ----------
        const int TownFields = 50;
        IEnumerable<int> SaveTown() => bond.Concat(bondGot).Concat(funDay).Concat(deal == null ? new int[5] : new[] { deal.who + 1, (int)deal.ask, deal.need, deal.days, deal.coins }).Concat(new[] { dealFrom, dealEnd, deals, funs })
            .Concat(kid == null ? new int[7] : new[] { kid.name + 1, kid.love, kid.done }.Concat(kid.skill)).Concat(new[] { kidDay, kidUsed, grads, golds });
        void LoadTown(int[] a, int k)
        {
            int N(int max) => Math.Max(0, Math.Min(max, a[k++])); for (int i = 0; i < bond.Length; i++) bond[i] = N(Bond[Hearts - 1]); for (int i = 0; i < bond.Length; i++) bondGot[i] = Math.Min(Heart(i), N(Hearts)); for (int i = 0; i < funDay.Length; i++) funDay[i] = N(day + FunRest);
            var d = new Deal { who = N(Sponsors.Length) - 1, ask = (Ask)N(3), need = Math.Max(1, N(int.MaxValue)), days = N(99), coins = N(100000) }; deal = d.who < 0 ? null : d; dealFrom = N(int.MaxValue); dealEnd = N(int.MaxValue); deals = N(int.MaxValue); funs = N(int.MaxValue);
            var c = new Kid { name = N(Persona.Names.Length) - 1, love = N(3), done = N(Course) }; for (int i = 0; i < 4; i++) c.skill[i] = N(KidTop); kid = c.name < 0 ? null : c; kidDay = N(int.MaxValue); kidUsed = N(PerDay); grads = N(int.MaxValue); golds = N(int.MaxValue);
        }
    }
}
