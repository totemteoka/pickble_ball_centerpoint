using System;
using System.Linq;

namespace Pickle
{
    /// Quản lý sân: nâng cấp, giá vé, đánh giá và tiền thu. Khách ra vào nằm ở ClubLife. Xu dùng chung với cửa hàng.
    public partial class Club
    {
        public class Place { public string name, what; public int cost; }
        public class Choice { public string text; public int coins, rating, crowd; }
        public class Event { public string text; public Choice a, b; }

        public const int CupEvery = 7, AwayMax = 120;   // vắng mặt chỉ tính tối đa ngần này phút
        public static readonly Place[] Places =
        {
            new Place { name = "Courts", what = "Room for more players", cost = 45 }, new Place { name = "Lights", what = "Open longer in the evening", cost = 30 }, new Place { name = "Café", what = "Guests spend more", cost = 35 },
            new Place { name = "Gear shop", what = "Sells balls and paddles", cost = 35 }, new Place { name = "Coaching", what = "Paid lessons every day", cost = 40 }, new Place { name = "Stands", what = "Bigger crowds at tournaments", cost = 40 },
        };
        static Choice C(string t, int coins, int rating, int crowd = 0) => new Choice { text = t, coins = coins, rating = rating, crowd = crowd };
        public static readonly Event[] Events =
        {
            new Event { text = "It starts to rain.", a = C("Dry the courts", -4, 3), b = C("Close for an hour", 0, -1, -20) },
            new Event { text = "Two groups booked the same court.", a = C("Offer free drinks", -3, 3), b = C("First come, first served", 0, -3) },
            new Event { text = "The net on one court is torn.", a = C("Replace it", -5, 2), b = C("Tape it up", 0, -3) },
            new Event { text = "A school asks for a free lesson.", a = C("Say yes", -3, 5), b = C("Charge half price", 4, -1) },
            new Event { text = "A guest says the music is too loud.", a = C("Turn it down", 0, 2, -5), b = C("Keep it on", 0, -2, 10) },
            new Event { text = "A famous player drops by.", a = C("Ask for a show match", 0, 1, 25), b = C("Give them a quiet court", 0, 4) },
            new Event { text = "Players ask for new balls.", a = C("Open a new box", -4, 4), b = C("Keep the old ones", 0, -3) },
            new Event { text = "A sponsor wants a banner on the fence.", a = C("Accept", 8, -2), b = C("Keep the fence clean", 0, 2) },
            new Event { text = "A guest forgot their paddle.", a = C("Lend them one", -1, 3), b = C("Sell them one", 5, -1) },
            new Event { text = "A company wants to rent the club.", a = C("Rent it out", 12, -2, -20), b = C("Keep it open to all", 0, 3) },
            new Event { text = "The café ran out of ice.", a = C("Rush to buy more", -3, 2), b = C("Serve warm drinks", 0, -2) },
            new Event { text = "A child lost their ball.", a = C("Give them a new one", -1, 3), b = C("Help them look", 0, 1) },
        };
        public static readonly Event Cup = new Event { text = "Host a tournament today?", a = C("Host it", 0, 4), b = C("Normal day", 0, 0) };

        public int day = 1, rating = 50, price = 1, seen, spare, earned; public int[] lv = { 1, 0, 0, 0, 0, 0 };   // seen: phút cuối cùng còn ở sân
        public int Max(int f) => f == 0 ? BaseCourts + PerLot * land : 5;
        /// Giá nâng cấp lên bậc kế tiếp, 0 là đã hết bậc. Bậc đầu nửa giá để mở được sớm.
        public int Cost(int f) { if (lv[f] >= Max(f)) return 0; if (f == 0 && lv[0] >= BaseCourts) return 675 + 90 * (lv[0] - BaseCourts + 1); int n = f == 0 ? lv[f] - 1 : lv[f]; return n == 0 ? (Places[f].cost + 1) / 2 : Places[f].cost * (n + 1) * (n + 2) / 2; }
        public bool CupDay => day % CupEvery == 0;
        public int Sum => lv.Sum() - 1;
        public bool Upgrade(int f, Progress p) { int c = Cost(f); if (c == 0 || p.coins < c) return false; p.coins -= c; lv[f]++; p.Track(Task.Upgrade, 1); return true; }

        // ---------- Nhịp thu tiền ----------
        public float Fee => new[] { 0.55f, 0.8f, 1.15f }[price];
        public const float CafePay = 0.6f, ShopPay = 0.9f, PerCourt = 5.6f;   // PerCourt: khách mỗi phút một sân phục vụ nổi
        public float CafeOdds => 0.09f * lv[2]; public float ShopOdds => 0.07f * lv[3]; public float LessonGap => 20 - 3 * lv[4];
        public float Close => 19 + 0.8f * lv[1];
        /// Số khách muốn tới mỗi phút.
        public float Arrivals => (5 + rating * 0.07f + Sum * 0.75f + land * 5 + HeartSum * 0.03f) * new[] { 1.3f, 1f, 0.7f }[price];
        public int Goal => Math.Max(20, Math.Min(100, 50 + 2 * Sum + 4 * staff[2] + new[] { 8, 0, -14 }[price]));
        /// Xu mỗi phút khi sân đang mở.
        public float Rate => Math.Min(Arrivals, lv[0] * PerCourt) * (Fee + CafeOdds * DrinkPay + ShopOdds * ShopPay + AreaRate) + (lv[4] > 0 ? 60 / (LessonGap + 28) : 0);
        /// Tiền sân tự kiếm lúc bạn vắng mặt, ít hơn nhiều so với lúc có mặt.
        public int Away(int minute, Progress p)
        {
            int gone = seen > 1000000 && minute > seen ? Math.Min(AwayCap, minute - seen) : 0; seen = minute; int n = (int)(gone * Rate * 0.12f * AwayBoost); p.coins += n; earned += n; return n;
        }
        public float Scale => 1 + 0.25f * (Math.Min(BaseCourts, lv[0]) - 1) + 0.08f * Math.Max(0, lv[0] - BaseCourts);
        public int CupPrize => 10 + 9 * lv[5] + rating * 15 / 100;

        public int[] Save() => new[] { day, rating, price, seen, spare, earned }.Concat(lv).Concat(SaveMore()).Concat(SaveTown()).ToArray();
        public static Club Load(int[] a)
        {
            var c = new Club { day = Math.Max(1, a[0]), rating = Math.Max(5, Math.Min(100, a[1])), price = Math.Max(0, Math.Min(2, a[2])), land = Math.Max(0, Math.Min(Lots, a[28])), seen = a[3], spare = a[4], earned = a[5] }; for (int i = 0; i < 6; i++) c.lv[i] = Math.Max(i == 0 ? 1 : 0, Math.Min(c.Max(i), a[6 + i])); c.LoadMore(a, 12); c.LoadTown(a, 33); return c;
        }
        public const int Fields = 33 + TownFields, OldFields = 12;
    }

    /// Nâng cấp bản thân: mỗi bậc chỉ nhỉnh hơn một chút, áp dụng cho nhân vật bạn đang điều khiển.
    public static class Training
    {
        public static readonly (string name, string what)[] Kinds = { ("Footwork", "Run faster"), ("Power", "Hit harder"), ("Touch", "Aim more precisely"), ("Reach", "Get to wider balls") };
        public const int Max = 5; static readonly int[] Price = { 80, 160, 280, 440, 640 };
        public static int Cost(int level) => level >= Max ? 0 : Price[level];
        public static bool Train(Progress p, int k) { int c = Cost(p.self[k]); if (c == 0 || p.coins < c) return false; p.coins -= c; p.self[k]++; p.Track(Task.Upgrade, 1); return true; }
        public static void Apply(Progress p, Skill s) { s.speed *= 1 + 0.015f * p.self[0]; s.pace *= 1 + 0.015f * p.self[1]; s.sloppy *= 1 - 0.05f * p.self[2]; s.reach += 0.025f * p.self[3]; }
    }
}
