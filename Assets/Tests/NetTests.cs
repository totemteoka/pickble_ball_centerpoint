using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Pickle.Tests
{
    /// Hai máy đấu nhau qua đường truyền chậm, giật, và hai bên phải thấy cùng một trận.
    public class NetTests
    {
        /// Người chơi vuốt theo những gì hiện trên máy của mình.
        class Thumb
        {
            readonly System.Random r; readonly bool real; float wait, due = -1; int last = -1; public int balls, late; public Thumb(int seed, bool real = false) { r = new System.Random(seed); this.real = real; }
            public HumanInput Play(MatchSim s, float dt)
            {
                var i = HumanInput.None; wait -= dt; if (s.phase == Phase.PointOver) last = -1; bool serve = s.HumanServing && s.Server.id == 0 && s.phaseTime > 1.2f; if (wait > 0 || !(serve || s.phase == Phase.Rally && s.responder == 0 && s.rules.lastTeam == 1 && s.rules.hitCount != last)) return i;
                if (real && !serve) { if (due < 0) { balls++; double g = 0; for (int k = 0; k < 6; k++) g += r.NextDouble(); due = 0.42f + 0.13f * (float)(g - 3); } if ((due -= dt) > 0) return i; }
                due = -1; if (!serve) last = s.rules.hitCount; wait = 0.5f; var w = Swipe.Read(new Vector2((float)r.NextDouble() * 0.5f - 0.25f, 0.28f), s.SmashChance); i.released = w.btn; i.power = w.power; i.aim = w.Aim(s.agents[0].pos.x, serve); i.keep = 1.25f; return i;
            }
        }
        class Line { readonly Queue<(float, byte[])> q = new Queue<(float, byte[])>(); readonly System.Random r; readonly float lag, shake; float free; public Line(int seed, float lag, float shake) { r = new System.Random(seed); this.lag = lag; this.shake = shake; } public void Send(float t, byte[] b) { free = Mathf.Max(free, t + lag + (float)(r.NextDouble() * r.NextDouble()) * shake); q.Enqueue((free, b)); } public bool Get(float t, out byte[] b) { b = null; if (q.Count == 0 || q.Peek().Item1 > t) return false; b = q.Dequeue().Item2; return true; } }
        class Duo { public readonly List<float> speeds0 = new List<float>(), speeds2 = new List<float>(); public Thumb a, b; public MatchSim host, guest; public int hits0, hits2, seen0, seen2, over, points, hostPoints, guestPoints, bytes, frames; public float worst, time, delay, rally, played, slowest = 1, crawl, wait, jerk; public int serves, seenBots, wrong; public readonly int[] bots = new int[2]; public bool same = true; }

        static Duo Run(int seed, float lag, float shake, int target = 7, bool real = false, int kind = 0)
        {
            MatchSim New() { var m = new MatchSim(target, Level.Normal, true, seed, null, false, kind == 0) { autoRun = true }; m.AddSecond(Wire.GuestSeat(kind)); return m; } int pal = Wire.GuestSeat(kind);
            var d = new Duo { host = New(), guest = New() }; Line down = new Line(seed, lag, shake), up = new Line(seed + 1, lag, shake); var film = new Playback(); film.Begin(0); var evs = new List<SimEvent>(); Thumb a = new Thumb(seed, real), b = new Thumb(seed + 7, real); d.a = a; d.b = b; var foe = HumanInput.None; var queue = new Queue<(HumanInput, float)>(); float acc = 0, sent = 0; var pace = new Pacer(); const float dt = 1 / 60f; Vector3 ball = default; bool first = true, flying = false; float pressed = -1, turn = -1;
            d.host.onEvent = e => { evs.Add(e); if (e.kind == EvKind.Hit) { d.speeds0.Add(d.host.ballVel.magnitude); if (e.agent == 0) d.hits0++; else if (e.agent == pal) d.hits2++; else d.bots[e.agent / 2]++; } };
            float end = -1; for (float t = 0; t < 1500 && (end < 0 || t < end + 2); t += dt)
            {
                var i0 = a.Play(d.host, dt); while (up.Get(t, out var p)) { queue.Enqueue((Wire.ReadInput(p, out float seen, kind), seen)); pace.Heard(t, seen); } void Send() { sent = t; var f = Wire.PackFrame(d.host, t, evs, false, false, pace.rate, pace.lag); d.bytes += f.Length; d.frames++; down.Send(t, f); evs.Clear(); } float rt = pace.Next(d.host, t, dt); acc += dt * rt; if (d.host.phase == Phase.Rally) { d.rally += dt; d.played += dt * rt; d.slowest = Mathf.Min(d.slowest, rt); if (rt < 0.5f) d.crawl += dt; }
                while (acc >= MatchSim.Dt) { acc -= MatchSim.Dt; if (queue.Count > 0) { float shown; (foe, shown) = queue.Dequeue(); pace.Gate(ref foe, shown); } pace.Free(ref foe); d.host.Step(i0, foe); i0.released = foe.released = -1; if (evs.Count > 0) Send(); } if (t - sent > 0.031f) Send();
                while (down.Get(t, out var q)) film.Add(Wire.ReadFrame(q), t);
                bool cut = false; film.Run(d.guest, t, dt, e => { if (e.kind == EvKind.Hit) { cut = true; d.speeds2.Add(d.guest.ballVel.magnitude); if (e.agent == 0) d.seen0++; else if (e.agent == pal) d.seen2++; else d.seenBots++; } if (e.kind == EvKind.Result) { d.points++; cut = true; } if (e.kind == EvKind.MatchOver) { d.over++; end = t; if (e.team != (kind == Wire.Mates ? d.host.rules.Winner : 1 - d.host.rules.Winner)) d.same = false; } });
                if (!first && !cut && flying && d.guest.phase == Phase.Rally) d.worst = Mathf.Max(d.worst, (d.guest.ballPos - ball).magnitude / dt); flying = d.guest.phase == Phase.Rally; ball = d.guest.ballPos; first = false;
                bool mine = d.guest.phase == Phase.ServePrep && d.guest.Server.id == 0; var me = d.guest.agents[0]; if (!mine) pressed = turn = -1; else if (!me.swinging && me.settled <= 0) { if (pressed >= 0) pressed = t; }   // còn đang đi về chỗ giao thì chưa vung được
                else if (me.swinging) { if (pressed >= 0) { d.wait = Mathf.Max(d.wait, t - pressed); d.serves++; pressed = -1; } float u = me.swingTime / (me.swingTime + me.contactIn); if (turn >= 0) d.jerk = Mathf.Max(d.jerk, Mathf.Abs(u - turn)); turn = u; }
                var i2 = b.Play(d.guest, dt); if (d.guest.phase == Phase.ServePrep && d.host.phase == Phase.ServePrep && d.host.phaseTime > 0.8f && d.host.phaseTime < 1.1f && (Wire.Seat(kind, d.host.Server.id) != d.guest.Server.id || d.host.rules.ServeFromRight != d.guest.rules.ServeFromRight || d.host.rules.serverNumber != d.guest.rules.serverNumber)) d.wrong++; if (mine && i2.released >= 0) pressed = t; d.guest.Press(i2); d.guest.PressTick(dt); up.Send(t, Wire.PackInput(i2, film.at)); d.time = t; d.delay = film.delay;
            }
            return d;
        }

        /// Khách rớt mạng: máy đánh thay, quay lại thì khách điều khiển tiếp, trận vẫn tới hồi kết.
        [Test] public void AnAiFillsInAndHandsTheSeatBack([Values(0, 1, 2)] int kind)
        {
            int seat = Wire.GuestSeat(kind); var m = new MatchSim(7, Level.Normal, true, 4, null, false, kind == 0) { autoRun = true }; m.AddSecond(seat); var me = new Thumb(2); int fill = 0, back = 0; m.onEvent = e => { if (e.kind == EvKind.Hit && e.agent == seat) { if (m.Filled) fill++; else back++; } };
            float v = m.agents[seat].maxSpeed; m.StandIn(true); Assert.IsTrue(m.Filled); int i = 0; for (; i < 120 * 60 * 8 && m.rules.score[0] + m.rules.score[1] < 4; i++) m.Step(me.Play(m, MatchSim.Dt)); Assert.Greater(fill, 3, "máy phải thật sự đánh thay"); Assert.AreEqual(0, back); int a = m.rules.score[0], b = m.rules.score[1];
            while (!m.CanHandBack) m.Step(me.Play(m, MatchSim.Dt)); m.StandIn(false); Assert.IsFalse(m.Filled); Assert.AreEqual(v, m.agents[seat].maxSpeed, 0.001f); Assert.That(m.rules.score[0] >= a && m.rules.score[1] >= b);
            m.StandIn(true); for (i = 0; i < 120 * 60 * 20 && m.phase != Phase.MatchOver; i++) m.Step(me.Play(m, MatchSim.Dt)); Assert.AreEqual(Phase.MatchOver, m.phase); Assert.GreaterOrEqual(m.rules.Winner, 0);
        }
        /// Chủ phòng biến mất giữa trận: khách tính tiếp đúng tỉ số và người giao, chủ phòng quay lại xem hình của khách thì thấy cùng một trận.
        [Test] public void TheGuestTakesOverWhenTheHostVanishes([Values(0, 1, 2)] int kind)
        {
            MatchSim New() { var m = new MatchSim(7, Level.Normal, true, 9, null, false, kind == 0) { autoRun = true }; m.AddSecond(Wire.GuestSeat(kind)); return m; }
            for (int stop = 900; stop < 6000; stop += 730)
            {
                var host = New(); var guest = New(); var film = new Playback(); film.Begin(0); var ev = new List<SimEvent>(); host.onEvent = ev.Add; Thumb a = new Thumb(1), b = new Thumb(5); float t = 0; for (int i = 0; i < stop; i++) { t = i * MatchSim.Dt; host.Step(a.Play(host, MatchSim.Dt), b.Play(host, MatchSim.Dt)); if (i % 4 == 0 || ev.Count > 0) { film.Add(Wire.ReadFrame(Wire.PackFrame(host, t, ev, false, false)), t); ev.Clear(); } film.Run(guest, t, MatchSim.Dt, _ => { }); } if (guest.phase == Phase.MatchOver) break;
                int mine = guest.rules.score[0], his = guest.rules.score[1], serving = guest.rules.servingTeam, server = guest.rules.server; guest.Inherit(); guest.StandIn(true); Assert.IsFalse(guest.puppet); Assert.AreEqual(mine, guest.rules.score[0]); Assert.AreEqual(his, guest.rules.score[1]); if (guest.rules.Winner < 0) { Assert.AreEqual(serving, guest.rules.servingTeam); Assert.AreEqual(server, guest.rules.server); }
                var late = new Playback(); late.Begin(t); var ev2 = new List<SimEvent>(); guest.onEvent = ev2.Add; int n = 0; for (; n < 120 * 60 * 20 && host.phase != Phase.MatchOver; n++) { float u = t + n * MatchSim.Dt; guest.Step(b.Play(guest, MatchSim.Dt)); if (n % 4 == 0 || ev2.Count > 0) { late.Add(Wire.ReadFrame(Wire.PackFrame(guest, u, ev2, false, false)), u); ev2.Clear(); } late.Run(host, u, MatchSim.Dt, _ => { }); }
                Assert.AreEqual(Phase.MatchOver, guest.phase, "trận phải kết thúc"); bool mates = kind == Wire.Mates; for (int k = 0; k < 2; k++) Assert.AreEqual(guest.rules.score[k], host.rules.score[mates ? k : 1 - k]);
            }
        }
        [Test] public void AFrameReadsBackAsTheOtherSideSeesIt()
        {
            var m = new MatchSim(11, Level.Normal, true, 5, null, false, true); m.AddSecond(2); var ev = new List<SimEvent>(); m.onEvent = ev.Add; var a = new Thumb(1); for (int i = 0; i < 1200 || m.phase != Phase.Rally; i++) { ev.Clear(); m.Step(a.Play(m, MatchSim.Dt)); if (i > 20000) break; }
            var f = Wire.ReadFrame(Wire.PackFrame(m, 3.5f, ev, true, false)); Assert.AreEqual(3.5f, f.t); Assert.That((f.ball - new Vector3(-m.ballPos.x, m.ballPos.y, -m.ballPos.z)).magnitude, Is.LessThan(0.002f)); Assert.That((f.who[0].pos + m.agents[2].pos).magnitude, Is.LessThan(0.002f)); Assert.That((f.who[2].pos + m.agents[0].pos).magnitude, Is.LessThan(0.002f));
            Assert.AreEqual(1 - m.rules.servingTeam, f.serving); Assert.IsTrue(f.who[2].holding); Assert.IsFalse(f.who[0].holding); Assert.AreEqual(m.rules.hitCount, f.hits); Assert.AreEqual(m.responder < 0 ? -1 : m.responder ^ 2, f.responder);
            var x = Wire.ReadInput(Wire.PackInput(new HumanInput { held = 1, released = -1, power = 0.5f, aim = new Vector2(0.4f, 0.7f), steer = new Vector2(-0.2f, 0), move = new Vector2(1, 0.5f) })); Assert.AreEqual(1, x.held); Assert.AreEqual(-1, x.released); Assert.That((x.aim - new Vector2(-0.4f, 0.7f)).magnitude, Is.LessThan(0.002f)); Assert.That((x.move - new Vector2(-1, -0.5f)).magnitude, Is.LessThan(0.002f));
        }
        [Test] public void CardsFromStrangersAreAlwaysWearable()
        {
            var c = new NetCard { who = 8, wear = new[] { 23, -1, 15, 7, 0, 3 } }; c.me.v[0] = 1; c.me.v[1] = 5; var s = Wire.ReadStart(Wire.PackStart(new NetStart { epoch = 300, serial = 3, kind = 2, bots = new[] { 5, 3 }, court = 2, time = 1, target = 15, card = c })); Assert.AreEqual(300, s.epoch); Assert.AreEqual(3, s.serial); Assert.AreEqual(2, s.court); Assert.AreEqual(2, s.kind); CollectionAssert.AreEqual(new[] { 5, 3 }, s.bots); Assert.AreEqual(15, s.target); CollectionAssert.AreEqual(c.wear, s.card.wear); CollectionAssert.AreEqual(c.me.v, s.card.me.v); Assert.AreEqual(8, s.card.who);
            var rng = new System.Random(4); for (int i = 0; i < 300; i++) { var b = new byte[16]; rng.NextBytes(b); b[0] = Wire.Hello; var k = Wire.ReadHello(b); Assert.That(k.who, Is.InRange(0, Persona.Id)); for (int j = 0; j < Persona.Fields; j++) Assert.That(k.me.v[j], Is.InRange(0, k.me.Options(j) - 1)); foreach (var w in k.wear) Assert.That(w, Is.InRange(-1, 23)); }
        }
        [Test] public void BothPhonesSeeTheSameMatchOnASlowLine()
        {
            foreach (var (lag, shake) in new[] { (0.02f, 0.01f), (0.075f, 0.05f), (0.16f, 0.15f) }) for (int s = 1; s <= 2; s++)
            {
                var d = Run(s, lag, shake); string n = $"trễ {lag * 2000:0} ms, giật {shake * 1000:0} ms"; Assert.AreEqual(1, d.over, n); Assert.IsTrue(d.same, n); Assert.AreEqual(d.hits0, d.seen2, n); Assert.AreEqual(d.hits2, d.seen0, n); Assert.AreEqual(d.host.rules.score[0], d.guest.rules.score[1], n); Assert.AreEqual(d.host.rules.score[1], d.guest.rules.score[0], n); Assert.Greater(d.seen0, 8, n); for (int i = 0; i < d.speeds0.Count; i++) Assert.AreEqual(d.speeds0[i], d.speeds2[i], 0.1f, n + ": tốc độ cú đánh"); Assert.Less(d.worst, 45, n + ": bóng không được nhảy cóc");
                Debug.Log($"#M {n}: {d.time:0} giây, {d.hits0 + d.hits2} cú, lùi hình {d.delay * 1000:0} ms, bóng nhanh nhất {d.worst:0} m/s, {d.bytes / d.time / 1024:0.0} KB/giây, {d.frames / d.time:0} gói/giây, {d.bytes / d.frames} byte/gói");
            }
        }
        /// Đánh đôi: cả bốn người, người giao, ô giao và tỉ số phải giống nhau trên hai máy, dù khác đội hay cùng đội.
        [Test] public void DoublesLookTheSameOnBothPhones()
        {
            foreach (int kind in new[] { Wire.Rivals, Wire.Mates }) foreach (var (lag, shake) in new[] { (0.02f, 0.01f), (0.14f, 0.08f), (0.28f, 0.1f) })
            {
                var d = Run(3, lag, shake, 7, false, kind); string n = $"kiểu {kind}, trễ {lag * 2000:0} ms"; bool mates = kind == Wire.Mates; Assert.AreEqual(1, d.over, n); Assert.IsTrue(d.same, n); Assert.AreEqual(0, d.wrong, n + ": người giao và ô giao"); Assert.AreEqual(d.hits0, d.seen2, n); Assert.AreEqual(d.hits2, d.seen0, n); Assert.AreEqual(d.bots[0] + d.bots[1], d.seenBots, n); for (int t = 0; t < 2; t++) Assert.AreEqual(d.host.rules.score[t], d.guest.rules.score[mates ? t : 1 - t], n); Assert.Less(d.worst, 45, n); Assert.Greater(d.hits2, 5, n); Assert.Greater(d.bots[0] + d.bots[1], 5, n);
                for (int i = 0; i < 4; i++) { var a = d.host.agents[i].pos; var b = d.guest.agents[Wire.Seat(kind, i)].pos; Assert.That(((mates ? a : -a) - b).magnitude, Is.LessThan(0.6f), n + ": chỗ đứng người " + i); }
                Debug.Log($"#M {n}: {d.time:0} giây, cú người {d.hits0}/{d.hits2}, cú máy {d.bots[0]}/{d.bots[1]}, {d.bytes / d.time / 1024:0.0} KB/giây, nhịp {100 * d.played / d.rally:0}%");
            }
        }
        /// Đánh đôi khác đội với phản xạ như người thật: người vào phòng vẫn được đỡ bóng của mình, không bị đồng đội máy giành, và hai đội ngang nhau.
        [Test] public void DoublesAreFairFarApart()
        {
            int all0 = 0, all2 = 0; foreach (var lag in new[] { 0.02f, 0.14f, 0.28f })
            {
                int p0 = 0, p2 = 0, h0 = 0, h2 = 0, b0 = 0, b2 = 0, m0 = 0, m2 = 0, win = 0; float ra = 0, pl = 0, sl = 1, time = 0; for (int s = 300; s < 312; s++) { var d = Run(s, lag, 0.05f, 7, true, Wire.Rivals); p0 += d.host.rules.score[0]; p2 += d.host.rules.score[1]; h0 += d.hits0; h2 += d.hits2; b0 += d.a.balls; b2 += d.b.balls; m0 += d.bots[0]; m2 += d.bots[1]; ra += d.rally; pl += d.played; sl = Mathf.Min(sl, d.slowest); time += d.time; if (d.host.rules.Winner == 0) win++; }
                Debug.Log($"#M đánh đôi, hai máy cách nhau {lag * 2000:0} ms: điểm {p0}–{p2}, thắng {win}/12, chủ phòng đánh {h0}/{b0}, khách {h2}/{b2}, máy {m0}–{m2}, {time / 12:0} giây một trận, nhịp {100 * pl / ra:0}%, chậm nhất {100 * sl:0}%");
                all0 += p0; all2 += p2; Assert.That(h2 / (float)b2 / (h0 / (float)b0), Is.InRange(0.88f, 1.14f), "khách phải được đánh bóng của mình như chủ phòng"); Assert.Greater(sl, 0.44f);
            }
            Assert.That(all0 / (float)(all0 + all2), Is.InRange(0.42f, 0.58f), "hai đội phải ngang nhau");
        }
        /// Đánh đôi cùng đội: hai bạn được đánh số bóng xấp xỉ nhau, không ai đứng nhìn.
        [Test] public void TeamMatesShareTheBall()
        {
            foreach (var lag in new[] { 0.02f, 0.14f }) { int h0 = 0, h2 = 0, b0 = 0, b2 = 0, win = 0; for (int s = 400; s < 412; s++) { var d = Run(s, lag, 0.05f, 7, true, Wire.Mates); h0 += d.hits0; h2 += d.hits2; b0 += d.a.balls; b2 += d.b.balls; if (d.host.rules.Winner == 0) win++; }
                Debug.Log($"#M cùng đội, cách nhau {lag * 2000:0} ms: thắng {win}/12, chủ phòng {h0}/{b0}, khách {h2}/{b2}"); Assert.That(h2 / (float)(h0 + h2), Is.InRange(0.38f, 0.62f)); Assert.Greater(h2 / (float)b2, 0.85f); }
        }
        /// Phản xạ như người thật, qua đường truyền từ gần tới rất xa: người vào phòng vẫn phải đỡ được bóng như người mở phòng.
        [Test] public void RealReactionsWorkOnBothSides()
        {
            int all0 = 0, all2 = 0;
            foreach (var (lag, shake) in new[] { (0.02f, 0.01f), (0.06f, 0.03f), (0.14f, 0.05f), (0.28f, 0.06f) })
            {
                int p0 = 0, p2 = 0, h0 = 0, h2 = 0, b0 = 0, b2 = 0, win = 0; float time = 0, ra = 0, pl = 0, cr = 0, sl = 1; for (int s = 200; s < 212; s++) { var d = Run(s, lag, shake, 7, true); p0 += d.host.rules.score[0]; p2 += d.host.rules.score[1]; h0 += d.hits0; h2 += d.hits2; b0 += d.a.balls; b2 += d.b.balls; time += d.time; ra += d.rally; pl += d.played; cr += d.crawl; sl = Mathf.Min(sl, d.slowest); if (d.host.rules.Winner == 0) win++; }
                Debug.Log($"#M phản xạ thật, hai máy cách nhau {lag * 2000:0} ms: điểm {p0}–{p2}, thắng {win}/12, chủ phòng trả {100f * h0 / b0:0}% bóng, khách trả {100f * h2 / b2:0}%, {time / 12:0} giây một trận, nhịp bóng trung bình {100 * pl / ra:0}%, chậm nhất {100 * sl:0}%, lúc chậm quá nửa {100 * cr / ra:0.0}% thời gian");
                all0 += p0; all2 += p2; Assert.Greater(h2 / (float)b2, 0.93f, "khách phải đỡ được bóng dù ở xa"); Assert.Greater(h0 / (float)b0, 0.93f); Assert.Greater(sl, 0.44f, "bóng không được chậm tới mức đứng lại"); if (lag < 0.1f) Assert.Greater(pl / ra, 0.94f, "gần nhau thì không được chậm");
            }
            Assert.That(all0 / (float)(all0 + all2), Is.InRange(0.43f, 0.57f), "người mở phòng và người vào phòng phải ngang nhau");
        }
        /// Khách vuốt giao bóng thì nhân vật vung ngay, và lúc tin từ máy bên kia về thì động tác chạy tiếp chứ không giật.
        [Test] public void TheGuestsServeStartsAtOnce()
        {
            foreach (var lag in new[] { 0.02f, 0.14f, 0.28f }) { int n = 0; for (int s = 1; s <= 3; s++) { var d = Run(s, lag, 0.05f); n += d.serves; Assert.Less(d.wait, 0.05f, "vuốt xong phải vung ngay"); Assert.Less(d.jerk, 0.12f, "động tác không được giật"); Debug.Log($"#M giao bóng, cách nhau {lag * 2000:0} ms: {d.serves} quả, chờ lâu nhất {d.wait * 1000:0} ms, giật nhiều nhất {d.jerk:0.00}"); } Assert.Greater(n, 6); }
        }
        /// Người mở phòng không được lợi hơn người vào phòng.
        [Test] public void TheGuestIsNotAtADisadvantage()
        {
            int host = 0, all = 0, h0 = 0, h2 = 0, p0 = 0, p2 = 0; for (int s = 100; s < 148; s++) { var d = Run(s, 0.07f, 0.06f); all++; if (d.host.rules.Winner == 0) host++; h0 += d.hits0; h2 += d.hits2; p0 += d.host.rules.score[0]; p2 += d.host.rules.score[1]; }
            Debug.Log($"#M công bằng: người mở phòng thắng {host}/{all}, điểm {p0}–{p2}, cú {h0}–{h2}"); Assert.That(host, Is.InRange(all * 0.27f, all * 0.73f)); Assert.That(p0 / (float)p2, Is.InRange(0.75f, 1.34f));
        }
    }
}
