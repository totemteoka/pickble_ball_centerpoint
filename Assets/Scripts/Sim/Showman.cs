using System.Linq;
using UnityEngine;

namespace Pickle
{
    /// Tay máy diễn kỹ năng ở trang xem trước: tự giao bóng, đỡ bóng và bấm kỹ năng ngay khi đầy.
    public class Showman
    {
        float hold; int btn; readonly System.Random r; public Showman(int seed) { r = new System.Random(seed); }
        public HumanInput Play(MatchSim m, float dt)
        {
            if (m.phase == Phase.ServePrep && !m.primed && m.superFor <= 0) m.FastCharge();   // pha nào cũng có kỹ năng để xem
            if (m.SuperReady && (m.phase == Phase.Rally || m.HumanServing && m.phaseTime > 0.4f)) m.UseSuper();
            var i = HumanInput.None; bool want = m.phase == Phase.Rally && m.responder == 0 && m.rules.lastTeam == 1 || m.HumanServing && m.phaseTime > 1.1f && m.phaseTime % 1f < 0.5f;
            if (want) { if (hold == 0) btn = r.Next(10) < 7 ? 0 : 1; i.held = btn; hold += dt; i.power = Mathf.Clamp01(hold); }
            else if (hold > 0) { i.released = btn; i.power = Mathf.Clamp01(hold); hold = 0; }
            return i;
        }
    }

    public partial class Progress
    {
        /// Kỹ năng chưa có để gợi ý xem sau trận: ưu tiên cái đã hoặc sắp mở, mỗi trận đổi một cái; -1 là đã có đủ.
        public int Tempt(int n)
        {
            var o = Enumerable.Range(0, Supers.Count).Where(k => skill[k] == 0).OrderBy(Supers.LevelFor).ToList(); if (o.Count == 0) return -1;
            int near = Mathf.Max(1, o.Count(k => Supers.LevelFor(k) <= Level + 5)); return o[Mathf.Abs(n) % near];
        }
    }
}
