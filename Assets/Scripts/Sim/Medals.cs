using System;
using System.Linq;

namespace Pickle
{
    /// Số đếm từ trước tới nay; từ Stars trở đi tính từ dữ liệu khác nên không lưu riêng. Thêm loại đếm mới thì chèn ngay trước Stars.
    public enum Stat { Games, Wins, Smashes, Winners, Rally, Kmh, Cups, Served, TeamWins, Daily, Titles, Stars, Items, Lessons, Pros, Club, Self, Decor, Hearts, Grads, Deals }
    public class Medal { public string name, what; public Stat stat; public int need, coins; public Medal(string n, string w, Stat s, int c, int p) { name = n; what = w; stat = s; need = c; coins = p; } }

    public partial class Progress
    {
        public const int Counted = (int)Stat.Stars, PerPage = 12;
        public static readonly Medal[] Medals =
        {
            new Medal("Warm-up", "Matches played", Stat.Games, 5, 30), new Medal("Taste of victory", "Matches won", Stat.Wins, 10, 80), new Medal("Court legend", "Matches won", Stat.Wins, 100, 400), new Medal("Cup king", "Cups", Stat.Cups, 3, 250),
            new Medal("Hammer arm", "Smashes", Stat.Smashes, 50, 80), new Medal("Thunder", "Smashes", Stat.Smashes, 300, 300), new Medal("Sharpshooter", "Winners", Stat.Winners, 100, 150), new Medal("Rocket", "Fastest shot", Stat.Kmh, 95, 100),
            new Medal("Marathon", "Longest rally", Stat.Rally, 20, 100), new Medal("Star hunter", "Stars earned", Stat.Stars, 30, 200), new Medal("Full sky", "Stars earned", Stat.Stars, 60, 600), new Medal("Fashion star", "Items owned", Stat.Items, 8, 150),
            // thêm danh hiệu mới thì nối vào cuối để bản lưu cũ vẫn khớp
            new Medal("Good student", "Coach stars", Stat.Lessons, 15, 120), new Medal("Top of the class", "Coach stars", Stat.Lessons, 30, 300), new Medal("Drill lover", "Pro drill stars", Stat.Pros, 20, 200), new Medal("Iron body", "Personal upgrades", Stat.Self, 10, 200),
            new Medal("Front desk", "Guests served", Stat.Served, 100, 100), new Medal("Full house", "Guests served", Stat.Served, 1000, 400), new Medal("Grand opening", "Club upgrades", Stat.Club, 15, 200), new Medal("Decorator", "Decorations owned", Stat.Decor, 6, 150),
            new Medal("Team captain", "Club team wins", Stat.TeamWins, 5, 150), new Medal("Home pride", "Club team wins", Stat.TeamWins, 20, 400), new Medal("Problem solver", "Challenges won", Stat.Daily, 7, 200), new Medal("Season champion", "League titles", Stat.Titles, 1, 400),
            new Medal("Friendly face", "Hearts from regulars", Stat.Hearts, 10, 100), new Medal("Everyone's friend", "Hearts from regulars", Stat.Hearts, 45, 400), new Medal("Mentor", "Students graduated", Stat.Grads, 2, 150), new Medal("Star maker", "Students graduated", Stat.Grads, 10, 500),
            new Medal("Good partner", "Sponsor deals done", Stat.Deals, 3, 120), new Medal("Big business", "Sponsor deals done", Stat.Deals, 20, 500),
        };
        public int[] total = new int[Counted], medal = new int[Medals.Length];
        public int Value(Stat s) => s == Stat.Stars ? StarSum : s == Stat.Items ? owned.Count : s == Stat.Lessons ? lesson.Sum() : s == Stat.Pros ? pro.Sum() : s == Stat.Club ? club.Sum : s == Stat.Self ? self.Sum() : s == Stat.Decor ? DecorSum : s == Stat.Hearts ? club.HeartSum : s == Stat.Grads ? club.grads : s == Stat.Deals ? club.deals : total[(int)s];
        public bool MedalReady(int i) => medal[i] == 0 && Value(Medals[i].stat) >= Medals[i].need;
        public int TakeMedal(int i) { if (!MedalReady(i)) return 0; medal[i] = 1; coins += Medals[i].coins; return Medals[i].coins; }
        public void Count(bool win, int smashes, int winners, int rally, int kmh, bool cup)
        {
            total[0]++; if (win) total[1]++; total[2] += smashes; total[3] += winners; total[4] = Math.Max(total[4], rally); total[5] = Math.Max(total[5], kmh); if (cup) total[6]++;
        }
    }
}
