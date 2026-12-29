using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Pickle.Tests
{
    /// Thời tiết, sự kiện theo lịch, chỉ số vợt và mã sao lưu.
    public class WeatherTests
    {
        static (int wins, float rally, int faults, int points) Play(Weather w, int games, Action<Skill[]> tune = null, int seed = 0)
        {
            int wins = 0, faults = 0, rallies = 0, hits = 0; for (int g = 0; g < games; g++)
            {
                var sk = Enumerable.Range(0, 4).Select(_ => new Skill()).ToArray(); tune?.Invoke(sk); var m = new MatchSim(11, Level.Pro, false, seed + g * 7 + 1, sk, true) { air = w }; int n = 0;
                m.onEvent = e => { if (e.kind == EvKind.Hit) hits++; if (e.kind == EvKind.Fault) { rallies++; if (e.fault == Fault.ServeOut || e.fault == Fault.ServeShort) faults++; } }; while (m.phase != Phase.MatchOver && n++ < 120 * 60 * 40) m.Step(HumanInput.None); Assert.GreaterOrEqual(m.rules.Winner, 0); if (m.rules.Winner == 0) wins++;
            }
            return (wins, hits / (float)rallies, faults, rallies);
        }
        [Test] public void WindBendsTheBallAndWetCourtsBounceLower()
        {
            var from = new Vector3(0, 1, -6); var v = BallPath.SolveOverNet(from, new Vector3(0, Court.BallR, 5), 13, 0.3f); BallSample[] Go(Weather w) { var p = new List<BallSample>(); BallPath.Compute(from, v, p, 3, w.Push, w.Bounce); return p.ToArray(); }
            Vector3 Land(BallSample[] p) => p.First(x => x.mark == BallMark.Bounce).pos; float Top(BallSample[] p) => p.Where(x => x.bounces == 1).Max(x => x.pos.y);
            var calm = Go(default); Assert.AreEqual(0, Land(calm).x, 0.02f); Assert.Greater(Land(Go(new Weather { sky = Sky.Wind, wind = 1.5f })).x, 0.3f); Assert.Less(Land(Go(new Weather { sky = Sky.Wind, wind = -1.5f })).x, -0.3f); Assert.Less(Top(Go(new Weather { sky = Sky.Rain })), Top(calm)); Assert.Less(Top(Go(new Weather { sky = Sky.Snow })), Top(calm));
        }
        [Test] public void MatchesStayPlayableInEveryWeather()
        {
            var calm = Play(default, 24); foreach (var s in new[] { Sky.Wind, Sky.Rain, Sky.Snow })
            {
                var r = Play(Weather.Make(s, 5), 24); Debug.Log($"[STATS] {s} rally {r.rally:0.0} (đẹp trời {calm.rally:0.0}) hỏng giao {r.faults}/{r.points} (đẹp trời {calm.faults}/{calm.points}) thắng {r.wins}/24");
                Assert.Greater(r.rally, calm.rally * 0.6f); Assert.Less(r.faults / (float)r.points, 0.08f);
            }
        }
        [Test] public void WeatherFollowsTheSeason()
        {
            for (int s = 0; s < 300; s++) { Assert.AreEqual(Sky.Clear, Weather.Pick(1, s, 1).sky); Assert.AreNotEqual(Sky.Snow, Weather.Pick(7, s, 0).sky); }
            var jan = Enumerable.Range(0, 400).Select(s => Weather.Pick(1, s, 2).sky).ToList(); foreach (Sky k in Enum.GetValues(typeof(Sky))) Assert.Greater(jan.Count(x => x == k), 0, k.ToString()); Assert.Greater(jan.Count(x => x == Sky.Snow), 120);
            var w = Enumerable.Range(0, 60).Select(s => Weather.Make(Sky.Wind, s).wind).ToList(); Assert.IsTrue(w.Any(x => x > 0) && w.Any(x => x < 0)); Assert.IsTrue(w.All(x => Mathf.Abs(x) >= 1 && Mathf.Abs(x) <= 1.7f));
        }
        [Test] public void FestivalsFollowTheCalendar()
        {
            Fest K(int y, int m, int d) => Festival.At(new DateTime(y, m, d)).kind;
            Assert.AreEqual(Fest.NewYear, K(2026, 12, 29)); Assert.AreEqual(Fest.NewYear, K(2027, 1, 14)); Assert.AreEqual(Fest.None, K(2027, 1, 20)); Assert.AreEqual(Fest.Tet, K(2027, 1, 23)); Assert.AreEqual(Fest.Tet, K(2027, 2, 16)); Assert.AreEqual(Fest.None, K(2027, 2, 17)); Assert.AreEqual(Fest.Summer, K(2027, 7, 1)); Assert.AreEqual(Fest.Christmas, K(2027, 12, 1)); Assert.AreEqual(Fest.Christmas, K(2027, 12, 26));
            Assert.AreEqual(Festival.At(new DateTime(2026, 12, 29)).id, Festival.At(new DateTime(2027, 1, 5)).id, "qua giao thừa vẫn là một dịp"); Assert.AreEqual(17, Festival.At(new DateTime(2026, 12, 29)).left); Assert.AreEqual(1, Festival.At(new DateTime(2027, 1, 14)).left);
            for (var t = new DateTime(2026, 12, 1); t.Year < 2037; t = t.AddDays(1)) { var f = Festival.At(t); if (f.kind != Fest.None) { Assert.Greater(f.left, 0); Assert.AreEqual(Wear.Outfit, f.Prize.kind); } }
        }
        [Test] public void FestivalGiftsArePaidOnce()
        {
            var f = Festival.At(new DateTime(2027, 2, 1)); var p = new Progress(); for (int i = 0; i < 20; i++) p.Celebrate(f, i % 2 == 0); Assert.AreEqual(Festival.Need[2], p.festPts); Assert.AreEqual(60, p.TakeFest(f, 0, out _)); Assert.AreEqual(0, p.TakeFest(f, 0, out _));
            Assert.AreEqual(0, p.TakeFest(f, 2, out bool fresh)); Assert.IsTrue(fresh); Assert.IsTrue(p.owned.Contains(f.Prize.Key)); var q = Progress.Unpack(p.Pack()); Assert.AreEqual(p.Pack(), q.Pack()); Assert.IsTrue(q.FestReady(1)); Assert.IsFalse(q.FestReady(2));
            var next = Festival.At(new DateTime(2028, 1, 20)); q.Join(next); Assert.AreEqual(0, q.festPts); q.Celebrate(next, true); Assert.AreEqual(2, q.festPts); for (int i = 0; i < 9; i++) q.Celebrate(next, true); int c = q.coins; Assert.AreEqual(250, q.TakeFest(next, 2, out fresh)); Assert.IsFalse(fresh); Assert.AreEqual(c + 250, q.coins); Assert.AreEqual(0, q.TakeFest(f, 1, out _), "quà của dịp cũ");
        }
        [Test] public void BetterPaddlesHelpButOnlyALittle()
        {
            var a = Play(default, 160, sk => { Paddles.Apply(7, sk[0]); }, 900); Debug.Log($"[STATS] vợt Gold thắng {a.wins}/160"); Assert.Greater(a.wins, 72); Assert.Less(a.wins, 116); Assert.AreEqual(new[] { 0, 0, 0 }, Paddles.Of(-1)); for (int i = 0; i < 8; i++) Assert.IsTrue(Paddles.Of(i).All(x => x >= 0 && x <= Paddles.Max) && Paddles.Of(i).Sum() > 0);
        }
        [Test] public void BackupCodeSurvivesCopyingAndRejectsDamage()
        {
            var p = new Progress { coins = 777 }; string body = p.Pack() + "\nxin chào", code = Backup.Write(body); Assert.AreEqual(body, Backup.Read(code)); Assert.AreEqual(body, Backup.Read("Mã của tôi: " + code.Insert(40, "\r\n ") + "  "));
            Assert.IsNull(Backup.Read(null)); Assert.IsNull(Backup.Read("")); Assert.IsNull(Backup.Read(code.Substring(0, code.Length - 3))); Assert.IsNull(Backup.Read(code.Remove(20, 4))); var bad = code.ToCharArray(); bad[30] = bad[30] == 'A' ? 'B' : 'A'; Assert.IsNull(Backup.Read(new string(bad)));
        }
    }
}
