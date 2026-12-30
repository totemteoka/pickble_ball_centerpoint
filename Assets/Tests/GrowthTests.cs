using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Pickle.Tests
{
    public class GrowthTests
    {
        [Test] public void LevelsRiseFastFirstThenSlowly()
        {
            Assert.AreEqual(1, Growth.LevelAt(0)); for (int l = 2; l <= Growth.Max; l++) { Assert.AreEqual(l, Growth.LevelAt(Growth.Total(l))); Assert.AreEqual(l - 1, Growth.LevelAt(Growth.Total(l) - 1)); }
            // chơi đều 5 trận một ngày, thắng một nửa
            var p = new Progress(); int d = 0; var at = new int[31]; for (; p.Level < Growth.Max && d < 200; d++) { for (int g = 0; g < 5; g++) p.AddExp(p.Earn(Growth.Match(g % 2 == 0, 3, 3, 10, Level.Normal), g % 2 == 0, 100 + d, out _)); p.AddExp(Growth.Task * 2); for (int l = 1; l <= p.Level; l++) if (at[l] == 0) at[l] = d + 1; }
            Debug.Log("[STATS] day of level 3/5/10/15/20/30: " + string.Join(" ", new[] { 3, 5, 10, 15, 20, 30 }.Select(l => at[l]))); Assert.LessOrEqual(at[3], 1); Assert.LessOrEqual(at[5], 2); Assert.That(at[30], Is.InRange(14, 40));
        }
        [Test] public void DailyBonusesPayOnce()
        {
            var p = new Progress(); Assert.AreEqual(200, p.Earn(100, true, 10, out bool f)); Assert.IsTrue(f); Assert.AreEqual(100, p.Earn(100, true, 10, out f)); Assert.IsFalse(f); Assert.AreEqual(110, p.Earn(100, false, 11, out f)); Assert.IsFalse(f); Assert.AreEqual(220, p.Earn(100, true, 11, out f));
            for (int d = 12; d < 30; d++) p.Earn(1, false, d, out _); Assert.AreEqual(150, p.Earn(100, false, 30, out _)); Assert.AreEqual(100, p.Earn(100, false, 40, out _)); p.wear[(int)Wear.Shoes] = 7; Assert.AreEqual(110, p.Earn(100, false, 40, out _));
        }
        [Test] public void PointsComeFromLevelsAndHaveACap()
        {
            var p = new Progress(); Assert.IsFalse(p.Raise(0)); Assert.AreEqual(4, p.AddExp(Growth.Total(5))); Assert.AreEqual(4, p.Points); Assert.AreEqual(Enumerable.Range(2, 4).Sum(Growth.Gift), p.coins); Assert.IsTrue(p.Raise(2)); p.AddExp(999999); Assert.AreEqual(30, p.Level); while (p.Raise(2)) { } Assert.AreEqual(Growth.StatMax, p.up[2]); Assert.AreEqual(19, p.Points); Assert.IsTrue(p.Raise(1));
            var q = Progress.Unpack(p.Pack()); Assert.AreEqual(p.Pack(), q.Pack()); Assert.AreEqual(p.Points, q.Points); q = Progress.Unpack(string.Join("|", p.Pack().Split('|').Take(23))); Assert.AreEqual(1, q.Level); Assert.AreEqual(p.coins, q.coins);
        }
        [Test] public void SkillsNeedLevelAndTheRightGear()
        {
            for (int k = 0; k < Supers.Count; k++) { var g = Supers.GearFor(k); Assert.AreEqual(Supers.Combo(k) ? 2 : 0, g.Length); foreach (var i in g) { Assert.LessOrEqual(Growth.Open(i), Supers.LevelFor(k)); Assert.AreEqual(k, Supers.UsedBy(i)); } Assert.IsNotEmpty(Supers.Info[k].icon); }
            var p = new Progress { coins = 9999 }; int honey = (int)Super.Honey; Assert.IsTrue(p.Locked(honey)); Assert.IsFalse(p.Learn(honey)); p.exp = Growth.Total(6); Assert.IsFalse(p.Locked(honey)); Assert.IsTrue(p.Learn(honey)); Assert.IsTrue(p.Off(honey)); Assert.IsFalse(p.Off(0));
            foreach (var i in Supers.GearFor(honey)) { Assert.IsTrue(p.Buy(i)); Assert.IsTrue(p.Use(i)); } Assert.IsFalse(p.Off(honey)); p = Progress.Unpack(p.Pack()); Assert.AreEqual(honey, p.using_); Assert.AreEqual(1, p.skill[honey]); Assert.IsFalse(p.Off(honey));
            p = new Progress(); p.skill[7] = 2; Assert.IsFalse(p.Locked(7), "kỹ năng đã mua trước đây vẫn dùng được");
        }
        [Test] public void RareGearNeedsALevel() { var it = Progress.Shop.First(i => i.price == 600); var p = new Progress { coins = 9999 }; Assert.IsFalse(p.Buy(it)); p.exp = Growth.Total(12); Assert.IsTrue(p.Buy(it)); }
        [Test] public void TheClubOpensAtItsLevel()
        {
            var p = new Progress(); Assert.IsFalse(p.ClubOpen); for (int d = 1; d < 400; d++) { p.Today(d); for (int i = 0; i < 3; i++) { var k = p.TaskAt(i).kind; Assert.IsTrue(k != Task.Serve && k != Task.Team, "chưa có sân thì không giao việc ở sân"); } }
            p.exp = Growth.Total(Growth.Club) - 1; Assert.IsFalse(p.ClubOpen); p.exp++; Assert.IsTrue(p.ClubOpen); Assert.IsTrue(p.ClubNew); bool serve = false; for (int d = 400; d < 500; d++) { p.Today(d); for (int i = 0; i < 3; i++) serve |= p.TaskAt(i).kind == Task.Serve; } Assert.IsTrue(serve);
            var old = new Progress(); old.club.Away(3000000, old); old = Progress.Unpack(old.Pack()); Assert.AreEqual(1, old.Level); Assert.IsTrue(old.ClubOpen, "ai đã có sân thì giữ nguyên"); Assert.IsFalse(old.ClubNew);
        }
        [Test] public void EveryItemHasFairNumbers() { foreach (var i in Progress.Shop.Concat(Progress.Prizes)) { if (Kit.StatName(i.kind) != null) Assert.That(Kit.Pips(i.kind, i.id), Is.InRange(1, Kit.Max), i.name); } var k = new Kit(new[] { -1, -1, -1, -1, -1, -1 }); Assert.AreEqual(0, k.energy + k.focus + k.speed + k.reach); }

        [Test] public void GrowingHelpsButYouCanStillLose()
        {
            const int N = 320; var win = new int[3]; var gate = new object();
            System.Threading.Tasks.Parallel.For(0, 3 * N, j =>
            {
                int k = j / N, seed = j % N + 300; var c = new Character("", 6, 6, 6); var sk = Enumerable.Range(0, 4).Select(_ => Skill.Of(c)).ToArray(); var p = new Progress(); int lv = k == 0 ? 1 : k == 1 ? 10 : 30; p.exp = Growth.Total(lv); for (int i = 0; p.Points > 0 && i < 99; i++) p.Raise(i % 4); if (k == 2) { p.wear = new[] { 7, 7, 15, 7, 7, -1 }; p.self = new[] { 5, 5, 5, 5 }; }
                Training.Apply(p, sk[0]); Growth.Apply(p, sk[0]); new Kit(p.wear).Apply(sk[0]); Paddles.Apply(p.wear[1], sk[0]); var m = new MatchSim(7, Level.Normal, true, seed, sk); m.agents[0].skill.sloppy *= 2.2f; m.agents[0].maxSpeed *= 0.9f; var b = new SuperTests.Bot(seed); var lazy = new System.Random(seed); int rally = -1; bool skip = false;
                for (int i = 0; i < 120 * 60 * 25 && m.phase != Phase.MatchOver; i++) { if (m.rules.hitCount != rally) { rally = m.rules.hitCount; skip = lazy.NextDouble() < 0.24; } var inp = b.Play(m); m.Step(skip && m.phase == Phase.Rally ? HumanInput.None : inp); } if (m.rules.Winner == 0) lock (gate) win[k]++;
            });
            Debug.Log($"[STATS] growth: level 1 {win[0] * 100 / N}%, level 10 {win[1] * 100 / N}%, everything maxed {win[2] * 100 / N}%"); Assert.GreaterOrEqual(win[1], win[0] - N / 20); Assert.Greater(win[2], win[0]); Assert.Less(win[2], N * 0.95f);
        }
    }
}
