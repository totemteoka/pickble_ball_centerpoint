using System.Linq;

namespace Pickle
{
    public enum Goal { Win, Margin, HoldTo, Smashes, Winners, Rally }

    /// Hành trình: 20 chặng qua bốn sân, chặng cuối mỗi sân là trận lớn. Mỗi chặng ba sao theo ba mục tiêu.
    public class Career
    {
        public const int Chapters = 4, Per = 5, Count = Chapters * Per;
        public static readonly int[] Venues = { 3, 0, 1, 2 };
        public int index, venue, time, target; public Level level; public int[] cast; public Goal[] goals = new Goal[3]; public int[] need = new int[3];
        public bool Big => index % Per == Per - 1;

        public static Career Get(int i, int you, int mate)
        {
            int ch = i / Per, k = i % Per; bool big = k == Per - 1; var c = new Career { index = i, venue = Venues[ch], time = k < 2 ? 0 : k < 4 ? 1 : 2, target = k < 2 ? 5 : k < 4 ? 7 : 11 };
            int lv = ch == 0 ? 0 : ch < 3 ? 1 : 2; if (big && ch != 1) lv++; c.level = (Level)System.Math.Min(lv, 2);
            var rng = new System.Random(i * 7 + 3); var o = Enumerable.Range(0, GameConfig.Roster.Length).Where(x => x != you && x != mate).OrderBy(_ => rng.Next()).ToList();
            if (big) o = o.OrderBy(x => GameConfig.Roster[x].alt ? 0 : 1).ToList();
            c.cast = new[] { you, mate, o[0], o[1] };
            var pairs = new[] { (Goal.HoldTo, Goal.Rally), (Goal.Smashes, Goal.Margin), (Goal.Winners, Goal.HoldTo), (Goal.Rally, Goal.Smashes), (Goal.Winners, Goal.Smashes) };
            c.goals[0] = Goal.Win; (c.goals[1], c.goals[2]) = pairs[(k + ch) % 5];
            for (int g = 1; g < 3; g++) c.need[g] = c.goals[g] == Goal.HoldTo ? c.target - 3 : c.goals[g] == Goal.Margin ? 3 : c.goals[g] == Goal.Rally ? 8 + ch * 2 : c.goals[g] == Goal.Smashes ? (big ? 3 : 2) + ch / 2 : (big ? 4 : 2) + ch / 2;
            return c;
        }

        /// Ba bit: mục tiêu nào đạt. Thua thì không được sao nào.
        public int Judge(bool win, int mine, int theirs, int smashes, int winners, int rally)
        {
            if (!win) return 0; int m = 0;
            for (int g = 0; g < 3; g++)
            {
                bool ok = goals[g] == Goal.Win || goals[g] == Goal.Margin && mine - theirs >= need[g] || goals[g] == Goal.HoldTo && theirs <= need[g] || goals[g] == Goal.Smashes && smashes >= need[g] || goals[g] == Goal.Winners && winners >= need[g] || goals[g] == Goal.Rally && rally >= need[g];
                if (ok) m |= 1 << g;
            }
            return m;
        }
        public static int Stars(int mask) => (mask & 1) + (mask >> 1 & 1) + (mask >> 2 & 1);
    }
}
