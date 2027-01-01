using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Pickle.Tests
{
    /// Kiểu đánh bằng một ngón, nút PLAY và menu mở dần.
    public class SwipeTests
    {
        [Test] public void EachSwipeIsTheShotItLooksLike()
        {
            Assert.AreEqual(0, Swipe.Read(new Vector2(0, 0.3f), false).btn); Assert.AreEqual(1, Swipe.Read(new Vector2(0, 0.1f), false).btn); Assert.AreEqual(2, Swipe.Read(new Vector2(0.05f, -0.3f), false).btn);
            Assert.AreEqual(1, Swipe.Read(Vector2.zero, false).btn); Assert.AreEqual(0, Swipe.Read(new Vector2(0, 0.1f), true).btn, "bóng bổng thì vuốt ngắn vẫn là đập");
            Assert.Less(Swipe.Read(new Vector2(-0.3f, 0.2f), false).Aim(0, false).x, -0.8f); Assert.Greater(Swipe.Read(new Vector2(0.3f, 0.2f), false).Aim(0, false).x, 0.8f); Assert.AreEqual(Vector2.zero, Swipe.Read(Vector2.zero, false).Aim(2, false));
            Assert.Greater(Swipe.Read(new Vector2(0, 0.45f), false).power, Swipe.Read(new Vector2(0, 0.2f), false).power);
        }
        /// Một người chỉ vuốt theo vòng bóng rơi vẫn giao được, trả được và chơi hết trận ở mức Dễ.
        [Test] public void OneFingerCanPlayAWholeMatch()
        {
            int mine = 0, points = 0, serves = 0, asked = 0; for (int seed = 1; seed <= 6; seed++)
            {
                var s = new MatchSim(7, Level.Easy, true, seed) { autoRun = true }; var rng = new System.Random(seed); float wait = 0; int last = -1;
                s.onEvent = e => { if (e.kind == EvKind.Hit && e.agent == 0) { mine++; if (e.shot == Shot.Serve) serves++; } };
                for (int t = 0; t < 60 * 60 * 20 && s.phase != Phase.MatchOver; t++)
                {
                    var i = HumanInput.None; wait -= MatchSim.Dt; bool go = s.HumanServing && s.phaseTime > 1.2f && wait <= 0 || s.phase == Phase.Rally && s.responder == 0 && s.rules.lastTeam == 1 && s.rules.hitCount != last && wait <= 0;
                    if (go) { if (s.phase == Phase.Rally) { asked++; last = s.rules.hitCount; } wait = 0.5f; var w = Swipe.Read(new Vector2((float)rng.NextDouble() * 0.3f - 0.15f, 0.28f), s.SmashChance); i.released = w.btn; i.power = w.power; i.aim = w.Aim(s.agents[0].pos.x, s.phase == Phase.ServePrep); i.keep = 1.25f; }
                    s.Step(i);
                }
                Assert.AreEqual(Phase.MatchOver, s.phase); points += s.rules.score[0];
            }
            Debug.Log($"#M vuốt: {mine} cú, {serves} giao, {points} điểm, {asked} lần bóng tới / 6 trận"); Assert.Greater(serves, 6); Assert.Greater(mine - serves, asked * 0.8f, "vuốt một lần khi bóng tới là phải đánh được"); Assert.Greater(points, 12);
        }
        [Test] public void TheMenuOpensStepByStep()
        {
            var p = new Progress(); Assert.AreEqual(1, MenuPlan.Level(p)); p.total[0] = 1; Assert.AreEqual(2, MenuPlan.Level(p)); p.total[0] = 3; Assert.AreEqual(3, MenuPlan.Level(p)); p.total[0] = 50; Assert.AreEqual(MenuPlan.Top, MenuPlan.Level(p));
            var q = new Progress { exp = Growth.Total(3) }; Assert.AreEqual(3, MenuPlan.Level(q)); Assert.AreEqual(MenuPlan.Gated.Length, MenuPlan.Names.Length); foreach (var g in MenuPlan.Gated) Assert.That(MenuPlan.Opens(g), Is.InRange(2, MenuPlan.Top));
        }
        [Test] public void PlayAlwaysFindsAMatch()
        {
            var p = new Progress(); Assert.AreEqual(0, p.PlayNext(5)); p.stars[0] = 1; Assert.AreEqual(1, p.PlayNext(5)); for (int i = 0; i < Career.Count; i++) p.stars[i] = 1; Assert.AreEqual(0, p.PlayNext(5)); for (int i = 0; i < Career.Count; i++) p.stars[i] = 7; Assert.That(p.PlayNext(-77), Is.InRange(0, Career.Count - 1));
        }
    }
}
