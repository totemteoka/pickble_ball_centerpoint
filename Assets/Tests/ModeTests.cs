using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Pickle.Tests
{
    /// Thử thách ngày, mùa giải, đội câu lạc bộ, trang trí, hai người chơi chung máy.
    public class ModeTests
    {
        [Test] public void OldSavesOpenInTheNewVersion()
        {
            var p = new Progress { coins = 321 }; p.Today(5); p.medal[3] = 1; p.total[1] = 9; p.stars[0] = 7; var f = p.Pack().Split('|'); Assert.AreEqual(26, f.Length);
            f[10] = string.Join(",", f[10].Split(',').Take(7)); f[11] = string.Join(",", f[11].Split(',').Take(12));
            foreach (int n in new[] { 12, 17, 21, 22, 23, 24, 25 }) { var q = Progress.Unpack(string.Join("|", f.Take(n))); Assert.AreEqual(321, q.coins); Assert.AreEqual(9, q.total[1]); Assert.AreEqual(1, q.medal[3]); Assert.AreEqual(Progress.Medals.Length, q.medal.Length); Assert.AreEqual(q.Pack(), Progress.Unpack(q.Pack()).Pack()); }
        }
        [Test] public void DailyChallengeChangesEveryDayAndPaysOnce()
        {
            Daily was = null; var seen = new HashSet<string>(); for (int d = 2550; d < 2700; d++) for (int you = 0; you < 8; you += 3)
            {
                var c = Daily.Get(d, you, (you + 1) % 8); Assert.AreEqual(4, c.cast.Distinct().Count()); Assert.Less(c.a, c.target); Assert.Less(c.b, c.target); if (you == 0) { if (was != null) Assert.AreNotEqual(was.name, c.name); was = c; seen.Add(c.name); }
                Assert.AreEqual(3, c.Judge(true, 0, 99, 99)); Assert.AreEqual(0, c.Judge(false, 7, 0, 0) & 1);
            }
            Assert.AreEqual(Daily.Kinds.Length, seen.Count); var p = new Progress(); p.Today(50); Assert.AreEqual(60, p.WinDaily(50)); Assert.AreEqual(0, p.WinDaily(50)); Assert.AreEqual(70, p.WinDaily(51)); Assert.AreEqual(60, p.WinDaily(60)); Assert.AreEqual(1, p.DailyStreak(61)); Assert.AreEqual(0, p.DailyStreak(62)); Assert.AreEqual(3, p.Value(Stat.Daily));
        }
        [Test] public void MatchCanStartInTheMiddle([Values(false, true)] bool solo)
        {
            foreach (var (a, b) in new[] { (7, 10), (3, 4), (9, 10), (2, 7) })
            {
                var m = new MatchSim(11, Level.Normal, false, a * 7 + b, null, false, solo); m.Begin(a, b, 0); Assert.AreEqual(0, m.Server.team); Assert.AreEqual(!solo || a % 2 == 0, m.rules.ServeFromRight); Assert.AreEqual(m.rules.ServeFromRight, m.Server.pos.x > 0); int faults = 0, n = 0; m.onEvent = e => { if (e.kind == EvKind.Fault && (e.fault == Fault.ServeOut || e.fault == Fault.ServeShort)) faults++; };
                while (m.phase != Phase.MatchOver && n++ < 120 * 60 * 30) m.Step(HumanInput.None); Assert.GreaterOrEqual(m.rules.Winner, 0); Assert.GreaterOrEqual(m.rules.score[0], a); Assert.GreaterOrEqual(m.rules.score[1], b); Assert.Less(faults, 8);
            }
        }
        [Test] public void SeasonRunsTenRoundsThenMovesDivisions()
        {
            int month = Season.Month(new DateTime(2027, 1, 5)); Assert.AreEqual(27, Season.DaysLeft(new DateTime(2027, 1, 5))); var ranks = new List<int>();
            for (int k = 0; k < 40; k++)
            {
                var p = new Progress(); var s = p.season; Assert.IsTrue(s.Sync(month + k)); Assert.IsFalse(s.Sync(month + k)); var foes = new List<int>(); int pay = 0;
                for (int r = 0; r < Season.Rounds; r++) { Assert.IsFalse(s.Over); foes.Add(s.Foe); var two = s.Faces(s.Foe, 3, 4); Assert.AreEqual(4, two.Concat(new[] { 3, 4 }).Distinct().Count()); pay += p.PlaySeason(k % 2 == 0 || r % 2 == 0, 3, out _); Assert.AreEqual((r + 1) * 3, s.won.Sum()); Assert.AreEqual(0, s.diff.Sum()); }
                Assert.IsTrue(s.Over); Assert.IsTrue(foes.GroupBy(x => x).All(g => g.Count() == 2)); Assert.Greater(pay, 0); Assert.AreEqual(p.Pack(), Progress.Unpack(p.Pack()).Pack());
                if (k % 2 == 0) { Assert.AreEqual(1, s.rank); Assert.IsTrue(p.owned.Contains(Progress.Prizes[s.Outfit].Key)); Assert.AreEqual(1, Progress.Unpack(p.Pack()).owned.Count); s.Sync(month + k + 1); Assert.AreEqual(1, s.div); } else ranks.Add(s.rank);
            }
            Assert.Greater(ranks.Distinct().Count(), 1); var low = new Progress(); low.season.Sync(month); low.season.div = 2; for (int r = 0; r < 4; r++) low.PlaySeason(false, 5, out _); low.season.Sync(month + 1); Assert.AreEqual(2, low.season.div, "bỏ dở thì không xuống hạng"); for (int r = 0; r < 10; r++) low.PlaySeason(false, 5, out _); Assert.AreEqual(6, low.season.rank); low.season.Sync(month + 2); Assert.AreEqual(1, low.season.div);
            Assert.AreEqual(new[] { 3, 3, 0, 0, 0, 1, 1, 1, 2, 2, 2, 3 }, Enumerable.Range(0, 12).Select(m => new Season { month = 2027 * 12 + m }.Outfit).ToArray());
        }
        [Test] public void CrewIsHiredTrainedAndPicked()
        {
            var p = new Progress { coins = 9999 }; var c = p.crew; Assert.IsFalse(c.Ready); Assert.IsFalse(c.Pay(2, p), "khách thứ ba phải phục vụ đủ người mới gặp"); Assert.IsTrue(c.Pay(0, p)); Assert.IsTrue(c.Pay(1, p)); Assert.IsTrue(c.Ready); p.total[(int)Stat.Served] = 9999;
            for (int i = 2; i < Crew.Size; i++) Assert.IsTrue(c.Pay(i, p)); Assert.IsTrue(c.Pick(5)); Assert.IsTrue(c.Starts(5) && c.Starts(1)); Assert.IsFalse(c.Pick(5));
            for (int i = 0; i < Crew.Size; i++) { int sum = 0; for (int l = 0; l <= Crew.Max; l++) { var g = Crew.At(i, l); int t = g.speed + g.power + g.control; Assert.Greater(t, sum); sum = t; Assert.LessOrEqual(Math.Max(g.speed, Math.Max(g.power, g.control)), 10); } }
            p.coins = 99999; int n = 0; while (c.Pay(5, p)) n++; Assert.AreEqual(Crew.Max, n); for (int w = 0; w < 40; w++) { c.wins = w; Assert.IsFalse(c.Foes.Any(c.Starts)); Assert.AreEqual(2, c.Foes.Distinct().Count()); } Assert.AreEqual(p.Pack(), Progress.Unpack(p.Pack()).Pack());
        }
        /// Xem đội mình đánh: tập nhiều phải thắng nhiều hơn, gặp đội ngang tầm thì không quá chênh.
        [Test] public void TrainedCrewWinsMore()
        {
            int Wins(int mine, int foe) { int w = 0; for (int s = 0; s < 40; s++) { var sk = new[] { Crew.At(4, mine), Crew.At(5, mine), Crew.At(6, foe), Crew.At(7, foe) }.Select(g => Skill.Of(g)).ToArray(); var m = new MatchSim(7, Level.Normal, false, 900 + s, sk); int n = 0; while (m.phase != Phase.MatchOver && n++ < 120 * 60 * 30) m.Step(HumanInput.None); if (m.rules.Winner == 0) w++; } return w; }
            int a = Wins(0, 0), b = Wins(5, 0), c = Wins(0, 5), d = Wins(5, 5); Debug.Log($"[STATS] đội CLB thắng /40: mới gặp mới {a}, tập đủ gặp mới {b}, mới gặp mạnh {c}, tập đủ gặp mạnh {d}"); Assert.Greater(b, a); Assert.Less(c, d); Assert.Greater(a, 12); Assert.Less(a, 34); Assert.Greater(d, 12);
        }
        [Test] public void DecorIsBoughtOnceAndSurvivesSaving()
        {
            var p = new Progress { coins = 300 }; Assert.IsFalse(p.Paint(0, 4)); Assert.IsTrue(p.Paint(0, 3)); Assert.AreEqual(80, p.coins); Assert.IsTrue(p.Paint(0, 0)); Assert.IsTrue(p.Paint(0, 3)); Assert.AreEqual(80, p.coins); Assert.IsTrue(p.Paint(3, 1)); Assert.AreEqual(0, p.coins); Assert.AreEqual(2, p.DecorSum); var q = Progress.Unpack(p.Pack()); Assert.AreEqual(p.Pack(), q.Pack()); Assert.AreEqual(3, q.decor[0]); Assert.AreEqual(Decor.Kinds, Decor.Paint.Length); Assert.IsTrue(Decor.Paint.All(x => x.Length == Decor.Styles));
        }
        /// Hai người thật đấu nhau: cả hai đều đánh được, không bên nào được máy chủ ưu ái.
        [Test] public void TwoPeopleShareOneScreen([Values(false, true)] bool together)
        {
            int left = 0, right = 0, longest = 0; var hits = new int[4]; for (int s = 0; s < 24; s++)
            {
                var m = new MatchSim(7, Level.Normal, true, 40 + s, null, false, !together) { onEvent = e => { if (e.kind == EvKind.Hit) hits[e.agent]++; } }; int two = together ? 1 : 2; m.AddSecond(two); var rng = new System.Random(s); float[] hold = new float[2]; var aim = new Vector2[2]; int n = 0;
                HumanInput Play(int k, int id)
                {
                    var i = HumanInput.None; bool want = m.phase == Phase.Rally && m.responder == id && m.rules.lastTeam != m.agents[id].team || m.phase == Phase.ServePrep && m.Server.id == id && m.phaseTime > 1.6f && m.phaseTime % 1f < 0.4f;
                    if (want) { if (hold[k] == 0) aim[k] = new Vector2((float)rng.NextDouble() * 2 - 1, 0); hold[k] += MatchSim.Dt; i.held = 0; i.power = Mathf.Clamp01(hold[k]); i.aim = aim[k]; } else if (hold[k] > 0) { i.released = 0; i.power = Mathf.Clamp01(hold[k]); i.aim = aim[k]; hold[k] = 0; } return i;
                }
                while (m.phase != Phase.MatchOver && n++ < 120 * 60 * 30) m.Step(Play(0, 0), Play(1, two)); Assert.GreaterOrEqual(m.rules.Winner, 0); if (m.rules.Winner == 0) left++; else right++; longest = Mathf.Max(longest, m.longestRally);
            }
            Debug.Log($"[STATS] hai người {(together ? "cùng đội" : "đấu nhau")}: {left}-{right}, số lần chạm {string.Join(",", hits)}, pha dài nhất {longest}"); Assert.Greater(hits[0], 50); Assert.Greater(hits[together ? 1 : 2], 50); Assert.Greater(longest, 6); if (!together) Assert.Less(longest, 90); if (!together) { Assert.Greater(left, 4); Assert.Greater(right, 4); }
        }
    }
}
