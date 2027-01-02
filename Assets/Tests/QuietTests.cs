using NUnit.Framework;
using UnityEngine;

namespace Pickle.Tests
{
    public class QuietTests
    {
        [TearDown] public void Back() => Court.padel = false;
        /// Điểm đã ngã ngũ thì bóng lăn tiếp không được kêu dồn dập nữa.
        [Test] public void DeadBallMakesNoSound([Values(false, true)] bool padel)
        {
            int late = 0, points = 0, live = 0; MatchSim sim = null;
            sim = new MatchSim(padel ? 2 : 7, Level.Normal, false, 3, padel: padel) { onEvent = e => { if (e.kind == EvKind.Result) points++; if (e.kind == EvKind.Bounce || e.kind == EvKind.Net || e.kind == EvKind.Wall) { if (sim.phase == Phase.PointOver || sim.phase == Phase.MatchOver) late++; else live++; } } };
            for (int i = 0; i < 120 * 120; i++) sim.Step(HumanInput.None); Assert.Greater(points, 3); Assert.Greater(live, points); Assert.AreEqual(0, late);
        }
    }
}
