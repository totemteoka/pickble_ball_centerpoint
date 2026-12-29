using System;
using System.Linq;

namespace Pickle
{
    /// Số đếm từ trước tới nay; ba loại cuối tính từ dữ liệu khác nên không lưu riêng.
    public enum Stat { Games, Wins, Smashes, Winners, Rally, Kmh, Cups, Stars, Items }
    public class Medal { public string name, what; public Stat stat; public int need, coins; public Medal(string n, string w, Stat s, int c, int p) { name = n; what = w; stat = s; need = c; coins = p; } }

    public partial class Progress
    {
        public const int Counted = 7;
        public static readonly Medal[] Medals =
        {
            new Medal("Warm-up", "Matches played", Stat.Games, 5, 30), new Medal("Taste of victory", "Matches won", Stat.Wins, 10, 80), new Medal("Court legend", "Matches won", Stat.Wins, 100, 400), new Medal("Cup king", "Cups", Stat.Cups, 3, 250),
            new Medal("Hammer arm", "Smashes", Stat.Smashes, 50, 80), new Medal("Thunder", "Smashes", Stat.Smashes, 300, 300), new Medal("Sharpshooter", "Winners", Stat.Winners, 100, 150), new Medal("Rocket", "Fastest shot", Stat.Kmh, 95, 100),
            new Medal("Marathon", "Longest rally", Stat.Rally, 20, 100), new Medal("Star hunter", "Stars earned", Stat.Stars, 30, 200), new Medal("Full sky", "Stars earned", Stat.Stars, 60, 600), new Medal("Fashion star", "Items owned", Stat.Items, 8, 150),
        };
        public int[] total = new int[Counted], medal = new int[Medals.Length];
        public int Value(Stat s) => s == Stat.Stars ? StarSum : s == Stat.Items ? owned.Count : total[(int)s];
        public bool MedalReady(int i) => medal[i] == 0 && Value(Medals[i].stat) >= Medals[i].need;
        public int TakeMedal(int i) { if (!MedalReady(i)) return 0; medal[i] = 1; coins += Medals[i].coins; return Medals[i].coins; }
        public void Count(bool win, int smashes, int winners, int rally, int kmh, bool cup)
        {
            total[0]++; if (win) total[1]++; total[2] += smashes; total[3] += winners; total[4] = Math.Max(total[4], rally); total[5] = Math.Max(total[5], kmh); if (cup) total[6]++;
        }
    }
}
