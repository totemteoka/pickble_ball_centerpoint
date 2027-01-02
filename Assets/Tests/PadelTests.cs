using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Pickle.Tests
{
    public class PadelTests
    {
        [TearDown] public void Back() => Court.padel = false;

        [Test] public void GlassSendsTheBallBackIntoTheCourt()
        {
            Court.padel = true; var p = new List<BallSample>(); BallPath.Compute(new Vector3(0, 1, -7), BallPath.Solve(new Vector3(0, 1, -7), new Vector3(1, Court.BallR, 7.5f), 1.1f), p);
            int first = p.FindIndex(s => s.walls > 0); Assert.Greater(first, 0); Assert.AreEqual(1, p[first].bounces, "nảy xuống sân trước rồi mới tới kính"); Assert.IsFalse(p[first].fence); Assert.Less(p[first + 5].vel.z, 0);
            foreach (var s in p) Assert.IsFalse(Padel.Outside(s.pos));
        }
        [Test] public void HighSmashCanLeaveTheCourt()
        {
            Court.padel = true; var p = new List<BallSample>(); BallPath.Compute(new Vector3(0, 1, 9), new Vector3(0, 14, 2.5f), p); Assert.IsTrue(Padel.Outside(p[p.Count - 1].pos)); Assert.AreEqual(0, p[p.Count - 1].walls);
        }
        [Test] public void PointsGamesAndServesFollowPadel()
        {
            var r = new Rules(2, 0, false, true); Assert.IsTrue(r.ServeFromRight); Assert.AreEqual(RallyResult.Point, r.EndRally(0)); Assert.IsFalse(r.ServeFromRight); r.EndRally(1); r.EndRally(0); r.EndRally(1); r.EndRally(0); r.EndRally(1); Assert.IsTrue(r.Golden);
            r.onServe = true; Assert.AreEqual(RallyResult.Again, r.EndRally(1)); Assert.IsTrue(r.Golden, "giao hỏng quả đầu chưa mất điểm"); r.onServe = true; Assert.AreEqual(RallyResult.Game, r.EndRally(1)); Assert.AreEqual(1, r.score[1]); Assert.AreEqual(1, r.servingTeam); Assert.AreEqual(-1, r.Winner);
            for (int i = 0; i < 4; i++) r.EndRally(1); Assert.AreEqual(1, r.Winner); Assert.AreEqual(0, r.servingTeam); Assert.AreEqual(1, r.server, "người kia trong đội tới lượt giao");
        }
        [Test] public void WallsBeforeTheBounceLoseThePoint()
        {
            Court.padel = true; var r = new Rules(2, 0, false, true); r.BeginRally(); r.OnHit(0, false); Assert.AreEqual(-1, r.OnBounce(new Vector3(-2, 0, 5), out _)); Assert.AreEqual(-1, r.OnWall(new Vector3(-5, 1, 7), false, out _)); Assert.AreEqual(0, r.OnWall(new Vector3(-5, 1, 5), true, out var f)); Assert.AreEqual(Fault.ServeOut, f);
            Assert.AreEqual(Fault.None, r.OnHit(1, true)); Assert.AreEqual(1, r.OnWall(new Vector3(0, 1, -10), false, out f)); Assert.AreEqual(Fault.Out, f);
        }

        /// Trận máy đấu máy phải giống padel thật: pha bóng đủ dài, hay bật kính, ít giao hỏng, và trận nào cũng kết thúc.
        [Test] public void MatchesPlayLikePadel([Values(Level.Easy, Level.Normal, Level.Pro)] Level level)
        {
            const int N = 8; int points = 0, hits = 0, glass = 0, again = 0, won = 0, smash = 0, lob = 0; float time = 0; var why = new Dictionary<Fault, int>();
            for (int seed = 1; seed <= N; seed++)
            {
                MatchSim sim = null; sim = new MatchSim(Padel.Games, level, true, seed, padel: true) { onEvent = e => { if (e.kind == EvKind.Hit) { hits++; if (e.shot == Shot.Smash) smash++; if (e.shot == Shot.Lob) lob++; } if (e.kind == EvKind.Wall && sim.phase == Phase.Rally) glass++; if (e.kind == EvKind.Result) { if (e.result == RallyResult.Again) again++; else { points++; why[e.fault] = why.TryGetValue(e.fault, out int n) ? n + 1 : 1; } } } };
                int i = 0; float t = 0; for (; i < 120 * 60 * 20 && sim.phase != Phase.MatchOver; i++)
                {
                    var inp = HumanInput.None; inp.power = 0.6f; if (sim.phase == Phase.Rally && sim.responder == 0) inp.held = i / 97 % 3 == 2 ? 2 : 0; else if (sim.HumanServing && sim.phaseTime > 1.4f) { if (sim.phaseTime % 1 < 0.6f) inp.held = 0; else inp.released = 0; }
                    sim.Step(inp); t += MatchSim.Dt; foreach (var a in sim.agents) Assert.IsTrue(Mathf.Abs(a.pos.x) < 5 && Mathf.Abs(a.pos.y) < 10, "người đi xuyên kính");
                }
                Assert.AreEqual(Phase.MatchOver, sim.phase); time += t; if (sim.rules.Winner == 0) won++;
            }
            var s = $"[PADEL] {level}: điểm {points}, cú/điểm {hits / (float)points:0.0}, chạm tường/điểm {glass / (float)points:0.00}, giao lại {again}, đập {smash}, lốp {lob}, thắng {won}/{N}, {time / N / 60:0.0} phút/trận"; foreach (var k in why) s += $", {k.Key} {k.Value}"; Debug.Log(s);
            Assert.Greater(hits / (float)points, 4f); Assert.Less(hits / (float)points, 22f); Assert.Greater(glass / (float)points, 0.5f); Assert.Less(again, points * 0.3f);
        }
    }
}
