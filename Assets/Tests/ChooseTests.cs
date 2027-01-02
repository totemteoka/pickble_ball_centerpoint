using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Pickle.Tests
{
    public class ChooseTests
    {
        /// Từng cách xử lý của từng tình huống: kết cục trên sân phải đúng như lời thầy nói, lật gương hay không cũng vậy.
        [Test] public void EveryWayEndsTheWayTheCoachSays([Values(0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11)] int k)
        {
            var bad = new List<string>(); var p = Pick.All[k]; Assert.AreEqual(1, p.ways.Count(w => w.worth == 2)); Assert.AreEqual(3, p.ways.Length);
            for (int seed = 1; seed <= 4; seed++) for (int w = 0; w < 3; w++) for (int again = 0; again < 2; again++)
            {
                MatchSim m = null; int nets = 0; Vector3 first = default; bool got = false; m = new MatchSim(11, Level.Normal, true, seed) { onEvent = e => { if (!m.struck) return; if (e.kind == EvKind.Net) nets++; if (e.kind == EvKind.Bounce && !got) { got = true; first = e.pos; } } }; m.BeginCoach(Lesson.Count + 1, k);
                int t = 0; while (m.pickAt != PickAt.Ask && t++ < 120 * 8) m.Step(HumanInput.None); Assert.AreEqual(PickAt.Ask, m.pickAt, "bóng phải dừng lại để hỏi"); var held = m.ballPos; for (int i = 0; i < 60; i++) m.Step(HumanInput.None); Assert.AreEqual(held, m.ballPos); Assert.Greater(held.y, 0.1f);
                m.Choose(again == 0 ? w : (w + 1) % 3); void End() { t = 0; while (m.pickAt != PickAt.Told && t++ < 120 * 12) m.Step(HumanInput.None); Assert.AreEqual(PickAt.Told, m.pickAt); } End(); if (again == 1) { int good = m.coachGood; nets = 0; got = false; m.Choose(w); End(); Assert.AreEqual(good, m.coachGood); Assert.AreEqual(1, m.coachTries); } else Assert.AreEqual(p.ways[w].worth == 2 ? 1 : 0, m.coachGood);
                var y = p.ways[w]; string s = $"{k}.{w} {p.at.name}/{y.say} lần {again} hạt {seed}: odd={m.pickOdd} struck={m.struck} replied={m.replied} nets={nets} rơi={first} ";
                bool ok = !m.pickOdd && (y.fate == Fate.Leave ? !m.struck && m.leftOut == (y.worth == 2) : m.struck && (y.fate == Fate.Net ? nets > 0 && !m.replied && first.z < 0.2f : y.fate == Fate.Win ? nets == 0 && !m.replied && got && Court.InBounds(first) && first.z > 0 : nets == 0 && m.replied));
                if (ok && y.fate == Fate.Win) { ok = m.WinReach > 0.01f; s += " đối thủ còn thiếu " + m.WinReach; }
                if (!ok) bad.Add(s);
            }
            foreach (var b in bad) Debug.Log("#P " + b); Assert.IsEmpty(bad);
        }
        [Test] public void AChoiceRoundScoresAndSaves()
        {
            int over = 0; var m = new MatchSim(11, Level.Normal, true, 9) { onEvent = e => { if (e.kind == EvKind.MatchOver) over++; } }; m.BeginCoach(Lesson.Count + 1); var seen = new HashSet<Pick>();
            for (int i = 0; i < 120 * 120 && m.phase != Phase.MatchOver; i++) { m.Step(HumanInput.None); if (m.pickAt == PickAt.Ask) { seen.Add(m.pick); m.Choose(System.Array.FindIndex(m.pick.ways, w => w.worth == (seen.Count == 1 ? 0 : 2))); } else if (m.pickAt == PickAt.Told) m.PickOn(); }
            Assert.AreEqual(1, over); Assert.AreEqual(Pick.Round, seen.Count); Assert.AreEqual(5, m.coachGood); Assert.AreEqual(2, Pick.Stars(5)); Assert.AreEqual(3, Pick.Stars(6)); Assert.AreEqual(0, Pick.Stars(3));
            var p = new Progress(); p.Learned(Lesson.Count + 1, 3); Assert.AreEqual(3, Progress.Unpack(p.Pack()).lesson[Lesson.Count + 1]); var f = p.Pack().Split('|'); f[12] = string.Join(",", f[12].Split(',').Take(Lesson.Count + 1)); Assert.AreEqual(0, Progress.Unpack(string.Join("|", f)).lesson[Lesson.Count + 1]);
        }
        /// Font trong game chỉ chứa chữ đã nạp: thêm câu mới mà quên chạy tools/add_letters.py thì chữ biến mất.
        [Test] public void FontsHoldEveryLetterOfEveryLanguage([Values("PickleCond", "PickleWide")] string name)
        {
            var f = Resources.Load<Font>("Fonts/" + name); Assert.AreEqual(UnityEngine.TextCore.LowLevel.FontEngineError.Success, UnityEngine.TextCore.LowLevel.FontEngine.LoadFontFace(f, 32)); var lost = new HashSet<char>();
            foreach (var l in Resources.LoadAll<TextAsset>("Lang")) foreach (char c in l.text) if (c > 32 && !UnityEngine.TextCore.LowLevel.FontEngine.TryGetGlyphIndex(c, out _)) lost.Add(c); Assert.IsEmpty(lost, string.Concat(lost));
        }
        /// Đứng im không vung vợt: mỗi điểm mất vì mình lỡ bóng đều được ghi là vung muộn.
        [Test] public void StandingStillIsReviewedAsLate()
        {
            int late = 0, lost = 0; MatchSim m = null; m = new MatchSim(11, Level.Normal, true, 3, null, false, true) { autoRun = true, onEvent = e => { if (e.kind != EvKind.Result || e.team == 0) return; lost++; if (m.look?.slip == Slip.Late) late++; } };
            for (int i = 0; i < 120 * 300 && lost < 6; i++) { var inp = HumanInput.None; if (m.phase == Phase.ServePrep && m.Server.id == 0) { inp.power = 0.5f; if (i % 60 < 40) inp.held = 0; else inp.released = 0; } m.Step(inp); }
            Assert.AreEqual(6, lost); Assert.GreaterOrEqual(late, 5);
        }
        /// Chơi thật nhiều trận: lỗi chỉ được ghi khi bạn là người để mất điểm, đủ loại, và đường gợi ý luôn qua lưới vào sân.
        [Test] public void ReviewsPointAtRealMistakes()
        {
            var count = new Dictionary<Slip, int>(); int lost = 0, found = 0; var line = new List<Vector3>();
            for (int seed = 0; seed < 14; seed++) foreach (bool solo in new[] { false, true })
            {
                MatchSim m = null; int held = 0; var rng = new System.Random(seed); m = new MatchSim(11, seed % 2 == 0 ? Level.Normal : Level.Pro, true, seed, null, false, solo) { autoRun = true, onEvent = e => { if (e.kind != EvKind.Result) return; if (e.team == 0) { Assert.IsNull(m.look); return; } lost++; if (m.look == null) return; found++; var k = m.look; count[k.slip] = count.TryGetValue(k.slip, out int c) ? c + 1 : 1; if (k.line) { MatchSim.BetterLine(k, line); Assert.Greater(line.Count, 4); Assert.Less(k.from.z, 0.2f); Assert.Greater(line[line.Count - 1].z, 0.2f, k.slip + " " + k.use + " từ " + k.from); } Assert.IsNotEmpty(k.What); Assert.IsNotEmpty(k.How); } };
                int btn = 0; float aim = 0, lazy = 0; bool was = false; for (int i = 0; i < 120 * 400 && m.phase != Phase.MatchOver; i++)
                {
                    bool mine = m.phase == Phase.ServePrep && m.Server.id == 0 || m.phase == Phase.Rally && m.rules.lastTeam == 1; if (mine && !was) { btn = rng.Next(5) % 3; aim = (float)rng.NextDouble() * 2 - 1; lazy = (float)rng.NextDouble(); held = 0; } was = mine; var inp = HumanInput.None;
                    if (mine && lazy > 0.12f) { if (++held < 30) { inp.held = btn; inp.power = lazy; inp.aim = new Vector2(aim, 0); } else if (held == 30) { inp.released = btn; inp.power = lazy; inp.aim = new Vector2(aim, 0); inp.keep = 2; } } m.Step(inp);
                }
            }
            Debug.Log($"#P xem lại: mất {lost} điểm, ghi {found}: " + string.Join(", ", count.OrderByDescending(x => x.Value).Select(x => x.Key + " " + x.Value))); Assert.Greater(count.Count, 6); Assert.Greater(found, lost / 5);
        }
    }
}
