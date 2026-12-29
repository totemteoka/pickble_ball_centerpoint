using System.Linq;
using UnityEngine;

namespace Pickle
{
    /// Giải đấu ba vòng: bạn và đồng đội gặp lần lượt ba cặp còn lại. Lưu lại để chơi tiếp lần sau.
    public class Cup
    {
        public static readonly string[] Rounds = { "Quarter-final", "Semi-final", "Final" };
        public int[] who = new int[8];   // bạn, đồng đội, rồi ba cặp đối thủ
        public int round; public int[] won = new int[3], lost = new int[3];
        public int Now => Mathf.Min(round, 2);
        public int Target => Now == 2 ? 11 : 7;
        /// Chung kết khó hơn một bậc.
        public Level LevelFor(Level l) => Now == 2 ? (Level)Mathf.Min((int)l + 1, (int)Level.Pro) : l;
        public int[] Cast => new[] { who[0], who[1], who[2 + Now * 2], who[3 + Now * 2] };

        public static Cup New(int you, int mate, System.Random rng)
        {
            var o = Enumerable.Range(0, 8).Where(i => i != you && i != mate).OrderBy(_ => rng.Next()).ToList();
            int s = o.FindIndex(i => GameConfig.Roster[i].alt); if (s >= 0) { int x = o[s]; o.RemoveAt(s); o.Add(x); }
            while (o.Count > 6) o.RemoveAt(rng.Next(6)); var c = new Cup(); c.who[0] = you; c.who[1] = mate; for (int i = 0; i < 6; i++) c.who[2 + i] = o[i]; return c;
        }
        /// Trả về true nếu vừa vô địch.
        public bool Win(int a, int b) { won[Now] = a; lost[Now] = b; round++; return round >= 3; }
        public string Pack() => string.Join(",", who.Concat(new[] { round }).Concat(won).Concat(lost));
        public static Cup Unpack(string s)
        {
            var p = (s ?? "").Split(','); if (p.Length != 15) return null; var v = new int[15]; for (int i = 0; i < 15; i++) if (!int.TryParse(p[i], out v[i])) return null;
            var c = new Cup { who = v.Take(8).ToArray(), round = v[8], won = v.Skip(9).Take(3).ToArray(), lost = v.Skip(12).ToArray() };
            return c.who.Distinct().Count() == 8 && c.who[0] >= 0 && c.who[0] <= Persona.Id && c.who.Skip(1).All(i => i >= 0 && i < 8) && c.round >= 0 && c.round < 3 ? c : null;
        }
    }
}
