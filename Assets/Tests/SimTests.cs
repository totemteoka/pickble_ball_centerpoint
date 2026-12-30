using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Pickle.Tests
{
    public class RulesTests
    {
        [Test] public void FirstTeamGetsOnlyOneServer()
        {
            var r = new Rules(11, 0) { server = 0 };
            Assert.AreEqual(2, r.serverNumber);
            Assert.AreEqual(RallyResult.SideOut, r.EndRally(1));
            Assert.AreEqual(1, r.servingTeam);
            Assert.AreEqual(1, r.serverNumber);
            Assert.AreEqual(0, r.score[0] + r.score[1]);
        }

        [Test] public void ServingTeamScoresAndSwitchesSides()
        {
            var r = new Rules(11, 0) { server = 0 };
            Assert.IsTrue(r.ServeFromRight);
            r.EndRally(0);
            Assert.AreEqual(1, r.score[0]);
            Assert.AreEqual(0, r.server);
            Assert.IsFalse(r.ServeFromRight);
        }

        [Test] public void SecondServerThenSideOut()
        {
            var r = new Rules(11, 0) { server = 0 };
            r.EndRally(1);
            int first = r.server;
            Assert.AreEqual(RallyResult.SecondServer, r.EndRally(0));
            Assert.AreEqual(1 - first, r.server);
            Assert.AreEqual(RallyResult.SideOut, r.EndRally(0));
            Assert.AreEqual(0, r.servingTeam);
        }

        [Test] public void MustWinByTwo()
        {
            var r = new Rules(11, 0);
            r.score[0] = 11; r.score[1] = 10;
            Assert.AreEqual(-1, r.Winner);
            r.score[0] = 12;
            Assert.AreEqual(0, r.Winner);
        }

        [Test] public void TwoBounceRuleAndKitchen()
        {
            var r = new Rules(11, 0) { server = 0 };
            r.BeginRally();
            r.OnHit(0, false);
            Assert.AreEqual(Fault.TwoBounceRule, r.OnHit(1, false));
            r.BeginRally();
            r.OnHit(0, false); Assert.AreEqual(-1, r.OnBounce(new Vector3(-1.5f, 0, 5), out _));
            r.OnHit(1, false); Assert.AreEqual(-1, r.OnBounce(new Vector3(1, 0, -5), out _));
            Assert.AreEqual(Fault.None, r.OnHit(0, false));
            Assert.AreEqual(Fault.KitchenVolley, r.OnHit(1, true));
        }

        [Test] public void ServeMustLandDiagonalPastKitchen()
        {
            var r = new Rules(11, 0) { server = 0 };
            Vector3 good = new Vector3(-1.5f, 0, 5), wrong = new Vector3(1.5f, 0, 5), shortBall = new Vector3(-1.5f, 0, 1.5f);
            r.BeginRally(); r.OnHit(0, false); Assert.AreEqual(-1, r.OnBounce(good, out _));
            r.BeginRally(); r.OnHit(0, false); Assert.AreEqual(0, r.OnBounce(wrong, out var f1)); Assert.AreEqual(Fault.ServeOut, f1);
            r.BeginRally(); r.OnHit(0, false); Assert.AreEqual(0, r.OnBounce(shortBall, out var f2)); Assert.AreEqual(Fault.ServeShort, f2);
        }

        [Test] public void SecondBounceLosesRallyAndLinesAreIn()
        {
            var r = new Rules(11, 0);
            r.BeginRally(); r.OnHit(0, false); r.OnBounce(new Vector3(-1, 0, 5), out _); r.OnHit(1, false);
            Assert.AreEqual(-1, r.OnBounce(new Vector3(Court.HalfW, 0, -Court.HalfL), out _));
            Assert.AreEqual(0, r.OnBounce(new Vector3(0, 0, -9), out var f)); Assert.AreEqual(Fault.DoubleBounce, f);
        }
    }

    public class ProgressTests
    {
        [Test] public void CareerStagesAreValidForEveryTeam()
        {
            for (int you = 0; you < 8; you++) for (int mate = 0; mate < 8; mate++) if (you != mate) for (int i = 0; i < Career.Count; i++)
            {
                var c = Career.Get(i, you, mate); Assert.AreEqual(4, c.cast.Distinct().Count()); Assert.AreEqual(Goal.Win, c.goals[0]); Assert.AreEqual(3, c.goals.Distinct().Count()); Assert.Greater(c.need[1] * c.need[2], 0);
                CollectionAssert.AreEqual(c.cast, Career.Get(i, you, mate).cast);
            }
        }
        [Test] public void StarsPayOnceAndUnlockTheNextStage()
        {
            var p = new Progress(); p.Today(100); Assert.AreEqual(0, p.Unlocked); Assert.AreEqual(0, p.Finish(0, 0)); Assert.AreEqual(0, p.Unlocked);
            Assert.AreEqual(50, p.Finish(0, 3)); Assert.AreEqual(1, p.Unlocked); Assert.AreEqual(25, p.Finish(0, 5)); Assert.AreEqual(0, p.Finish(0, 7)); Assert.AreEqual(3, p.StarSum); Assert.AreEqual(75, p.coins);
            var c = Career.Get(0, 0, 1); Assert.AreEqual(0, c.Judge(false, 3, 5, 9, 9, 40)); Assert.AreEqual(7, c.Judge(true, 5, 0, 9, 9, 40)); Assert.AreEqual(1, c.Judge(true, 5, 3, 0, 0, 1));
        }
        [Test] public void ShopNeedsCoinsAndRemembersWhatYouWear()
        {
            var p = new Progress { coins = 200 }; var it = Progress.Shop[0]; Assert.IsFalse(p.Use(it)); Assert.IsTrue(p.Buy(it)); Assert.IsFalse(p.Buy(it)); Assert.AreEqual(80, p.coins); Assert.IsFalse(p.Buy(Progress.Shop[7]));
            Assert.IsTrue(p.Use(it)); p.Today(9); p.best[1] = 42; var q = Progress.Unpack(p.Pack()); Assert.AreEqual(p.Pack(), q.Pack()); Assert.AreEqual(0, q.wear[0]); q.Use(it); Assert.AreEqual(-1, q.wear[0]);
            foreach (var bad in new[] { null, "", "1|2", "x|y", p.Pack().Replace(",", ",z") }) Assert.AreEqual(0, Progress.Unpack(bad).coins);
            Assert.AreEqual(Progress.Shop.Length, Progress.Shop.Select(i => i.Key).Distinct().Count());
        }
        [Test] public void EveryLanguageHasEveryLine()
        {
            Dictionary<string, string> Read(string c) => Resources.Load<TextAsset>("Lang/" + c).text.Trim().Split('\n').ToDictionary(l => l.Split('|')[0], l => l.Split('|')[1]);
            var all = Read("vi"); Assert.Greater(all.Count, 200);
            foreach (var c in new[] { "es", "pt", "fr", "de", "id", "ja", "ko" }) { var d = Read(c); CollectionAssert.AreEquivalent(all.Keys, d.Keys, c); foreach (var k in d) { Assert.IsNotEmpty(k.Value, c + ": " + k.Key); Assert.AreEqual(k.Key.Contains("{0}"), k.Value.Contains("{0}"), c + ": " + k.Key); } }
            foreach (var it in Progress.Shop) Assert.IsTrue(all.ContainsKey(it.name), it.name); foreach (var c in GameConfig.Roster) Assert.IsTrue(all.ContainsKey(c.name), c.name); foreach (var m in Progress.Medals) { Assert.IsTrue(all.ContainsKey(m.name), m.name); Assert.IsTrue(all.ContainsKey(m.what), m.what); }
        }
        [Test] public void MedalsCountUpPayOnceAndOldSavesStillOpen()
        {
            var p = new Progress { coins = 7 }; for (int i = 0; i < 100; i++) p.Count(true, 3, 1, 5 + i % 20, 60 + i % 40, i % 30 == 0); foreach (var it in Progress.Shop) p.owned.Add(it.Key); for (int i = 0; i < Career.Count; i++) p.stars[i] = 7; foreach (var s in new[] { Stat.Served, Stat.TeamWins, Stat.Daily, Stat.Titles }) p.total[(int)s] = 1000; for (int i = 0; i < p.lesson.Length; i++) p.lesson[i] = 3; for (int i = 0; i < p.pro.Length; i++) p.pro[i] = 3; for (int i = 0; i < 4; i++) { p.self[i] = 5; p.decorOwn[i] = 31; } for (int i = 0; i < 6; i++) p.club.lv[i] = 5; for (int i = 0; i < Crew.Size; i++) p.club.Warm(i, 999); p.club.grads = 10; p.club.deals = 20;
            int sum = 7; for (int i = 0; i < Progress.Medals.Length; i++) { Assert.IsTrue(p.MedalReady(i), Progress.Medals[i].name); sum += p.TakeMedal(i); Assert.AreEqual(0, p.TakeMedal(i)); } Assert.AreEqual(sum, p.coins); p.Today(5);
            var q = Progress.Unpack(p.Pack()); Assert.AreEqual(p.Pack(), q.Pack()); Assert.IsFalse(q.MedalReady(0));
            var old = string.Join("|", p.Pack().Split('|').Take(10)); var r = Progress.Unpack(old); Assert.AreEqual(p.coins, r.coins); Assert.AreEqual(0, r.total[0]); Assert.AreEqual(60, r.StarSum);
        }
        [Test] public void DailyTasksAndGiftsPayOncePerDay()
        {
            for (int d = 1; d < 60; d++)
            {
                var p = new Progress(); p.Today(d); Assert.AreEqual(3, Enumerable.Range(0, 3).Select(i => p.TaskAt(i).kind).Distinct().Count());
                for (int i = 0; i < 3; i++) { Assert.AreEqual(0, p.Claim(i)); p.Track(p.TaskAt(i).kind, 99); Assert.Greater(p.Claim(i), 0); Assert.AreEqual(0, p.Claim(i)); }
            }
            var g = new Progress(); for (int d = 10; d < 17; d++) { Assert.AreEqual(Progress.Gift[d - 10], g.TakeGift(d)); Assert.AreEqual(0, g.TakeGift(d)); }
            Assert.AreEqual(20, g.TakeGift(17)); Assert.AreEqual(25, g.TakeGift(18)); Assert.AreEqual(20, g.TakeGift(25));
        }
        /// Bài học của thầy: đánh mẫu phải luôn đúng, làm theo lời thầy thì đạt, làm sai thì bị bắt lỗi đúng chỗ.
        [Test] public void CoachLessonsTeachWhatTheySay([Values(0, 1, 2, 3, 4, 5, 6, 7, 8)] int k)
        {
            var l = Lesson.All[k]; var seen = new List<Mark>(); int demoBad = 0; float slow = 0;
            List<Mark> Run(int seed, int mode, bool auto)
            {   // mode: 0 làm đúng, 1 không bấm gì, 2 sai cú, 3 không chỉ hướng
                var v = new List<Mark>(); MatchSim m = null; m = new MatchSim(11, Level.Normal, true, seed) { autoRun = auto, onEvent = e => { if (e.kind == EvKind.Coach) { if (e.team == 1) { if (e.strength > 1) { demoBad++; Debug.Log($"[STATS] demo {l.name} {(Mark)(int)e.strength} at {e.pos}"); } } else v.Add((Mark)(int)e.strength); } } };
                m.BeginCoach(k); for (int i = 0; i < 240; i++) m.Step(HumanInput.None); Assert.IsFalse(m.coachLive); m.CoachGo(true); int t = 0; while (!m.coachHold && t++ < 120 * 12) m.Step(HumanInput.None); Assert.IsTrue(m.coachHold, "đánh mẫu phải kết thúc"); m.CoachGo(false);
                int n = 0; for (; n < 120 * 90 && m.phase != Phase.MatchOver && v.Count < 6; n++)
                {
                    var inp = HumanInput.None; bool near = m.coachLive && m.rules.lastTeam == 1 && (!l.leave || mode == 2);
                    if (near && mode != 1) { inp.held = (l.use == Shot.Soft ? 1 : l.use == Shot.Lob ? 2 : 0); if (mode == 2 && !l.leave) inp.held = inp.held == 1 ? 0 : 1; inp.power = 0.45f; if (mode != 3) inp.steer = new Vector2(m.drillTarget.x / GameConfig.AimWide, 0); } m.Step(inp);
                }
                slow = Mathf.Max(slow, n / 120f / Mathf.Max(1, v.Count)); return v;
            }
            var good = new List<Mark>(); for (int s = 0; s < 12; s++) good.AddRange(Run(s, 0, s % 2 == 0)); int ok = good.Count(x => x <= Mark.GoodLeave); var idle = Run(50, 1, true); var wrong = Run(51, 2, true); var plain = Run(52, 3, true);
            Debug.Log($"[STATS] lesson {k} {l.name}: right {ok}/{good.Count} [{string.Join(",", good.Where(x => x > Mark.GoodLeave).Distinct())}] idle={string.Join(",", idle.Distinct())} wrong={string.Join(",", wrong.Distinct())} no-aim={string.Join(",", plain.Distinct())} s/ball={slow:0.0}");
            Assert.AreEqual(0, demoBad); Assert.GreaterOrEqual(ok, good.Count * 0.85f); Assert.IsTrue(idle.All(x => x == (l.leave ? Mark.GoodLeave : Mark.Late))); Assert.IsTrue(wrong.All(x => x == (l.leave ? Mark.ShouldLeave : Mark.WrongShot))); if (Mathf.Abs(l.target.x) > 1) Assert.IsTrue(plain.All(x => x == Mark.Off)); Assert.Less(slow, 9);
            var sim = new MatchSim(11, Level.Normal, true, 1); sim.BeginCoach(k); var a = new List<Vector3>(); var b = new List<Vector3>(); sim.CoachLines(a, b); Assert.Greater(a.Count, 8); if (!l.leave) { Assert.Greater(b.Count, 5); Assert.Less((a[a.Count - 1] - new Vector3(l.me.x, 1, l.me.y)).magnitude, 2.6f); Assert.Less((b[b.Count - 1] - sim.drillTarget).magnitude, 1f); } else Assert.IsFalse(Court.InBounds(a[a.Count - 1]));
        }
        [Test] public void CoachTestMixesEverySituationAndSavesStars()
        {
            var kinds = new HashSet<Lesson>(); int over = 0; MatchSim m = null; m = new MatchSim(11, Level.Normal, true, 4) { onEvent = e => { if (e.kind == EvKind.MatchOver) over++; } }; m.BeginCoach(Lesson.Count); m.CoachGo(false);
            for (int i = 0; i < 120 * 150 && m.phase != Phase.MatchOver; i++) { kinds.Add(m.lesson); var l = m.lesson; var inp = HumanInput.None; if (m.coachLive && m.rules.lastTeam == 1 && !l.leave) { inp.held = l.use == Shot.Soft ? 1 : l.use == Shot.Lob ? 2 : 0; inp.power = 0.45f; inp.steer = new Vector2(m.drillTarget.x / GameConfig.AimWide, 0); } m.Step(inp); }
            Assert.AreEqual(1, over); Assert.AreEqual(Lesson.Count, kinds.Count); Assert.AreEqual(10, m.coachTries); Assert.GreaterOrEqual(m.coachGood, 8);
            var p = new Progress(); p.Today(3); var before = string.Join("|", p.Pack().Split('|').Take(12)); Assert.AreEqual(20, p.Learned(2, 2)); Assert.AreEqual(0, p.Learned(2, 1)); Assert.AreEqual(10, p.Learned(2, 3)); Assert.AreEqual(p.Pack(), Progress.Unpack(p.Pack()).Pack()); Assert.AreEqual(3, Progress.Unpack(before).day);
            Assert.AreEqual(3, Lesson.Stars(false, 3, 3)); Assert.AreEqual(1, Lesson.Stars(false, 3, 9)); Assert.AreEqual(0, Lesson.Stars(true, 5, 10));
        }
        /// Khách vào ra đều, không ai kẹt hay đi xuyên sân; càng nâng cấp càng nhiều xu mà không thành máy in tiền.
        [Test] public void ClubLifeFlowsAndPays([Values(0, 1, 2)] int price, [Values(0, 2, 5)] int lv)
        {
            var p = new Progress { coins = 100 }; var c = p.club; c.price = price; for (int f = 0; f < 6; f++) c.lv[f] = f == 0 ? 1 + lv : lv; if (lv == 5) c.rating = 90;
            var life = new ClubLife(c, p, 7); int had = p.coins, day = c.day, most = 0, paid = 0, tips = 0, answered = 0, cups = 0, angry = 0; var age = new Dictionary<int, float>(); var seen = new HashSet<ClubLife.Goal>(); const float dt = 1 / 30f; Assert.Greater(life.Inside, 0, "vào phải thấy khách sẵn"); Assert.AreEqual(100, p.coins);
            for (int i = 0; i < 30 * 60 * 12; i++)
            {
                life.Step(dt); foreach (var e in life.events) { if (e.kind == ClubLife.Ev.Pay) paid += e.n; if (e.kind == ClubLife.Ev.Cup) { cups++; paid += e.n; } if (e.kind == ClubLife.Ev.Angry) angry++; } life.events.Clear();
                if (life.pending != null) { life.Answer(i % 2 == 0 || life.pending == Club.Cup); answered++; } if (i % 400 == 0 && life.coins.Count > 0) { Assert.IsTrue(life.Collect(life.coins[0])); tips++; }
                most = Mathf.Max(most, life.guests.Count); if (i % 15 > 0) continue; Assert.AreEqual(life.guests.Count, life.guests.Select(g => g.id).Distinct().Count());
                foreach (var g in life.guests)
                {
                    seen.Add(g.goal); age.TryGetValue(g.id, out float a); age[g.id] = a + 0.5f; Assert.Less(a, 130, $"kẹt {g.goal} {g.st} {g.pos}"); Assert.IsFalse(float.IsNaN(g.pos.x + g.pos.y + g.yaw)); Assert.Less(Mathf.Abs(g.pos.x), 32); Assert.Greater(g.pos.y, -18); Assert.Less(g.pos.y, 21);
                    if (g.st == ClubLife.St.Walk && g.goal != ClubLife.Goal.Court) for (int k = 0; k < 6; k++) if (life.courts[k].p != null && g.party != life.courts[k].p) { var d = g.pos - ClubLife.CourtAt(k); Assert.IsFalse(Mathf.Abs(d.x) < 4f && Mathf.Abs(d.y) < 2.2f && age[g.id] > 0 && g.goal == ClubLife.Goal.Queue, "đi xuyên sân đang đánh"); }
                }
            }
            Assert.Less(most, 60); Assert.Greater(c.day, day + 3); Assert.Greater(paid, 5); Assert.Greater(tips, 0); Assert.Greater(answered, 3); Assert.GreaterOrEqual(p.coins, 0); if (lv > 0) foreach (var g in new[] { ClubLife.Goal.Cafe, ClubLife.Goal.Shop, ClubLife.Goal.Lesson, ClubLife.Goal.Stand }) Assert.IsTrue(seen.Contains(g), g + " không ai tới");
            float real = paid / 12f; if (lv == 5) Assert.Less(real, 70); Debug.Log($"[STATS] club giá {price} bậc {lv}: {real:0.0} xu/phút (ước {c.Rate:0.0}), đông nhất {most}, bực {angry}, giải {cups}, đánh giá {c.rating}");
        }
        /// Nhân viên, khu mới, khách VIP: mở đúng cấp, có người tới, trả tiền, và lưu lại được.
        [Test] public void ClubStaffAreasAndVips()
        {
            var p = new Progress { coins = 1000000 }; var c = p.club; Assert.IsFalse(c.Hire(0, p)); Assert.IsFalse(c.Expand(0, p)); Assert.IsFalse(c.Annex(p)); p.exp = Growth.Total(18); Assert.IsTrue(c.Annex(p)); for (int f = 0; f < 6; f++) while (c.Upgrade(f, p)) { } float r0 = c.Rate; int had = p.coins;
            for (int i = 0; i < Club.Staff.Length; i++) { Assert.IsTrue(c.Hire(i, p)); Assert.IsTrue(c.Hire(i, p)); Assert.IsTrue(c.Hire(i, p)); Assert.IsFalse(c.Hire(i, p)); } for (int i = 0; i < 3; i++) { Assert.IsTrue(c.Expand(i, p)); Assert.IsTrue(c.Expand(i, p)); Assert.IsTrue(c.Expand(i, p)); } Debug.Log($"[STATS] club thêm: {had - p.coins} xu, thu {r0:0.0} lên {c.Rate:0.0} mỗi phút"); Assert.That(c.Rate / r0, Is.InRange(1.1f, 1.7f));
            c.rating = 80; var life = new ClubLife(c, p, 5); int kid = 0, vip = 0, spots = 0, greeted = 0; float sum = 0; var age = new Dictionary<int, float>(); const float dt = 1 / 30f;
            for (int i = 0; i < 30 * 60 * 12; i++)
            {
                int n = life.coins.Count; life.Step(dt); foreach (var e in life.events) { if (e.kind == ClubLife.Ev.Pay) { sum += e.n; if (life.coins.Count < n) kid++; } if (e.kind == ClubLife.Ev.Vip) { vip++; sum += e.n; } } life.events.Clear(); if (life.pending != null) life.Answer(true); if (life.Greet()) greeted++;
                if (i % 15 > 0) continue; foreach (var g in life.guests) { age.TryGetValue(g.id, out float a); age[g.id] = a + 0.5f; Assert.Less(a, 170, $"kẹt {g.goal} {g.st} {g.pos}"); if (g.st == ClubLife.St.Relax) { spots |= 1 << g.area; Assert.Less((g.pos - ClubLife.SpotAt(g.area, g.seat)).magnitude, 0.2f); } }
            }
            Assert.AreEqual(7, spots, "khu nào cũng phải có khách"); Assert.Greater(kid, 5); Assert.Greater(greeted, 2); Assert.Greater(vip, 2); Assert.GreaterOrEqual(c.vips, vip); Assert.Less(sum / 12, 110); Debug.Log($"[STATS] club đầy đủ: {sum / 12:0.0} xu/phút, vip {vip}, nhặt hộ {kid}");
            for (int g = 0; g < 6; g++) { int k = 0; while (c.Claim(g, p) > 0) k++; Assert.AreEqual(k, c.goal[g]); Assert.LessOrEqual(k, Club.Steps); } Assert.Greater(c.goal[4], 3); var q = Progress.Unpack(p.Pack()); Assert.AreEqual(p.Pack(), q.Pack()); Assert.AreEqual(c.staff, q.club.staff); Assert.AreEqual(c.area, q.club.area); Assert.AreEqual(c.goal, q.club.goal);
            var f2 = new Progress { coins = 7 }.Pack().Split('|'); f2[15] = "4,60,1,3000000,0,90,2,1,1,0,0,0"; var old = Progress.Unpack(string.Join("|", f2)); Assert.AreEqual(7, old.coins); Assert.AreEqual(4, old.club.day); Assert.AreEqual(2, old.club.lv[0]); Assert.AreEqual(0, old.club.staff.Sum());
            Assert.AreEqual(new[] { "Gym", "VIP guests", "Sponsors" }, Club.OpenAt(7, 9)); Assert.AreEqual(new[] { "Receptionist", "More land" }, Club.OpenAt(5, 7));
        }
        /// Khách quen: ghé đều, thân dần, quà mỗi bậc nhận một lần; hoạt động có lời, kéo thêm khách và phải nghỉ mấy ngày mới làm lại.
        [Test] public void ClubRegularsAndEvents([Values(2, 9)] int seed)
        {
            var p = new Progress { coins = 5000, exp = Growth.Total(18) }; p.total[(int)Stat.Served] = 200; var c = p.club; c.rating = 70; for (int f = 0; f < 6; f++) for (int i = 0; i < 3; i++) c.Upgrade(f, p); var life = new ClubLife(c, p, seed); int hi = 0, funs = 0, twice = 0; const float dt = 1 / 30f; int fans = 0; float profit = 0; int spent = 0;
            for (int i = 0; i < 30 * 60 * 14; i++)
            {
                life.Step(dt); int now = life.guests.Count(g => g.goal == ClubLife.Goal.Fest); fans = Mathf.Max(fans, now); if (life.fun < 0 && life.guests.TrueForAll(g => g.st != ClubLife.St.Watch || g.goal != ClubLife.Goal.Fest || g.t < 5) == false) Assert.Fail("người xem không về"); foreach (var e in life.events) if (e.kind == ClubLife.Ev.Fun) { funs++; profit += e.n - spent; Assert.Greater(e.n, spent); } life.events.Clear(); if (life.pending != null) life.Answer(true); if (life.Hello() >= 0) hi++;
                Assert.AreEqual(life.guests.Count(g => g.who >= 0), life.guests.Where(g => g.who >= 0).Select(g => g.who).Distinct().Count()); if (i % 900 != 0) continue; for (int f = 0; f < Club.Funs.Length; f++) { int coins = p.coins, cost = c.FunCost(f); if (life.Host(f)) { spent = cost; Assert.AreEqual(coins - cost, p.coins); if (life.Host(f)) twice++; Assert.AreEqual(Club.FunRest, c.FunWait(f)); break; } }
            }
            Assert.Greater(hi, 8); Assert.Greater(funs, 3); Assert.AreEqual(0, twice); Assert.AreEqual(funs, c.funs); Assert.Greater(c.HeartSum, 6); for (int i = 0; i < Crew.Size; i++) if (Crew.Needs(i) > p.total[(int)Stat.Served]) Assert.AreEqual(0, c.bond[i]);
            Debug.Log($"[STATS] khách quen: chào {hi}, tim {c.HeartSum}; hoạt động {funs}, lãi {profit}, người xem {fans}, đánh giá {c.rating}"); Assert.Less(profit / funs, 60); Assert.AreEqual(ClubLife.Fans, fans); Assert.Greater(c.rating, 60);
            int who = System.Array.FindIndex(c.bond, x => x >= 2), had = p.coins, n = 0; while (c.ClaimBond(who, p) > 0) n++; Assert.AreEqual(c.Heart(who), n); Assert.Greater(p.coins, had); Assert.AreEqual(0, c.ClaimBond(who, p)); var q = Progress.Unpack(p.Pack()); Assert.AreEqual(p.Pack(), q.Pack()); Assert.AreEqual(c.bond, q.club.bond); Assert.AreEqual(c.funDay, q.club.funDay);
        }
        /// Tài trợ: đủ yêu cầu mới trả tiền, hết hạn thì mất. Học trò: ba buổi mỗi ngày, tập đều thì huy chương cao hơn.
        [Test] public void ClubSponsorsAndStudents()
        {
            var p = new Progress { coins = 9000 }; var c = p.club; Assert.IsFalse(c.Sign(0, p)); Assert.IsFalse(c.Adopt(0, p)); p.exp = Growth.Total(12); Assert.IsFalse(c.Adopt(0, p)); for (int f = 0; f < 6; f++) for (int i = 0; i < 2; i++) c.Upgrade(f, p);
            for (int d = 0; d < 40; d++) { c.deals = d; c.day = 1 + d * 2; var o = c.Offers(); Assert.AreEqual(3, o.Select(x => x.who).Distinct().Count()); Assert.AreEqual(3, o.Select(x => x.ask).Distinct().Count()); foreach (var x in o) { Assert.That(x.coins, Is.InRange(20, 400)); Assert.Greater(x.need, 0); if (x.ask == Club.Ask.Serve) Assert.Less(x.need, c.Rate * 1000); } }
            c.deals = 0; c.day = 3; Assert.IsTrue(c.Sign(1, p)); Assert.IsFalse(c.Sign(0, p)); Assert.AreEqual(0, c.DealNow(p)); Assert.AreEqual(0, c.ClaimDeal(p)); var q = Progress.Unpack(p.Pack()); Assert.AreEqual(c.deal.need, q.club.deal.need); Assert.AreEqual(p.Pack(), q.Pack());
            p.total[(int)Stat.Served] += c.deal.need; p.total[(int)Stat.TeamWins] += c.deal.need; c.earned += c.deal.need; c.funs += c.deal.need; c.day = 99; Assert.IsFalse(c.DealLapsed(p)); int pay = c.deal.coins, had = p.coins; Assert.AreEqual(pay, c.ClaimDeal(p)); Assert.AreEqual(had + pay, p.coins); Assert.AreEqual(1, c.deals);
            Assert.IsTrue(c.Sign(0, p)); c.day = c.dealEnd; Assert.IsFalse(c.DealLapsed(p)); c.day++; Assert.IsTrue(c.DealLapsed(p)); Assert.IsNull(c.deal);
            float[] mean = new float[2]; var tops = new int[3]; for (int g = 0; g < 60; g++)
            {
                Assert.AreEqual(3, c.Kids().Select(x => x.name).Distinct().Count()); Assert.IsTrue(c.Adopt(g % 3, p)); int day = 1000 + g * 10; bool even = g % 2 == 0; for (int s = 0; s < Club.Course; s++) { if (s % 3 == 0) { day++; Assert.AreEqual(3, c.KidLeft(day)); } Assert.AreEqual(-1, c.Graduate(p, true, out int no) == 0 ? no : 9); c.Teach(even ? s % 4 : s % 2, day); if (s % 3 == 2) Assert.AreEqual(0, c.Teach(0, day)); }
                mean[g % 2] += c.KidScore / 30f; Assert.AreEqual(p.Pack(), Progress.Unpack(p.Pack()).Pack()); Assert.Greater(c.Graduate(p, g % 4 < 2, out int m), 0); if (even) tops[m]++;
            }
            Assert.Greater(mean[0], mean[1] + 5); Assert.AreEqual(60, c.grads); Debug.Log($"[STATS] học trò: tập đều {mean[0]:0.0}, dồn {mean[1]:0.0}, huy chương {string.Join("/", tops)}"); foreach (int t in tops) Assert.Greater(t, 0);
            var f2 = p.Pack().Split('|'); f2[15] = string.Join(",", f2[15].Split(',').Take(33)); var old = Progress.Unpack(string.Join("|", f2)); Assert.AreEqual(c.lv, old.club.lv); Assert.AreEqual(c.logo, old.club.logo); Assert.IsNull(old.club.kid); Assert.AreEqual(0, old.club.HeartSum);
        }
        /// Học trò tập đủ đánh tốt hơn hẳn học trò chưa tập, và trận tốt nghiệp với bạn cùng lứa vừa sức.
        [Test] public void PupilFinalIsFair()
        {
            int Wins(int lv) { int w = 0; for (int s = 0; s < 40; s++) { var c = new Club { grads = s, kid = new Club.Kid { name = s % 14, done = Club.Course, skill = new[] { lv, lv, lv, lv } } }; var f = c.Rivals(); Assert.IsTrue(f.All(x => x.name != c.kid.name) && f[0].name != f[1].name); var m = new MatchSim(7, Level.Normal, false, 900 + s, new[] { new Skill(), c.kid.Play, f[0].Play, f[1].Play }); for (int i = 0; i < 120 * 60 * 30 && m.phase != Phase.MatchOver; i++) m.Step(HumanInput.None); if (m.rules.score[0] > m.rules.score[1]) w++; } return w; }
            int raw = Wins(1), good = Wins(9); Debug.Log($"[STATS] tốt nghiệp: chưa tập thắng {raw}/40, tập đủ {good}/40"); Assert.Greater(good, raw + 3); Assert.That(good, Is.InRange(16, 34));
        }
        /// Nhạc hoạt động: không vỡ tiếng, đủ to, chỗ nối vòng lặp không bị khựng.
        [Test] public void BandSongsAreClean([Values(0, 1)] int s)
        {
            var d = new float[Pickle.View.Bands.Length(s) * 2]; foreach (var _ in Pickle.View.Bands.Render(s, d)) { } var raw = new byte[d.Length * 4]; System.Buffer.BlockCopy(d, 0, raw, 0, raw.Length); System.IO.File.WriteAllBytes("Logs/band" + s + ".raw", raw); float top = 0, sum = 0, jump = 0; for (int i = 0; i < d.Length; i++) { Assert.IsFalse(float.IsNaN(d[i])); top = Mathf.Max(top, Mathf.Abs(d[i])); sum += d[i] * d[i]; if (i > 1) jump = Mathf.Max(jump, Mathf.Abs(d[i] - d[i - 2])); }
            Debug.Log($"[STATS] nhạc {s}: {d.Length / 2f / Pickle.View.Bands.SR:0.0}s đỉnh {top:0.00} đều {Mathf.Sqrt(sum / d.Length):0.000}"); Assert.LessOrEqual(top, 0.83f); Assert.Greater(Mathf.Sqrt(sum / d.Length), 0.07f); Assert.Less(Mathf.Abs(d[0] - d[d.Length - 2]), jump);
        }
        /// Mua đất: đúng cấp, có thêm hai sân mỗi lô, sân nào cũng có người đánh; tên và logo lưu lại được.
        [Test] public void ClubLandNameAndLogo([Values(1, 5)] int seed)
        {
            var p = new Progress { coins = 1000000 }; var c = p.club; Assert.IsFalse(c.BuyLand(p)); p.exp = Growth.Total(7); while (c.Upgrade(0, p)) { } Assert.AreEqual(6, c.lv[0]); Assert.IsTrue(c.BuyLand(p)); Assert.IsFalse(c.BuyLand(p)); Assert.AreEqual(8, c.Max(0)); p.exp = Growth.Total(20); while (c.BuyLand(p)) { } Assert.AreEqual(4, c.land); int was = p.coins;
            for (int f = 0; f < 6; f++) while (c.Upgrade(f, p)) { } Assert.AreEqual(14, c.lv[0]); for (int i = 0; i < Club.Staff.Length; i++) while (c.Hire(i, p)) { } for (int i = 0; i < 3; i++) while (c.Expand(i, p)) { }
            for (int i = 0; i < 14; i++) for (int k = 0; k < i; k++) { var d = ClubLife.CourtAt(i) - ClubLife.CourtAt(k); Assert.IsTrue(Mathf.Abs(d.x) > 10.5f || Mathf.Abs(d.y) > 6.5f, $"sân {i} đè sân {k}"); }
            c.rating = 80; var life = new ClubLife(c, p, seed); var used = new int[14]; float sum = 0; int turned = 0; var age = new Dictionary<int, float>(); const float dt = 1 / 30f; for (int i = 0; i < 30 * 60 * 8; i++)
            {
                life.Step(dt); foreach (var e in life.events) { if (e.kind == ClubLife.Ev.Pay) sum += e.n; if (e.kind == ClubLife.Ev.Angry) turned++; } life.events.Clear(); if (life.pending != null) life.Answer(true); life.Greet(); if (i % 15 > 0) continue; for (int k = 0; k < 14; k++) if (life.courts[k].on) used[k]++; foreach (var g in life.guests) { age.TryGetValue(g.id, out float a); age[g.id] = a + 0.5f; Assert.Less(a, 200, $"kẹt {g.goal} {g.st} {g.pos}"); }
            }
            Debug.Log($"[STATS] land seed {seed}: sân {string.Join(",", used)} / 960, {sum / 8:0.0} xu/phút, ước {c.Rate:0.0}, bỏ về {turned}, xây hết {was - p.coins}"); foreach (int u in used) Assert.Greater(u, 60); Assert.Less(sum / 8, 190); Assert.Greater(sum / 8, 60);
            c.Call("  Sân|của <b>Mình</b>\n nhé  "); Assert.LessOrEqual(c.name.Length, Club.NameMax); Assert.IsFalse(c.name.Contains("|") || c.name.Contains("<") || c.name.Contains("\n")); c.Pick(0, 3); c.Pick(2, 4); Assert.AreNotEqual(c.logo[2], c.logo[3]); c.Pick(1, 99); var q = Progress.Unpack(p.Pack()); Assert.AreEqual(p.Pack(), q.Pack()); Assert.AreEqual(c.name, q.club.name); Assert.AreEqual(c.logo, q.club.logo); Assert.AreEqual(4, q.club.land); Assert.AreEqual(14, q.club.lv[0]);
            var o = p.Pack().Split('|').Take(24).ToArray(); o[15] = string.Join(",", o[15].Split(',').Take(28)); var old = Progress.Unpack(string.Join("|", o)); Assert.AreEqual("", old.club.name); Assert.AreEqual(0, old.club.land); Assert.AreEqual(6, old.club.lv[0]); Assert.AreEqual(new[] { 0, 0, 0, 4 }, old.club.logo); Assert.AreEqual(p.coins, old.coins);
        }
        [Test] public void ClubUpgradesAwayAndSaves()
        {
            var p = new Progress { coins = 100000 }; var c = p.club; Assert.LessOrEqual(c.Cost(0), 25); float r0 = c.Rate; int spent = 0; for (int f = 0; f < 6; f++) { int was = 0; while (c.Cost(f) > 0) { int k = c.Cost(f); Assert.Greater(k, was); was = k; Assert.IsTrue(c.Upgrade(f, p)); spent += k; } Assert.IsFalse(c.Upgrade(f, p)); }
            Assert.AreEqual(100000 - spent, p.coins); Assert.Greater(c.Rate, r0 * 5); c.rating = 73; const int T = 3700000; Assert.AreEqual(0, c.Away(T, p)); int a = c.Away(T + 60, p), b = c.Away(T + 60 + 9999, p); Assert.Greater(a, 0); Assert.LessOrEqual(b, 2 * a + 2); Assert.AreEqual(0, c.Away(T, p), "chỉnh lùi giờ không được tiền");
            var q = Progress.Unpack(p.Pack()); Assert.AreEqual(p.Pack(), q.Pack()); Assert.AreEqual(c.lv, q.club.lv); Debug.Log($"[STATS] club nâng hết {spent} xu, vắng 1 giờ {a}, tối đa {b}");
        }
        [Test] public void TrainingCostsCoinsAndStaysSmall()
        {
            var p = new Progress { coins = 100 }; Assert.IsTrue(Training.Train(p, 1)); Assert.AreEqual(20, p.coins); Assert.IsFalse(Training.Train(p, 1)); p.coins = 99999; for (int i = 0; i < 9; i++) for (int k = 0; k < 4; k++) Training.Train(p, k); Assert.AreEqual(new[] { 5, 5, 5, 5 }, p.self);
            var s = new Skill(); Training.Apply(p, s); Assert.Less(s.speed, 1.1f); Assert.Greater(s.speed, 1.05f); Assert.Greater(s.sloppy, 0.7f); Assert.Less(s.reach, 0.15f); Assert.AreEqual(p.Pack(), Progress.Unpack(p.Pack()).Pack());
        }
        /// Bài kiểu pro: làm đúng thì ăn điểm đều, đứng im thì không điểm, và luôn dừng khi hết giờ.
        [Test] public void ProDrillsRunAndScore([Values(0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12)] int k)
        {
            var d = ProDrill.All[k]; (int n, int streak, string bad) Run(int seed, int mode)
            {   // mode: 0 làm đúng, 1 đứng im, 2 sai cú
                var bad = new Dictionary<Mark, int>(); int over = 0; var m = new MatchSim(11, Level.Normal, true, seed) { onEvent = e => { if (e.kind == EvKind.MatchOver) over++; if (e.kind == EvKind.Coach && e.strength > 1) { bad.TryGetValue((Mark)(int)e.strength, out int c); bad[(Mark)(int)e.strength] = c + 1; } } };
                m.BeginPro(k); for (int i = 0; i < 300; i++) m.Step(HumanInput.None); Assert.AreEqual(60, m.drillLeft); m.ProGo(); int was = -1;
                for (int i = 0; i < 120 * 80 && over == 0; i++)
                {
                    var inp = HumanInput.None; bool mine = m.rules.lastTeam == 1 && m.phase == Phase.Rally || m.HumanServing && m.phaseTime > 1; var use = d.kind == ProKind.Wall ? d.use : d.kind == ProKind.Serve ? Shot.Drive : m.beat.use; int b = use == Shot.Soft ? 1 : 0; if (mode == 2) b = 2;
                    float want = d.kind == ProKind.Wall ? m.drillTarget.x / 1.6f : d.kind == ProKind.Serve ? (m.drillTarget.x - Mathf.Sign(m.drillTarget.x) * Court.HalfW * 0.5f) / 1.15f : m.drillTarget.x / GameConfig.AimWide;
                    if (mine && mode != 1) { inp.steer = inp.aim = new Vector2(want, 0); inp.power = d.kind == ProKind.Serve ? 0.75f : 0.4f; if (m.HumanServing) { if (was < 0) inp.released = 0; } else inp.held = b; } m.Step(inp);
                }
                Assert.AreEqual(1, over, "phải dừng"); return (m.drillScore, m.longestRally, string.Join(" ", bad.Select(x => x.Key + ":" + x.Value)));
            }
            var g = Enumerable.Range(0, 5).Select(s => Run(s + 1, 0)).ToArray(); var idle = Run(9, 1); var wrong = Run(8, 2); Debug.Log($"[STATS] pro {k} {d.name}: {string.Join(",", g.Select(x => x.n))} streak {g.Max(x => x.streak)} bad[{string.Join(" | ", g.Select(x => x.bad))}] idle {idle.n} wrong {wrong.n} ({wrong.bad}) goals {string.Join("/", d.goals)}");
            Assert.AreEqual(0, idle.n); if (d.kind != ProKind.Serve) Assert.AreEqual(0, wrong.n); Assert.GreaterOrEqual(g.Average(x => x.n), d.goals[2]); 
        }
        [Test] public void SevenElevenIsHalfCourtAndEnds()
        {
            int wins = 0; string log = "", lastS = ""; var why = new Dictionary<string, int>(); for (int s = 1; s <= 12; s++)
            {
                int over = -1, outs = 0, was7 = -1; bool nap = false; var slip = new System.Random(s); var m = new MatchSim(11, Level.Normal, true, s, singles: true); m.onEvent = e => { if (e.kind == EvKind.MatchOver) over = e.team; if (e.kind == EvKind.Fault) { if (e.fault == Fault.Out) outs++; var key = $"{(e.team == 0 ? "me" : "ai")}-{e.fault}-{m.rules.hitCount}-{lastS}"; why.TryGetValue(key, out int wc); why[key] = wc + 1; } if (e.kind == EvKind.Hit) lastS = e.shot + (e.team == 0 ? "M" : "A"); }; m.BeginPro(13); m.ProGo();
                for (int i = 0; i < 120 * 600 && over < 0; i++) { var inp = HumanInput.None; if (m.rules.lastTeam != was7) { was7 = m.rules.lastTeam; if (was7 == 1) nap = slip.NextDouble() < 0.12; } if (!nap && m.phase == Phase.Rally && m.rules.lastTeam == 1) { inp.held = m.agents[0].pos.y < -4 ? 1 : m.SmashChance ? 0 : i / 400 % 2; inp.power = 0.4f; } m.Step(inp); }
                Assert.GreaterOrEqual(over, 0); Assert.IsTrue(m.rules.score[0] == 7 || m.rules.score[1] == 11); if (over == 0) wins++; log += $" {m.rules.score[0]}-{m.rules.score[1]}({m.longestRally},{outs})";
            }
            Debug.Log("[STATS] 7-11:" + log + " " + string.Join(" ", why.OrderByDescending(x => x.Value).Take(12).Select(x => x.Key + "=" + x.Value))); Assert.Greater(wins, 1);
            var r = new Rules(11, 1, true) { seven = true }; Assert.IsFalse(r.In(new Vector3(-0.5f, 0, 4))); Assert.IsTrue(r.In(new Vector3(0.5f, 0, 4)));
            var p = new Progress(); Assert.AreEqual(30, p.Drilled(4, 13, 2)); Assert.AreEqual(0, p.Drilled(4, 9, 1)); Assert.AreEqual(13, Progress.Unpack(p.Pack()).proBest[4]);
        }
        /// Người chơi bấm đánh đều tay thì bài tập phải chạy hết giờ và ghi được điểm; đứng im thì không điểm nào.
        [Test] public void DrillRunsForAMinuteAndRewardsAiming([Values(false, true)] bool smash)
        {
            int Run(bool play, int seed)
            {
                var sim = new MatchSim(11, Level.Normal, true, seed); sim.BeginDrill(smash); int i = 0;
                for (; i < 120 * 90 && sim.phase != Phase.MatchOver; i++)
                {
                    var inp = HumanInput.None; if (play && sim.rules.lastTeam == 1) { inp.held = !smash && sim.drillTarget.z < 3 ? 1 : 0; inp.power = 0.4f; inp.aim = new Vector2(sim.drillTarget.x / GameConfig.AimWide, 0); } sim.Step(inp);
                }
                Assert.AreEqual(Phase.MatchOver, sim.phase); Assert.Greater(i, 120 * 60); return sim.drillScore;
            }
            Assert.AreEqual(0, Run(false, 1)); int sum = 0; for (int s = 1; s < 6; s++) { int n = Run(true, s); Assert.Greater(n, 10); sum += n; } Debug.Log($"[STATS] drill smash={smash} avg {sum / 5f}");
        }
    }

    public class SimTests
    {
        [Test] public void SolvedShotLandsOnTarget()
        {
            var path = new List<BallSample>();
            foreach (var z in new[] { 1.4f, 4f, 6.3f })
            {
                var t = new Vector3(1.2f, Court.BallR, z);
                var v = BallPath.SolveOverNet(new Vector3(-1, 0.8f, -5), t, 12f, 0.1f);
                BallPath.Compute(new Vector3(-1, 0.8f, -5), v, path);
                var land = path.First(s => s.mark == BallMark.Bounce).pos;
                Assert.Less((land - t).magnitude, 0.25f);
            }
        }

        /// Cãi nhau chỉ là diễn: hiếm, đúng lúc bóng sát vạch, và không đổi người thắng pha bóng.
        [Test] public void LineCallQuarrelsAreRareAndNeverChangeTheScore()
        {
            int total = 0, matches = 24;
            System.Threading.Tasks.Parallel.For(0, matches, seed =>
            {
                var sim = new MatchSim(11, Level.Normal, false, seed + 1) { drama = true }; int blamed = -1; bool was = false; int[] score = null; bool inside = false;
                sim.onEvent = e => { if (e.kind == EvKind.Fault) blamed = e.team; if (e.kind == EvKind.Result) { Assert.AreEqual(1 - blamed, e.team); if (sim.disputing) { inside = MatchSim.Inside(sim.disputeSpot) >= 0; Assert.AreEqual(inside, sim.disputeIn, "phán đúng chỗ bóng rơi"); Assert.Less(System.Math.Abs(MatchSim.Inside(sim.disputeSpot)), 0.43f); } } };
                for (int i = 0; i < 60 * 60 * 40 && sim.phase != Phase.MatchOver; i++)
                {
                    sim.Step(HumanInput.None); if (sim.disputing && !was) score = (int[])sim.rules.score.Clone(); if (sim.disputing) Assert.AreEqual(score, sim.rules.score); was = sim.disputing;
                }
                Assert.AreEqual(Phase.MatchOver, sim.phase); Assert.LessOrEqual(sim.disputes, 2); System.Threading.Interlocked.Add(ref total, sim.disputes);
            });
            Debug.Log($"[STATS] quarrels per match {total / (float)matches:0.00}"); Assert.Greater(total, matches / 4);
        }

        [Test] public void LowBallHitsNet()
        {
            var path = new List<BallSample>();
            BallPath.Compute(new Vector3(0, 0.5f, -3), new Vector3(0, 0, 12), path);
            Assert.IsTrue(path.Any(s => s.mark == BallMark.Net));
            Assert.IsTrue(path.All(s => s.pos.z < 0));
        }

        /// Chạy nhiều trận máy đấu máy: trận phải kết thúc, đường bóng đủ dài, lỗi đa dạng.
        [TestCase(Level.Easy)] [TestCase(Level.Normal)] [TestCase(Level.Pro)]
        public void AiMatchesFinishWithRealRallies(Level level)
        {
            var hits = new List<int>(); var faults = new Dictionary<Fault, int>(); var wins = new int[2]; float secs = 0; int smash = 0, smashWin = 0; float smashV = 0, driveV = 0; int drives = 0;
            System.Threading.Tasks.Parallel.For(0, 12, seed =>
            {
                int cur = 0; bool ls = false; int lt = 0;
                var m = new MatchSim(7, level, false, seed);
                m.onEvent = e =>
                {
                    if (e.kind == EvKind.Hit) { cur++; ls = e.shot == Shot.Smash; lt = e.team; float v = m.ballVel.magnitude; lock (hits) { if (ls) { smash++; smashV += v; } else if (e.shot == Shot.Drive) { drives++; driveV += v; } } }
                    if (e.kind == EvKind.Result && ls && e.team == lt) lock (hits) smashWin++;
                    if (e.kind == EvKind.Fault) lock (hits) { hits.Add(cur); cur = 0; faults.TryGetValue(e.fault, out var n); faults[e.fault] = n + 1; }
                };
                int i = 0;
                for (; i < 120 * 60 * 25 && m.phase != Phase.MatchOver; i++)
                {
                    m.Step(HumanInput.None);
                    foreach (var a in m.agents) Assert.IsFalse(float.IsNaN(a.pos.x));
                }
                Assert.AreEqual(Phase.MatchOver, m.phase, "trận không kết thúc, seed " + seed);
                lock (hits) { wins[m.rules.Winner]++; secs += i / 120f; }
            });
            Debug.Log($"[STATS] {level}: rallies={hits.Count} avgHits={hits.Average():0.0} max={hits.Max()} wins={wins[0]}-{wins[1]} avgMatch={secs / 12:0}s faults={string.Join(",", faults.Select(k => k.Key + ":" + k.Value))} | smash={smash} ({smash / (float)hits.Count:0.00}/rally) win={smashWin} speed={smashV / Mathf.Max(1, smash):0.0} vs drive={driveV / Mathf.Max(1, drives):0.0}");
            Assert.Greater(smash / (float)hits.Count, 0.25f, "phải có smash thường xuyên"); Assert.Greater(smashV / smash, driveV / drives * 1.25f, "smash phải nhanh hơn hẳn drive");
            Assert.Greater(hits.Average(), 4.0);
            Assert.Less(hits.Average(), 40.0);
            Assert.GreaterOrEqual(faults.Count, 3);
            Assert.IsFalse(faults.ContainsKey(Fault.TwoBounceRule));
        }

        /// Luật đơn: không có người giao thứ hai, điểm chẵn giao ô phải, lẻ ô trái, thua pha là mất giao.
        [Test] public void SinglesRules()
        {
            var r = new Rules(11, 0, true); Assert.AreEqual(1, r.serverNumber); Assert.IsTrue(r.ServeFromRight); Assert.AreEqual(0, r.Receiver);
            Assert.AreEqual(RallyResult.Point, r.EndRally(0)); Assert.IsFalse(r.ServeFromRight); Assert.AreEqual(0, r.server);
            Assert.AreEqual(RallyResult.SideOut, r.EndRally(1)); Assert.AreEqual(1, r.servingTeam); Assert.IsTrue(r.ServeFromRight, "đối thủ 0 điểm thì giao ô phải"); Assert.AreEqual(1, r.score[0]); Assert.AreEqual(0, r.score[1]);
            Assert.AreEqual(RallyResult.SideOut, r.EndRally(0)); Assert.IsFalse(r.ServeFromRight, "1 điểm thì giao ô trái");
        }

        /// Hai máy đánh đơn: trận kết thúc, có pha bóng thật, hai người ngồi ngoài không bao giờ chạm bóng.
        [TestCase(Level.Easy)] [TestCase(Level.Normal)] [TestCase(Level.Pro)]
        public void SinglesMatchesFinish(Level level)
        {
            var hits = new List<int>(); var wins = new int[2]; float secs = 0; int bench = 0, smash = 0; var faults = new Dictionary<Fault, int>();
            System.Threading.Tasks.Parallel.For(0, 16, seed =>
            {
                int cur = 0, i = 0; var m = new MatchSim(7, level, false, seed, null, false, true);
                m.onEvent = e => { lock (hits) { if (e.kind == EvKind.Hit) { cur++; if (e.agent % 2 == 1) bench++; if (e.shot == Shot.Smash) smash++; } if (e.kind == EvKind.Fault) { hits.Add(cur); cur = 0; faults.TryGetValue(e.fault, out var n); faults[e.fault] = n + 1; } } };
                for (; i < 120 * 60 * 25 && m.phase != Phase.MatchOver; i++) m.Step(HumanInput.None);
                Assert.AreEqual(Phase.MatchOver, m.phase); lock (hits) { wins[m.rules.Winner]++; secs += i / 120f; }
            });
            Debug.Log($"[STATS] singles {level}: rallies={hits.Count} avgHits={hits.Average():0.0} max={hits.Max()} wins={wins[0]}-{wins[1]} avgMatch={secs / 16:0}s smash={smash} faults={string.Join(",", faults.Select(k => k.Key + ":" + k.Value))}");
            Assert.AreEqual(0, bench); Assert.Greater(hits.Average(), 3.5); Assert.Greater(wins.Min(), 1);
        }

        /// Ba mức độ khó phải khó dần với cùng một người chơi chỉ bấm nút.
        [Test] public void SinglesLevelsGetHarder()
        {
            var share = new float[3]; var text = "";
            for (int l = 0; l < 3; l++)
            {
                int mine = 0, theirs = 0, wins = 0, serves = 0; float len = 0, n = 0; var gate = new object();
                System.Threading.Tasks.Parallel.For(0, 40, seed =>
                {
                    float hold = 0; int btn = 0; var rnd = new System.Random(seed); var m = new MatchSim(7, (Level)l, true, seed, null, false, true);
                    m.onEvent = e => { lock (gate) { if (e.kind == EvKind.Hit && e.agent == 0 && e.shot == Shot.Serve) serves++; if (e.kind == EvKind.Fault) { len += m.rules.hitCount; n++; } } };
                    for (int i = 0; i < 120 * 60 * 25 && m.phase != Phase.MatchOver; i++)
                    {
                        var inp = HumanInput.None; bool want = m.phase == Phase.Rally && m.responder == 0 && m.rules.lastTeam == 1 || m.HumanServing && m.phaseTime > 1.5f && m.phaseTime % 1f < 0.4f;
                        if (want) { if (hold == 0) btn = rnd.Next(10) < 6 ? 0 : rnd.Next(5) < 4 ? 1 : 2; inp.held = btn; hold += MatchSim.Dt; inp.power = Mathf.Clamp01(hold); } else if (hold > 0) { inp.released = btn; inp.power = Mathf.Clamp01(hold); hold = 0; }
                        m.Step(inp);
                    }
                    lock (gate) { Assert.AreEqual(Phase.MatchOver, m.phase); mine += m.rules.score[0]; theirs += m.rules.score[1]; if (m.rules.Winner == 0) wins++; }
                });
                share[l] = mine / (float)(mine + theirs); text += $" {(Level)l}: wins={wins}/40 points={share[l]:P0} len={len / n:0.0}"; Assert.Greater(serves, 40);
            }
            Debug.Log("[STATS] singles human bot" + text); Assert.Greater(share[0], share[1] + 0.03f); Assert.Greater(share[1], share[2] + 0.03f); Assert.Greater(share[2], 0.1f);
        }

        /// Người chơi giữ nút Mạnh như bình thường (bấm khi bóng sang, đôi lúc thả sớm) phải gặp smash đều.
        [Test] public void HumanGetsSmashes([Values(Level.Easy, Level.Normal, Level.Pro)] Level level)
        {
            int smash = 0, hit = 0, rallies = 0, win = 0; float v = 0, secs = 0; var gate = new object();
            System.Threading.Tasks.Parallel.For(0, 40, seed =>
            {
                float hold = 0; var rnd = new System.Random(seed); int btn = 0; float stop = 1; bool mine = false;
                var m = new MatchSim(7, level, true, seed);
                m.onEvent = e => { lock (gate) { if (e.kind == EvKind.Hit && e.shot != Shot.Serve) { mine = e.agent == 0 && e.shot == Shot.Smash; if (e.agent == 0) { hit++; if (mine) { smash++; v += m.ballVel.magnitude; } } } if (e.kind == EvKind.Result) { rallies++; if (mine && e.team == 0) win++; mine = false; } } };
                for (int i = 0; i < 120 * 60 * 25 && m.phase != Phase.MatchOver; i++)
                {
                    var inp = HumanInput.None; bool inc = m.phase == Phase.Rally && m.responder == 0 && m.rules.lastTeam == 1;
                    if (!inc && hold == 0) { btn = rnd.Next(10) < 8 ? 0 : 1; stop = rnd.Next(2) == 0 ? 9f : 0.4f + (float)rnd.NextDouble() * 0.6f; }
                    bool want = inc && hold < stop || (m.HumanServing && m.phaseTime > 1.5f && m.phaseTime % 1f < 0.4f);
                    if (want) { inp.held = btn; hold += MatchSim.Dt; inp.power = Mathf.Clamp01(hold / 0.85f); } else if (hold > 0 && !inc) { inp.released = btn; inp.power = Mathf.Clamp01(hold / 0.85f); hold = 0; } else if (hold > 0 && hold < 50) { inp.released = btn; inp.power = Mathf.Clamp01(hold / 0.85f); hold = 99; }
                    m.Step(inp); lock (gate) secs += MatchSim.Dt;
                }
            });
            Debug.Log($"[STATS] human smash {level}: {smash} of {hit} hits, {smash / (float)rallies:0.00}/rally, one per {secs / Mathf.Max(1, smash):0}s, speed={v / Mathf.Max(1, smash):0.0}, outright wins={win}");
            Assert.Greater(smash / (float)rallies, 0.35f);
        }

        /// Người chơi chỉ bấm nút (tự chạy bật) vẫn đỡ và giao được bóng.
        [Test] public void ButtonOnlyHumanCanPlay()
        {
            int mateHits = 0, humanHits = 0, humanServes = 0, wins = 0, done = 0; var gate = new object();
            System.Threading.Tasks.Parallel.For(0, 8, seed =>
            {
                float hold = 0; int btn = 0; var rnd = new System.Random(seed);
                var m = new MatchSim(7, Level.Easy, true, seed);
                m.onEvent = e => { if (e.kind == EvKind.Hit && e.agent == 1 && e.shot != Shot.Serve) lock (gate) mateHits++; if (e.kind == EvKind.Hit && e.agent == 0) lock (gate) { if (e.shot == Shot.Serve) humanServes++; else humanHits++; } };
                for (int i = 0; i < 120 * 60 * 25 && m.phase != Phase.MatchOver; i++)
                {
                    var inp = HumanInput.None;
                    bool incoming = m.phase == Phase.Rally && m.responder == 0 && m.rules.lastTeam == 1;
                    bool want = incoming || (m.HumanServing && m.phaseTime > 1.5f && m.phaseTime % 1f < 0.4f);
                    if (want)
                    {
                        if (hold == 0) btn = rnd.Next(10) < 5 ? 0 : rnd.Next(5) < 4 ? 1 : 2;
                        inp.held = btn; hold += MatchSim.Dt; inp.power = Mathf.Clamp01(hold);
                    }
                    else if (hold > 0) { inp.released = btn; inp.power = Mathf.Clamp01(hold); hold = 0; }
                    m.Step(inp);
                }
                lock (gate) { if (m.phase == Phase.MatchOver) done++; if (m.rules.Winner == 0) wins++; }
            });
            Assert.AreEqual(8, done);
            Debug.Log($"[STATS] human hits={humanHits} mate hits={mateHits} serves={humanServes} wins={wins}/8");
            Assert.Greater(humanHits, 30); Assert.Greater(humanServes, 5);
            float share = mateHits / (float)(mateHits + humanHits); Assert.That(share, Is.InRange(0.3f, 0.7f), "đồng đội phải đánh cân với người chơi");
        }

        /// Bật tự chạy, cần trái chỉ hướng: bóng phải sang đúng cánh. Không chỉ hướng thì cũng không dồn vào giữa.
        [Test] public void HumanCanPickSides()
        {
            var share = new Dictionary<int, float[]>();
            foreach (int way in new[] { -1, 1, 0, 2 })   // 2: gạt cần sau khi đã thả nút, lúc bóng đang tới
            {
                int left = 0, mid = 0, right = 0, outs = 0, wins = 0; float len = 0; var gate = new object();
                System.Threading.Tasks.Parallel.For(0, 24, seed =>
                {
                    float hold = 0; int btn = 0; bool hit = false; var rnd = new System.Random(seed); var m = new MatchSim(7, Level.Normal, true, seed);
                    m.onEvent = e => { if (e.kind == EvKind.Hit) hit = e.agent == 0 && e.shot != Shot.Serve; };
                    for (int i = 0; i < 120 * 60 * 25 && m.phase != Phase.MatchOver; i++)
                    {
                        var inp = HumanInput.None; bool inc = m.phase == Phase.Rally && m.responder == 0 && m.rules.lastTeam == 1, want = way == 2 ? inc && hold < 0.25f : inc; want |= m.HumanServing && m.phaseTime > 1.5f && m.phaseTime % 1f < 0.4f;
                        if (want) { if (hold == 0) btn = rnd.Next(10) < 6 ? 0 : rnd.Next(5) < 4 ? 1 : 2; inp.held = btn; hold += MatchSim.Dt; inp.power = Mathf.Clamp01(hold); }
                        else if (hold > 0 && (way != 2 || !inc || inp.held < 0)) { if (hold < 9) { inp.released = btn; inp.power = Mathf.Clamp01(hold); } hold = inc ? 9 : 0; }
                        if (m.phase == Phase.Rally) inp.steer = new Vector2(way == 2 ? (hold >= 9 || m.agents[0].swinging ? 1 : 0) : way, 0);
                        m.Step(inp);
                        if (hit && m.hasLanding) { hit = false; float x = m.landing.x; lock (gate) { if (x < -1) left++; else if (x > 1) right++; else mid++; if (!m.landingIn) outs++; } }
                    }
                    lock (gate) if (m.rules.Winner == 0) wins++;
                });
                float n = left + mid + right; share[way] = new[] { left / n, mid / n, right / n };
                Debug.Log($"[STATS] steer {way}: n={n} left={left / n:P0} mid={mid / n:P0} right={right / n:P0} out={outs / n:P0} wins={wins}/24");
            }
            Assert.Greater(share[-1][0], 0.75f); Assert.Greater(share[1][2], 0.75f); Assert.Greater(share[2][2], 0.6f); Assert.Less(share[0][1], 0.5f);
        }

        /// Người chơi không bấm gì trong pha bóng: đồng đội phải tự đỡ được một phần.
        [Test] public void PartnerCoversIdleHuman()
        {
            int mate = 0; var gate = new object();
            System.Threading.Tasks.Parallel.For(0, 6, seed =>
            {
                var m = new MatchSim(7, Level.Easy, true, seed); float hold = 0;
                m.onEvent = e => { if (e.kind == EvKind.Hit && e.agent == 1 && e.shot != Shot.Serve) lock (gate) mate++; };
                for (int i = 0; i < 120 * 60 * 6 && m.phase != Phase.MatchOver; i++)
                {
                    var inp = HumanInput.None; if (m.HumanServing && m.phaseTime > 1.5f && m.phaseTime % 1f < 0.4f) { inp.held = 0; hold = inp.power = 0.4f; } else if (hold > 0) { inp.released = 0; inp.power = hold; hold = 0; }
                    m.Step(inp);
                }
            });
            Debug.Log($"[STATS] idle human: mate hits={mate}"); Assert.Greater(mate, 25);
        }

        /// Có những quả lốp sâu cuối sân không đập được: phải quay lại đuổi, chờ nảy rồi trả; và vẫn còn quả lốp ngắn để đập.
        [Test] public void DeepLobsForceARunBack([Values(false, true)] bool show)
        {
            int lobs = 0, smashed = 0, back = 0, dead = 0, smashes = 0, beat = 0, saved = 0, hits = 0, rallies = 0; float far = 0; var gate = new object();
            System.Threading.Tasks.Parallel.For(0, 24, seed =>
            {
                Shot last = Shot.Serve; bool open = false; MatchSim m = null; m = new MatchSim(11, Level.Normal, false, seed, null, show); m.onEvent = e =>
                {
                    lock (gate)
                    {
                        if (e.kind == EvKind.Fault) { rallies++; if (open && last == Shot.Lob) dead++; open = false; }
                        if (e.kind != EvKind.Hit) return; hits++; if (open && last == Shot.Smash) saved++; if (open && last == Shot.Lob) { if (e.shot == Shot.Smash) smashed++; else if (Mathf.Abs(e.pos.z) > 6.3f) { back++; far = Mathf.Max(far, Mathf.Abs(e.pos.z)); } }
                        last = e.shot; open = m.rules.hitCount > 1; if (last == Shot.Lob) lobs++; if (last == Shot.Smash) smashes++;
                    }
                };
                for (int i = 0; i < 120 * 900 && m.phase != Phase.MatchOver; i++) { bool b = m.beaten; m.Step(HumanInput.None); if (m.beaten && !b) lock (gate) beat++; }
            });
            Debug.Log($"[STATS] show={show}: {rallies} pha, {hits / (float)rallies:0.0} cú/pha, lốp {lobs}: đập {smashed}, chạy về trả {back} (xa nhất {far:0.0}), chết {dead}; đập {smashes}: đỡ được {saved}, bó tay {beat}");
            Assert.Greater(back, lobs * 0.25f); Assert.Greater(smashed, lobs * 0.08f); Assert.Less(dead, lobs * 0.45f);
        }

        [Test] public void ServesUseManyStyles()
        {
            var seen = new int[4]; var top = new float[4]; int style = 0, faults = 0; bool fly = false; int repeat = 0, last = -1, bad = 0, n = 0;
            for (int seed = 0; seed < 4; seed++)
            {
                var m = new MatchSim(11, Level.Normal, false, seed);
                m.onEvent = e => { if (e.kind == EvKind.Hit && e.shot == Shot.Serve) { int s = (int)m.agents[e.agent].serveStyle; seen[s]++; style = s; fly = true; if (s == last) repeat++; last = s; if (e.pos.y > 0.95f) bad++; n++; } else if (fly && e.kind != EvKind.Hit) { fly = false; if (e.kind != EvKind.Bounce) faults++; } };
                for (int i = 0; i < 120 * 60 * 25 && m.phase != Phase.MatchOver; i++) { m.Step(HumanInput.None); if (fly) top[style] = Mathf.Max(top[style], m.ballPos.y); }
                last = -1;
            }
            Debug.Log("[STATS] serve styles " + string.Join(",", seen) + $" top {top[0]:0.0},{top[1]:0.0},{top[2]:0.0},{top[3]:0.0} faults {faults}/{n}");
            int lob = seen[(int)ServeStyle.Lob]; Assert.IsTrue(seen.All(x => x > n / 12)); Assert.Less(lob, n * 0.35f);   // đa phần là drive
            Assert.Greater(top[2], 3.3f); Assert.Less(Mathf.Max(top[0], top[1], top[3]), 3f); Assert.Less(faults, n * 0.12f); Assert.AreEqual(0, repeat); Assert.AreEqual(0, bad);
        }

        [Test] public void RosterIsComplete()
        {
            CollectionAssert.AreEqual("Ethan Emma Jake Chloe Owen Grace Lucas Hannah".Split(' '), GameConfig.Roster.Select(c => c.name));
            Assert.AreEqual(4, GameConfig.DefaultCast.Distinct().Count());
        }
        [Test] public void CupRunsThreeRoundsAndSurvivesSaving()
        {
            for (int seed = 0; seed < 50; seed++)
            {
                var c = Cup.New(3, 5, new System.Random(seed)); var seen = new System.Collections.Generic.HashSet<int>();
                for (int r = 0; r < 3; r++)
                {
                    c = Cup.Unpack(c.Pack()); Assert.NotNull(c); Assert.AreEqual(r, c.round);
                    var q = c.Cast; Assert.AreEqual(3, q[0]); Assert.AreEqual(5, q[1]); Assert.IsTrue(seen.Add(q[2]) && seen.Add(q[3]));
                    if (r < 2) Assert.IsFalse(GameConfig.Roster[q[2]].alt || GameConfig.Roster[q[3]].alt);
                    Assert.AreEqual(r == 2, c.Win(11, 5));
                }
                Assert.AreEqual(6, seen.Count);
            }
            Assert.IsNull(Cup.Unpack("")); Assert.IsNull(Cup.Unpack(null)); Assert.IsNull(Cup.Unpack("1,1,2,3,4,5,6,7,0,0,0,0,0,0,0")); Assert.IsNull(Cup.Unpack("x"));
        }
        [Test] public void FeetOnKitchenLineCount()
        {
            Assert.IsTrue(Court.InKitchen(new Vector2(0, -Court.Kitchen)), "đứng trên vạch");
            Assert.IsTrue(Court.InKitchen(new Vector2(1, Court.Kitchen + 0.15f)), "mũi giày chạm vạch");
            Assert.IsFalse(Court.InKitchen(new Vector2(1, Court.VolleyLine)));
            Assert.IsFalse(Court.InKitchen(new Vector2(Court.HalfW + 0.5f, 1)), "ngoài biên dọc không phải bếp");
            var r = new Rules(11, 0); r.BeginRally(); r.OnHit(0, false); r.OnBounce(new Vector3(-1.5f, 0, 5), out _); r.OnHit(1, false); r.OnBounce(new Vector3(1, 0, -5), out _); r.OnHit(0, false); r.OnBounce(new Vector3(1, 0, 1), out _);
            Assert.AreEqual(Fault.None, r.OnHit(1, true), "bóng đã nảy thì được đứng trong bếp đánh");
        }

        /// Mọi cú vô-lê: chân trong bếp thì phải bị bắt lỗi ngay; máy không bao giờ phạm, không ai bị dịch chuyển tức thời.
        [Test] public void KitchenRuleIsAlwaysEnforced([Values(Level.Easy, Level.Normal, Level.Pro)] Level lv, [Values(false, true)] bool rushNet)
        {
            int volleys = 0, bad = 0, missed = 0, ai = 0, momentum = 0, kitchenBounce = 0, humanFaults = 0; float jump = 0; var gate = new object();
            System.Threading.Tasks.Parallel.For(0, 20, seed =>
            {
                MatchSim m = null; bool bounced = false, expect = false; int who = -1; float after = 0;
                m = new MatchSim(7, lv, true, 900 + seed) { onEvent = e => { lock (gate) {
                    if (e.kind == EvKind.Bounce) bounced = true;
                    if (e.kind == EvKind.Hit) { if (expect) missed++; expect = false; bool inside = Court.InKitchen(m.agents[e.agent].pos); if (e.shot != Shot.Serve && !bounced) { volleys++; who = e.agent; after = 0.4f; if (inside) { bad++; expect = true; if (e.agent > 0) ai++; } } else { who = -1; if (inside) kitchenBounce++; } bounced = false; }
                    if (e.kind == EvKind.Fault) { if (e.fault == Fault.KitchenVolley) { if (e.agent != 0) ai++; else humanFaults++; if (!expect) momentum++; } else if (expect) missed++; expect = false; who = -1; } } } };
                bool down = false; var last = new Vector2[4]; for (int k = 0; k < 4; k++) last[k] = m.agents[k].pos;
                for (int i = 0; i < 120 * 60 * 10 && m.phase != Phase.MatchOver; i++)
                {
                    var inp = HumanInput.None; bool want = i % 90 < 60; if (want) { inp.held = i / 90 % 3 == 2 ? 1 : 0; inp.power = 0.6f; } else if (down) { inp.released = 0; inp.power = 0.6f; } down = want; if (rushNet && m.phase == Phase.Rally) inp.move = new Vector2(0, 1); m.Step(inp);
                    lock (gate) { if (who >= 0 && after > 0) { after -= MatchSim.Dt; if (m.phase == Phase.Rally && Court.InKitchen(m.agents[who].pos)) missed++; } for (int k = 0; k < 4; k++) { jump = Mathf.Max(jump, (m.agents[k].pos - last[k]).magnitude); last[k] = m.agents[k].pos; } }
                }
            });
            Debug.Log($"[STATS] kitchen {lv} rush={rushNet}: volleys={volleys} inside={bad} missed={missed} ai={ai} momentum={momentum} humanFaults={humanFaults} legal kitchen hits after bounce={kitchenBounce} maxStep={jump:0.000}m");
            Assert.AreEqual(0, missed); Assert.AreEqual(0, ai); Assert.Greater(volleys, 40); Assert.Greater(kitchenBounce, 5); Assert.Less(jump, 0.2f); if (lv != Level.Pro) Assert.AreEqual(0, humanFaults); else if (rushNet) Assert.Greater(humanFaults, 0);
        }

        /// Trận bốn cao thủ phải mãn nhãn: pha bóng dài, nhiều smash, hai bên cân sức, trận vẫn kết thúc.
        [Test] public void MastersPutOnAShow()
        {
            var len = new List<int>(); int smash = 0, saved = 0, done = 0, w0 = 0; float secs = 0; var gate = new object();
            System.Threading.Tasks.Parallel.For(0, 24, seed =>
            {
                MatchSim m = null; bool sm = false; var sk = Enumerable.Range(0, 4).Select(i => Skill.Master(GameConfig.Roster[(seed + i * 3) % 8])).ToArray();
                m = new MatchSim(11, Level.Pro, false, seed, sk, true) { onEvent = e => { lock (gate) { if (e.kind == EvKind.Hit) { if (sm) saved++; sm = e.shot == Shot.Smash; if (sm) smash++; } if (e.kind == EvKind.Fault) { sm = false; len.Add(m.rules.hitCount); } } } };
                int i = 0; for (; i < 120 * 60 * 40 && m.phase != Phase.MatchOver; i++) m.Step(HumanInput.None); lock (gate) { if (m.phase == Phase.MatchOver) { done++; if (m.rules.Winner == 0) w0++; } secs += i / 120f; }
            });
            Debug.Log($"[STATS] masters {GameConfig.MasterEdge}/{GameConfig.MasterSloppy}: avgHits={len.Average():0.0} max={len.Max()} over10={len.Count(x => x >= 10) * 100 / len.Count}% smash/rally={smash / (float)len.Count:0.00} smashes returned={saved}/{smash} team1 wins={w0}/24 match={secs / 24 / 60:0.0}min done={done}");
            Assert.AreEqual(24, done); Assert.That(len.Average(), Is.InRange(9, 22)); Assert.Greater(smash / (float)len.Count, 0.8f); Assert.Greater(saved, smash * 0.35f); Assert.That(w0, Is.InRange(5, 19)); Assert.Less(secs / 24, 60 * 16);
        }

        /// Trận cao thủ: cú đỡ và cú nhẹ ở gần lưới phải đi sát mép lưới, không nâng bổng.
        [Test] public void MastersKeepNetPlayLow()
        {
            float p0 = GameConfig.NetPush, pop0 = GameConfig.NetPop, sh0 = GameConfig.NetShake; float share = 1, mid = 9;
            foreach (var (pop, shake, push) in new[] { (0f, 0f, 0f), (pop0, sh0, p0) })
            {
                GameConfig.NetPop = pop; GameConfig.NetShake = shake; GameConfig.NetPush = push; var h = new List<float>(); var len = new List<int>(); int smash = 0, netFault = 0; var gate = new object();
                System.Threading.Tasks.Parallel.For(0, 16, seed =>
                {
                    MatchSim m = null; var sk = Enumerable.Range(0, 4).Select(i => Skill.Master(GameConfig.Roster[(seed + i * 3) % 8])).ToArray();
                    m = new MatchSim(11, Level.Pro, false, 300 + seed, sk, true) { onEvent = e => { lock (gate) {
                        if (e.kind == EvKind.Fault) { len.Add(m.rules.hitCount); if (e.fault == Fault.Net) netFault++; }
                        if (e.kind != EvKind.Hit) return; if (e.shot == Shot.Smash) smash++;
                        if (m.rules.hitCount > 3 && Mathf.Abs(e.pos.z) < 3.4f && (e.shot == Shot.Soft || e.shot == Shot.Drive)) h.Add(BallPath.NetClearance(m.path[0].pos, m.path[0].vel)); } } };
                    for (int i = 0; i < 120 * 60 * 30 && m.phase != Phase.MatchOver; i++) m.Step(HumanInput.None);
                });
                h.Sort(); mid = h[h.Count / 2]; share = h.Count(x => x > 0.45f) / (float)h.Count;
                Debug.Log($"[STATS] net play pop={pop} shake={shake} push={push}: n={h.Count} mid={mid * 100:0}cm p80={h[h.Count * 8 / 10] * 100:0}cm p95={h[h.Count * 95 / 100] * 100:0}cm over45cm={share * 100:0}% avgHits={len.Average():0.0} smash/rally={smash / (float)len.Count:0.00} net faults={netFault * 100 / len.Count}%");
            }
            Assert.Less(mid, 0.25f); Assert.Less(share, 0.15f);
        }

        /// Bóng không vọt lên trời, đồng đội không chạy xuyên nhau, bóng ra ngoài kết thúc nhanh.
        [TestCase(Level.Easy)] [TestCase(Level.Normal)] [TestCase(Level.Pro)] public void NoMoonballsAndPartnersKeepApart(Level lv)
        {
            float top = 0, hit = 0, outWait = 0; int high = 0, hits = 0, bumps = 0, close = 0, steps = 0, outs = 0, rallies = 0; var was = new bool[2];
            for (int seed = 0; seed < 6; seed++)
            {
                MatchSim m = null; float t = 0, crossed = -1; bool lob = false;
                m = new MatchSim(11, lv, true, 700 + seed) { onEvent = e => {
                    if (e.kind == EvKind.Hit) { hits++; lob = e.shot == Shot.Lob; float a = m.path.Max(x => x.pos.y); top = Mathf.Max(top, a); if (a > (lob ? 6.2f : 4.3f)) high++; crossed = -1; }
                    if (e.kind == EvKind.Fault) { rallies++; if (e.fault == Fault.Out && crossed >= 0) { outs++; outWait += t - crossed; } } } };
                bool down = false;
                for (int i = 0; i < 120 * 60 * 8 && m.phase != Phase.MatchOver; i++)
                {
                    t += MatchSim.Dt; var inp = HumanInput.None; bool want = i % 90 < 60; if (want) { inp.held = i / 90 % 3 == 2 ? 1 : 0; inp.power = 0.6f; } else if (down) { inp.released = i / 90 % 3 == 2 ? 1 : 0; inp.power = 0.6f; } down = want; m.Step(inp);
                    if (m.phase == Phase.Rally && crossed < 0 && (Mathf.Abs(m.ballPos.x) > Court.HalfW + 0.4f || Mathf.Abs(m.ballPos.z) > Court.HalfL + 0.4f)) crossed = t;
                    if (m.phase == Phase.Rally || m.phase == Phase.ServePrep) for (int k = 0; k < 2; k++) { float d = (m.agents[k * 2].pos - m.agents[k * 2 + 1].pos).magnitude; steps++; if (d < 0.8f) close++; bool b = d < 0.72f; if (b && !was[k]) bumps++; was[k] = b; }
                }
            }
            Debug.Log($"[STATS] space {lv}: top={top:0.0}m high={high}/{hits} bumps={bumps} per {rallies} rallies close={100f * close / steps:0.00}% out-wait={outWait / Mathf.Max(1, outs):0.00}s n={outs}");
            Assert.AreEqual(0, high); Assert.Less(bumps, rallies * 0.06f);
        }
    }
}
