using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Pickle.Tests
{
    public class SuperTests
    {
        /// Gói kỹ năng: nhận đủ kỹ năng và đồ, dùng được ngay dù chưa đủ cấp, nhận lại lần hai không mất gì, lưu lại được.
        [Test] public void PacksGiveSkillsAndTheirGear([Values(0, 1, 2)] int k)
        {
            var p = new Progress(); int coins = p.coins; Assert.IsFalse(p.HasPack(k)); Assert.IsFalse(p.PartOfPack(k)); p.GivePack(k); Assert.IsTrue(p.HasPack(k)); Assert.AreEqual(coins, p.coins);
            foreach (var x in Packs.All[k].skills) { int s = (int)x; Assert.IsTrue(Supers.Combo(s)); Assert.IsFalse(p.Locked(s)); Assert.IsTrue(p.Equip(s)); foreach (var g in Supers.GearFor(s)) if (!p.Wearing(g)) Assert.IsTrue(p.Use(g)); Assert.IsFalse(p.Off(s)); }
            int one = (int)Packs.All[k].skills[0]; p.skill[one] = 3; var was = p.Pack(); p.GivePack(k); Assert.AreEqual(was, p.Pack()); Assert.AreEqual(3, p.skill[one]); Assert.IsTrue(Progress.Unpack(was).HasPack(k)); Assert.AreEqual(k < 2, p.PartOfPack(2));
        }
        public static MatchSim New(int seed, int super, int lv = 1, Level level = Level.Normal, bool solo = false)
        {
            var c = new Character("", 6, 6, 6); var sk = Enumerable.Range(0, 4).Select(_ => Skill.Of(c, solo)).ToArray(); var m = new MatchSim(7, level, true, seed, sk, false, solo); if (super >= 0) m.GiveSuper(super, lv); return m;
        }
        public class Bot { float hold; int btn; readonly System.Random r; public Bot(int s) => r = new System.Random(s);
            public HumanInput Play(MatchSim m)
            {
                var i = HumanInput.None; bool want = m.phase == Phase.Rally && m.responder == 0 && m.rules.lastTeam == 1 || m.HumanServing && m.phaseTime > 1.5f && m.phaseTime % 1f < 0.4f;
                if (want) { if (hold == 0) btn = r.Next(8) < 5 ? 0 : r.Next(4) < 3 ? 1 : 2; i.held = btn; hold += MatchSim.Dt; i.power = Mathf.Clamp01(hold); } else if (hold > 0) { i.released = btn; i.power = Mathf.Clamp01(hold); hold = 0; } return i;
            } }

        [Test] public void ThePreviewShowsEverySkillQuickly()
        {
            foreach (Super k in System.Enum.GetValues(typeof(Super))) for (int seed = 0; seed < 6; seed++)
            {
                var m = New(seed, (int)k, 1, Level.Easy, true); m.autoRun = true; m.drama = false; var s = new Showman(seed); float first = -1, t = 0; int seen = 0; bool timed = Supers.Timed((int)k); m.onEvent = e => { if (e.kind == EvKind.Super && (timed ? e.strength == 0 : k == Super.Rocket || e.strength > 0)) { seen++; if (first < 0) first = t; } };
                for (; t < 45; t += MatchSim.Dt) m.Step(s.Play(m, MatchSim.Dt)); Assert.GreaterOrEqual(seen, 2, k + " " + seed); Assert.That(first, Is.InRange(0f, 16f), k + " " + seed);
            }
        }
        [Test] public void AfterAMatchYouAreShownASkillYouDoNotHave()
        {
            var p = new Progress(); var got = new System.Collections.Generic.HashSet<int>(); for (int n = 0; n < 30; n++) { int k = p.Tempt(n); Assert.AreEqual(0, p.skill[k]); Assert.LessOrEqual(Supers.LevelFor(k), p.Level + 5); got.Add(k); } Assert.Greater(got.Count, 3);
            for (int i = 0; i < Supers.Count; i++) p.skill[i] = 1; Assert.AreEqual(-1, p.Tempt(3)); p.skill[15] = 0; Assert.AreEqual(15, p.Tempt(7));
        }
        [Test] public void EverySuperHelpsALittleAndNeverDecidesTheMatch()
        {
            const int N = 160; const float Clumsy = 0.24f; const int K = Supers.Count + 1; var win = new int[K]; var pts = new int[K]; var used = new int[K]; var fired = new int[K]; var gained = new int[K]; var gate = new object();
            System.Threading.Tasks.Parallel.For(0, K * N, j =>
            {
                int k = j / N - 1, seed = j % N + 900; var m = New(seed, k, 2); m.agents[0].skill.sloppy *= 2.2f; m.agents[0].maxSpeed *= 0.9f; var b = new Bot(seed); var lazy = new System.Random(seed); int rally = -1; bool skip = false; int u = 0, f = 0, g = 0, open = -1;
                m.onEvent = e => { if (e.kind == EvKind.Super) { if (e.strength > 0) { f++; open = m.rules.score[0] + m.rules.score[1]; } else u++; } if (e.kind == EvKind.Result) { if (open >= 0 && e.team == 0) g++; open = -1; } };
                for (int i = 0; i < 120 * 60 * 25 && m.phase != Phase.MatchOver; i++) { if (m.phase == Phase.ServePrep || m.phase == Phase.Rally && m.responder == 0) m.UseSuper(); if (m.rules.hitCount != rally) { rally = m.rules.hitCount; skip = lazy.NextDouble() < Clumsy; } var inp = b.Play(m); m.Step(skip && m.phase == Phase.Rally ? HumanInput.None : inp); }
                Assert.AreEqual(Phase.MatchOver, m.phase); lock (gate) { if (m.rules.Winner == 0) win[k + 1]++; pts[k + 1] += m.rules.score[0] - m.rules.score[1]; used[k + 1] += u; fired[k + 1] += f; gained[k + 1] += g; }
            });
            Debug.Log("[STATS] supers: " + string.Join(" | ", Enumerable.Range(0, K).Select(i => $"{(i == 0 ? "none" : ((Super)(i - 1)).ToString())} win {win[i] * 100 / N}% diff {pts[i] / (float)N:0.0} used {used[i] / (float)N:0.0} shot {fired[i] / (float)N:0.0} won {100 * gained[i] / Mathf.Max(1, fired[i])}%")));
            for (int i = 1; i < K; i++) { Assert.Greater(used[i], N, ((Super)(i - 1)).ToString()); Assert.GreaterOrEqual(pts[i], pts[0] - N * 0.6f, ((Super)(i - 1)).ToString()); Assert.LessOrEqual((win[i] - win[0]) * 100f / N, 24, ((Super)(i - 1)).ToString()); }
        }

        [Test] public void TrickShotsLandIn()
        {
            foreach (var k in new[] { Super.Thunder, Super.Curve, Super.Drop, Super.Rocket, Super.Sky, Super.Moon, Super.Ghost, Super.Zigzag, Super.Ice, Super.Fire, Super.Copy })
            {
                int shots = 0, good = 0; float top = 0, fast = 0; for (int seed = 0; seed < 24; seed++) { var m = New(seed, (int)k, 3); var b = new Bot(seed); m.onEvent = e => { if (e.kind == EvKind.Super && e.strength > 0) shots++; };
                    for (int i = 0; i < 120 * 60 * 4 && m.phase != Phase.MatchOver; i++) { int was = shots; m.UseSuper(); m.Step(b.Play(m)); if (shots > was) { if (m.landingIn) good++; top = Mathf.Max(top, m.path.TakeWhile(p => p.bounces == 0).Max(p => p.pos.y)); fast = Mathf.Max(fast, m.ballVel.magnitude); } } }
                Debug.Log($"[STATS] {k}: {good}/{shots} in, top {top:0.0} m, speed {fast * 3.6f:0} km/h"); Assert.Greater(shots, 12); Assert.Greater(good, shots * 0.85f, k.ToString());
            }
        }

        [Test] public void NoSuperMeansTheSameMatchAsBefore()
        {
            var a = New(5, -1); var b = New(5, (int)Super.Wind); var x = new Bot(1); var y = new Bot(1); for (int i = 0; i < 120 * 90; i++) { a.Step(x.Play(a)); b.Step(y.Play(b)); Assert.IsFalse(a.UseSuper()); } Assert.AreEqual(a.ballPos, b.ballPos); Assert.IsFalse(a.SuperReady);
        }

        [Test] public void SaveKeepsCharacterAndSkills()
        {
            var p = new Progress { coins = 1000, exp = Growth.Total(2) }; Assert.AreEqual(1, p.skill[0]); Assert.IsFalse(p.Equip(3)); Assert.IsTrue(p.Learn(3)); Assert.AreEqual(3, p.using_); Assert.AreEqual(800, p.coins); Assert.IsTrue(p.Learn(3)); Assert.IsTrue(p.Equip(0));
            var r = new System.Random(2); p.me.made = true; p.me.Shuffle(r); p.me.Turn(1, -1); p.me.Turn(7, 2); var q = Progress.Unpack(p.Pack()); Assert.AreEqual(p.Pack(), q.Pack()); Assert.AreEqual(p.me.Who.name, q.me.Who.name); Assert.IsTrue(q.me.made);
            var old = string.Join("|", p.Pack().Split('|').Take(22)); q = Progress.Unpack(old); Assert.AreEqual(p.coins, q.coins); Assert.IsFalse(q.me.made); Assert.AreEqual(1, q.skill[0]); Assert.AreEqual(0, q.skill[3]);
            var f = p.Pack().Split('|'); f[3] = "-1,-1,-1"; q = Progress.Unpack(string.Join("|", f)); Assert.AreEqual(p.coins, q.coins); Assert.AreEqual(6, q.wear.Length); Assert.IsTrue(q.wear.All(w => w == -1));
        }

        [Test] public void OwnCharacterFitsEveryMode()
        {
            for (int s = 0; s < 4; s++) { var p = new Persona(); p.v[7] = s; var c = p.Who; Assert.AreEqual(19, c.speed + c.power + c.control); }
            for (int g = 0; g < 2; g++) for (int part = 0; part < Persona.Fields; part++) { var p = new Persona(); p.v[0] = g; int n = p.Options(part); for (int i = 0; i < n; i++) p.Turn(part, 1); Assert.Less(p.v[part], n); }
            for (int seed = 0; seed < 40; seed++) { var c = Cup.New(Persona.Id, seed % 8, new System.Random(seed)); Assert.AreEqual(8, c.who.Distinct().Count()); Assert.NotNull(Cup.Unpack(c.Pack())); }
            for (int i = 0; i < Career.Count; i++) Assert.AreEqual(4, Career.Get(i, Persona.Id, 1).cast.Distinct().Count());
            var se = new Season(); se.Sync(77); for (int t = 1; t < 6; t++) Assert.IsFalse(se.Faces(t, Persona.Id, 2).Contains(Persona.Id));
        }
    }
}
