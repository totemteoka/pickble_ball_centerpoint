using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Pickle
{
    /// Người chơi bên kia: ai, mặc gì. Chỉ là số thứ tự trong game, không có tên thật hay chữ tự gõ.
    public class NetCard
    {
        public int who; public Persona me = new Persona(); public int[] wear = Enumerable.Repeat(-1, 6).ToArray();
        public void Write(BinaryWriter w) { w.Write((byte)who); foreach (var v in me.v) w.Write((byte)v); foreach (var v in wear) w.Write((sbyte)v); }
        static readonly int[] Kinds = { 24, 16, 16, 8, 8, 8 };   // số món của từng loại đồ trong Wardrobe
        /// Số lạ từ máy khác gửi sang thì đưa về giá trị hợp lệ.
        public static NetCard Read(BinaryReader r)
        {
            var c = new NetCard { who = Math.Min((int)r.ReadByte(), Persona.Id) }; var a = new int[1 + Persona.Fields]; a[0] = 1; for (int i = 0; i < Persona.Fields; i++) a[1 + i] = r.ReadByte(); c.me = Persona.Load(a);
            for (int i = 0; i < 6; i++) { int v = r.ReadSByte(); c.wear[i] = v >= 0 && v < Kinds[i] ? v : -1; } return c;
        }
    }
    /// Lời mời vào trận: trận thứ mấy trong phòng, sân nào, đánh tới bao nhiêu điểm.
    public class NetStart { public int serial, court, time, target; public NetCard card = new NetCard(); }

    public class NetAgent { public Vector2 pos, vel, home; public Vector3 at; public float contactIn, swingTime, recover, down, settled, hitIn; public Shot shot; public ServeStyle style; public bool swinging, backhand, dive, volley, outside, momentum, smash, holding; }
    /// Ảnh chụp trận đấu tại một thời điểm, đã xoay về phía người xem: người xem luôn là người số 0.
    public class NetFrame
    {
        public float t, phaseTime, pause; public Phase phase; public Vector3 ball, ballVel, landing, aim; public bool inHand, hasLanding, landingIn, beaten, aiming; public int responder, serving, hits, last, bounces, longest;
        public readonly int[] score = new int[2]; public readonly NetAgent[] who = { new NetAgent(), new NetAgent() }; public readonly List<SimEvent> events = new List<SimEvent>();
    }

    /// Gói tin giữa hai máy. Máy chủ trận tính hết, gửi ảnh chụp; máy khách gửi nút bấm và vẽ lại.
    public static class Wire
    {
        /// Đổi cách gói tin thì tăng số này: hai bản khác số không vào chung phòng.
        public const int Version = 1;
        public const byte Frame = 1, Input = 2, Hello = 3, Start = 4, Again = 5, Emote = 6;
        static void S(BinaryWriter w, float v) => w.Write((short)Mathf.Clamp(Mathf.RoundToInt(v * 1000), -32767, 32767)); static float S(BinaryReader r) => r.ReadInt16() * 0.001f;
        static void V(BinaryWriter w, Vector2 v) { S(w, v.x); S(w, v.y); } static void V(BinaryWriter w, Vector3 v) { S(w, v.x); S(w, v.y); S(w, v.z); }
        // bóng đập nhanh hơn 32 m/s, quá mức S ghi được, nên vận tốc bóng gửi đi nhân 0,4
        // phía bên kia lưới nhìn lại: xoay nửa vòng quanh giữa sân
        static Vector2 F2(BinaryReader r) => new Vector2(-S(r), -S(r)); static Vector3 F3(BinaryReader r) => new Vector3(-S(r), S(r), -S(r));
        static int Seat(int i) => i < 0 ? i : i ^ 2; static int Team(int t) => t < 0 ? t : 1 - t;
        public static byte[] Pack(byte kind, Action<BinaryWriter> body = null) { var m = new MemoryStream(160); var w = new BinaryWriter(m); w.Write(kind); body?.Invoke(w); w.Flush(); return m.ToArray(); }
        public static BinaryReader Open(byte[] b) { var r = new BinaryReader(new MemoryStream(b)); r.ReadByte(); return r; }

        public static byte[] PackFrame(MatchSim s, float t, List<SimEvent> ev, bool hold0, bool hold2) => Pack(Frame, w =>
        {
            w.Write(t); w.Write((byte)s.phase); w.Write(s.phaseTime); S(w, s.pointPause); V(w, s.ballPos); V(w, s.ballVel * 0.4f); V(w, s.landing); V(w, s.AimTarget2);
            w.Write((byte)((s.ballInHand ? 1 : 0) | (s.hasLanding ? 2 : 0) | (s.landingIn ? 4 : 0) | (s.beaten ? 8 : 0) | (s.Aiming2 ? 16 : 0))); w.Write((sbyte)s.responder); var u = s.rules; w.Write((byte)u.servingTeam); w.Write((ushort)u.hitCount); w.Write((sbyte)u.lastTeam); w.Write((byte)Mathf.Min(u.bounces, 200)); w.Write((ushort)s.longestRally); w.Write((byte)u.score[0]); w.Write((byte)u.score[1]);
            for (int i = 0; i < 4; i += 2)
            {
                var a = s.agents[i]; V(w, a.pos); V(w, a.vel); V(w, a.home); V(w, a.contactPos); S(w, a.contactIn); S(w, a.swingTime); S(w, a.recover); S(w, a.down); S(w, a.settled); S(w, s.HitIn(i)); w.Write((byte)a.shot); w.Write((byte)a.serveStyle);
                w.Write((byte)((a.swinging ? 1 : 0) | (a.backhand ? 2 : 0) | (a.dive ? 4 : 0) | (a.volley ? 8 : 0) | (a.outFor > 0 ? 16 : 0) | (a.momentum > 0 ? 32 : 0) | (s.SmashFor(i) ? 64 : 0) | ((i == 0 ? hold0 : hold2) ? 128 : 0)));
            }
            w.Write((byte)ev.Count); foreach (var e in ev) { w.Write((byte)e.kind); w.Write((sbyte)e.agent); w.Write((sbyte)e.team); w.Write((byte)e.shot); w.Write((byte)e.fault); w.Write((byte)e.result); V(w, e.pos); S(w, e.strength); }
        });
        public static NetFrame ReadFrame(byte[] b)
        {
            var r = Open(b); var f = new NetFrame { t = r.ReadSingle(), phase = (Phase)Mathf.Min(r.ReadByte(), 3), phaseTime = r.ReadSingle(), pause = S(r), ball = F3(r), ballVel = F3(r) * 2.5f, landing = F3(r), aim = F3(r) };
            int g = r.ReadByte(); f.inHand = (g & 1) != 0; f.hasLanding = (g & 2) != 0; f.landingIn = (g & 4) != 0; f.beaten = (g & 8) != 0; f.aiming = (g & 16) != 0; f.responder = Seat(r.ReadSByte()); if (f.responder != 0 && f.responder != 2) f.responder = -1;
            f.serving = Team(r.ReadByte() & 1); f.hits = r.ReadUInt16(); f.last = Team(Mathf.Clamp(r.ReadSByte(), -1, 1)); f.bounces = r.ReadByte(); f.longest = r.ReadUInt16(); f.score[1] = r.ReadByte(); f.score[0] = r.ReadByte();
            for (int i = 1; i >= 0; i--)
            {
                var a = f.who[i]; a.pos = F2(r); a.vel = F2(r); a.home = F2(r); a.at = F3(r); a.contactIn = S(r); a.swingTime = S(r); a.recover = S(r); a.down = S(r); a.settled = S(r); a.hitIn = S(r); a.shot = (Shot)Mathf.Min(r.ReadByte(), 4); a.style = (ServeStyle)Mathf.Min(r.ReadByte(), 3);
                int h = r.ReadByte(); a.swinging = (h & 1) != 0; a.backhand = (h & 2) != 0; a.dive = (h & 4) != 0; a.volley = (h & 8) != 0; a.outside = (h & 16) != 0; a.momentum = (h & 32) != 0; a.smash = (h & 64) != 0; a.holding = (h & 128) != 0;
            }
            int n = r.ReadByte(); for (int i = 0; i < n; i++) { var e = new SimEvent { kind = (EvKind)Mathf.Min(r.ReadByte(), 11), agent = r.ReadSByte(), team = Team(r.ReadSByte() & 1), shot = (Shot)Mathf.Min(r.ReadByte(), 4), fault = (Fault)Mathf.Min(r.ReadByte(), 7), result = (RallyResult)Mathf.Min(r.ReadByte(), 2), pos = F3(r), strength = S(r) }; e.agent = e.kind == EvKind.Result ? Team(e.agent & 1) : e.agent < 0 ? -1 : (e.agent & 2) ^ 2; f.events.Add(e); }
            return f;
        }

        /// Nút bấm của máy khách; hướng ngang đổi bên, độ sâu giữ nguyên.
        public static byte[] PackInput(HumanInput i) => Pack(Input, w => { w.Write((sbyte)i.held); w.Write((sbyte)i.released); S(w, i.power); S(w, i.keep); V(w, i.move); V(w, i.aim); V(w, i.steer); });
        public static HumanInput ReadInput(byte[] b)
        {
            var r = Open(b); int B() => Mathf.Clamp(r.ReadSByte(), -1, 2); var i = new HumanInput { held = B(), released = B(), power = Mathf.Clamp01(S(r)), keep = Mathf.Clamp(S(r), 0, 1.25f), move = F2(r) }; Vector2 A() { var v = new Vector2(-S(r), S(r)); return new Vector2(Mathf.Clamp(v.x, -1, 1), Mathf.Clamp(v.y, -1, 1)); } i.aim = A(); i.steer = A(); return i;
        }
        public static byte[] PackHello(NetCard c) => Pack(Hello, c.Write); public static NetCard ReadHello(byte[] b) => NetCard.Read(Open(b));
        public static byte[] PackStart(NetStart s) => Pack(Start, w => { w.Write((byte)s.serial); w.Write((byte)s.court); w.Write((byte)s.time); w.Write((byte)s.target); s.card.Write(w); });
        public static NetStart ReadStart(byte[] b) { var r = Open(b); return new NetStart { serial = r.ReadByte(), court = r.ReadByte() & 3, time = Mathf.Min(r.ReadByte(), 2), target = Mathf.Clamp(r.ReadByte(), 3, 21), card = NetCard.Read(r) }; }
    }

    /// Phát lại các ảnh chụp cho mượt: chậm hơn thực tế một chút, đường truyền càng giật thì lùi càng xa.
    public class Playback
    {
        readonly List<NetFrame> q = new List<NetFrame>(); readonly Queue<(float now, float off)> seen = new Queue<(float, float)>(); NetFrame cur; bool on, over; float heard = -1, began = -1; public float at, delay = 0.1f;
        /// Đã bao lâu không nhận được gì.
        public float Silent(float now) => now - Mathf.Max(heard, began);
        public void Begin(float now) => began = now;
        public void Add(NetFrame f, float now) { if (now - heard > 0.7f) seen.Clear(); heard = now; seen.Enqueue((now, now - f.t)); while (seen.Count > 2 && now - seen.Peek().now > 3) seen.Dequeue(); q.Add(f); }
        public void Run(MatchSim sim, float now, float dt, Action<SimEvent> fire)
        {
            if (cur == null && q.Count == 0) return; float lo = float.MaxValue, hi = float.MinValue; foreach (var s in seen) { lo = Mathf.Min(lo, s.off); hi = Mathf.Max(hi, s.off); }
            float need = Mathf.Clamp(hi - lo + 0.035f, 0.06f, 0.35f); delay = Mathf.MoveTowards(delay, need, dt * (need > delay ? 0.5f : 0.04f)); float want = now - lo - delay;
            if (!on || Mathf.Abs(want - at) > 0.6f) { on = true; at = want; } else at += dt * Mathf.Clamp(1 + (want - at) * 2.5f, 0.75f, 1.3f);
            while (q.Count > 0 && q[0].t <= at)
            {
                cur = q[0]; q.RemoveAt(0); sim.Take(cur); bool late = at - cur.t > 0.5f;   // vừa quay lại game: chỉ báo điểm, không dồn mọi tiếng động một lúc
                foreach (var e in cur.events) { if (e.kind == EvKind.MatchOver) { if (over) continue; over = true; } if (!late || e.kind == EvKind.Fault || e.kind == EvKind.Result || e.kind == EvKind.MatchOver) fire(e); }
                if (cur.phase == Phase.MatchOver && !over) { over = true; fire(new SimEvent { kind = EvKind.MatchOver, team = Mathf.Max(0, sim.rules.Winner) }); }   // gói báo hết trận bị rơi lúc mất mạng
            }
            if (cur == null) return; if (q.Count == 0) at = Mathf.Min(at, cur.t + 0.12f); sim.Show(cur, q.Count > 0 ? q[0] : null, at);
        }
    }

    public partial class MatchSim
    {
        /// Trận này do máy bên kia tính, ở đây chỉ chép lại để vẽ.
        public bool puppet; readonly float[] wireHit = { 9, 9, 9, 9 }; readonly bool[] wireSmash = new bool[4]; public readonly bool[] wireHold = new bool[4]; float flewAt;
        /// Nhận những thứ đổi đột ngột: pha, điểm, ai đang vung.
        public void Take(NetFrame f)
        {
            puppet = true; ballPos = f.ball; ballVel = f.ballVel; phase = f.phase; pointPause = f.pause; ballInHand = f.inHand; hasLanding = f.hasLanding; landing = f.landing; landingIn = f.landingIn; beaten = f.beaten; responder = f.responder; longestRally = f.longest; pads[0].shown = f.aiming; pads[0].target = f.aim;
            rules.score[0] = f.score[0]; rules.score[1] = f.score[1]; rules.servingTeam = f.serving; rules.server = 0; rules.serverNumber = 1; rules.hitCount = f.hits; rules.lastTeam = f.last; rules.bounces = f.bounces;
            for (int i = 0; i < 2; i++)
            {
                var a = agents[i * 2]; var w = f.who[i]; a.swinging = w.swinging; a.shot = w.shot; a.backhand = w.backhand; a.dive = w.dive; a.volley = w.volley; a.outFor = w.outside ? 9 : 0; a.momentum = w.momentum ? 0.2f : 0; a.serveStyle = w.style; a.contactPos = w.at; a.home = w.home; wireSmash[i * 2] = w.smash; wireHold[i * 2] = w.holding;
            }
            foreach (var e in f.events) if (e.kind == EvKind.Hit) { BallPath.Compute(f.ball, f.ballVel, path); idx = 0; flewAt = f.t; }
        }
        /// Chỗ đứng và quả bóng nằm giữa hai ảnh chụp a và b tại giờ at.
        public void Show(NetFrame a, NetFrame b, float at)
        {
            float u = Mathf.Max(0, at - a.t), k = b == null ? 0 : Mathf.InverseLerp(a.t, b.t, at); phaseTime = a.phaseTime + u; idx = Mathf.Clamp(Mathf.RoundToInt((at - flewAt) / Dt), 0, Mathf.Max(0, path.Count - 1));
            if (b != null) { ballPos = (b.ball - a.ball).sqrMagnitude > 4 ? a.ball : Vector3.Lerp(a.ball, b.ball, k); ballVel = a.ballVel; } else if (a.phase == Phase.Rally && path.Count > 0) { ballPos = path[idx].pos; ballVel = path[idx].vel; } else { ballPos = a.ball; ballVel = a.ballVel; }
            for (int i = 0; i < 2; i++)
            {
                var g = agents[i * 2]; var p = a.who[i]; var n = b?.who[i] ?? p; g.pos = Vector2.Lerp(p.pos, n.pos, k); g.vel = Vector2.Lerp(p.vel, n.vel, k); g.contactIn = Mathf.Max(0, p.contactIn - u); g.swingTime = p.swingTime + u; g.recover = Mathf.Max(0, p.recover - u); g.down = Mathf.Max(0, p.down - u); g.settled = p.settled > 0 ? p.settled + u : 0; wireHit[i * 2] = p.hitIn >= 9 ? 9 : Mathf.Max(0, p.hitIn - u);
            }
        }
    }
}
