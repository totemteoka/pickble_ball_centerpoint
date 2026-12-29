using System;
using System.Linq;

namespace Pickle
{
    /// Quản lý sân: mở cửa từng ngày, xử lý chuyện phát sinh, lấy xu nâng cấp sân. Xu dùng chung với cửa hàng.
    public class Club
    {
        public class Place { public string name, what; public int cost; }
        public class Choice { public string text; public int coins, rating, crowd; }
        public class Event { public string text; public Choice a, b; }
        public class Day { public Event ev; public bool cup; public int demand, guests, turned, income, costs, net, rating; public bool done; }

        public const int PerDay = 6, CupEvery = 7;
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
        };
        public static readonly Event Cup = new Event { text = "Host a tournament today?", a = C("Host it", 0, 4), b = C("Normal day", 0, 0) };

        public int day = 1, rating = 50, price = 1, runDay, runs, earned; public int[] lv = { 1, 0, 0, 0, 0, 0 }; public Day today;
        public int Max(int f) => f == 0 ? 6 : 5;
        /// Giá nâng cấp lên bậc kế tiếp, 0 là đã hết bậc.
        public int Cost(int f) => lv[f] >= Max(f) ? 0 : Places[f].cost * (lv[f] + 1) * (lv[f] + (f == 0 ? 0 : 2)) / 2;
        public int Room => lv[0] * (8 + 2 * lv[1]);
        public int Left(int date) => runDay == date ? Math.Max(0, PerDay - runs + (Pending ? 1 : 0)) : PerDay;
        /// Đã mở cửa mà chưa chốt (bạn rời trang giữa chừng): vào lại thì làm tiếp ngày đó.
        public bool Pending => today != null && !today.done;
        public bool CupDay => day % CupEvery == 0;
        int Sum => lv.Sum() - 1;

        public bool Upgrade(int f, Progress p) { int c = Cost(f); if (c == 0 || p.coins < c || Pending) return false; p.coins -= c; lv[f]++; return true; }

        /// Mở cửa ngày mới: số khách muốn tới tuỳ đánh giá, giá vé và cơ sở; giữa ngày có một chuyện phải quyết.
        public Day Open(int date, Random rng)
        {
            if (Pending || Left(date) == 0) return null; if (runDay != date) { runDay = date; runs = 0; } runs++;
            float want = (6 + rating * 0.20f + Sum * 1.1f) * new[] { 1.35f, 1f, 0.68f }[price] * (0.88f + 0.24f * (float)rng.NextDouble());
            return today = new Day { cup = CupDay, ev = CupDay ? Cup : Events[rng.Next(Events.Length)], demand = (int)Math.Round(want), guests = Math.Min(Room, (int)Math.Round(want)) };
        }
        /// Chốt ngày theo lựa chọn; tiền lời cộng thẳng vào xu của bạn.
        public Day Close(bool first, Progress p)
        {
            var d = today; if (d == null || d.done) return null; var c = first ? d.ev.a : d.ev.b; float scale = 1 + 0.25f * (lv[0] - 1); bool host = d.cup && first; int want = (int)Math.Round(d.demand * (100 + c.crowd) / 100f);
            d.guests = Math.Min(Room, want); d.turned = want - d.guests; float each = new[] { 0.65f, 0.95f, 1.35f }[price] + 0.05f * lv[2] + 0.05f * lv[3];
            d.income = (int)Math.Round(d.guests * each + lv[4] * 1.6f + (host ? 8 + 9 * lv[5] + rating * 0.15f : 0) + Math.Max(0, c.coins) * scale); d.costs = (int)Math.Round((lv[0] - 1) * 1.5f + (Sum - lv[0] + 1) * 0.4f + Math.Max(0, -c.coins) * scale); d.net = Math.Max(-p.coins, d.income - d.costs);
            int goal = 45 + 2 * Sum, before = rating; rating += c.rating + Math.Sign(goal - rating) * Math.Min(2, Math.Abs(goal - rating)) + (price == 0 ? 2 : price == 2 ? -3 : 0) - Math.Min(4, d.turned / 4); rating = Math.Max(5, Math.Min(100, rating)); d.rating = rating - before;
            p.coins += d.net; earned = Math.Max(0, earned + d.net); day++; d.done = true; return d;
        }

        public int[] Save() => new[] { day, rating, price, runDay, runs, earned }.Concat(lv).ToArray();
        public static Club Load(int[] a)
        {
            var c = new Club { day = Math.Max(1, a[0]), rating = Math.Max(5, Math.Min(100, a[1])), price = Math.Max(0, Math.Min(2, a[2])), runDay = a[3], runs = a[4], earned = a[5] }; for (int i = 0; i < 6; i++) c.lv[i] = Math.Max(i == 0 ? 1 : 0, Math.Min(c.Max(i), a[6 + i])); return c;
        }
        public const int Fields = 12;
    }

    /// Nâng cấp bản thân: mỗi bậc chỉ nhỉnh hơn một chút, áp dụng cho nhân vật bạn đang điều khiển.
    public static class Training
    {
        public static readonly (string name, string what)[] Kinds = { ("Footwork", "Run faster"), ("Power", "Hit harder"), ("Touch", "Aim more precisely"), ("Reach", "Get to wider balls") };
        public const int Max = 5; static readonly int[] Price = { 80, 160, 280, 440, 640 };
        public static int Cost(int level) => level >= Max ? 0 : Price[level];
        public static bool Train(Progress p, int k) { int c = Cost(p.self[k]); if (c == 0 || p.coins < c) return false; p.coins -= c; p.self[k]++; return true; }
        public static void Apply(Progress p, Skill s) { s.speed *= 1 + 0.015f * p.self[0]; s.pace *= 1 + 0.015f * p.self[1]; s.sloppy *= 1 - 0.05f * p.self[2]; s.reach += 0.025f * p.self[3]; }
    }
}
