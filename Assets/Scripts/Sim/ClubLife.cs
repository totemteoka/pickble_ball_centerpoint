using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pickle
{
    /// Đời sống trong sân: từng nhóm khách vào cổng, chờ, ra sân đánh, ghé quán hay cửa hàng rồi về. Thuần luật, không dính hình ảnh.
    /// Toạ độ: x sang phải, y (của Vector2) vào sâu trong sân; đường cái ở phía trước cổng.
    public class ClubLife
    {
        public enum St { Walk, Wait, Play, Sit, Browse, Watch, Lesson, Angry }
        public enum Goal { Queue, Turned, Court, Cafe, Shop, Lesson, Stand, Exit, Pass }
        public class Guest { public int id, seat = -1; public Vector2 pos, home, face; public float yaw, speed, t, swing = 9, lane, cor, h; public St st; public Goal goal; public Party party; public readonly List<Vector2> path = new List<Vector2>(); }
        public class Party { public readonly List<Guest> g = new List<Guest>(); public int court = -1, line; public float wait; }
        public class Rally { public Party p; public bool on; public float left, t, dur = 1, pause; public Vector3 from, to; public float arc; public int side = 1; public Guest hitter; public Vector3 Ball { get { float k = Mathf.Clamp01(t / dur); var b = Vector3.Lerp(from, to, k); b.y += arc * 4 * k * (1 - k); return b; } } }
        public class Coin { public Vector2 pos; public float t; }
        public enum Ev { Pay, Tip, Angry, Swing, Cup, NewDay }
        public struct Happen { public Ev kind; public Vector2 pos; public int n; }

        public const float Front = -7.9f, Mid = 0.5f, Back = 8.9f, Walkway = -11.3f, GateZ = -9.9f, Edge = 24, Game = 22; const int Lines = 3, MaxGuests = 54;
        static readonly float[] Aisles = { -17.6f, -5.8f, 5.8f, 17.6f }; static readonly int[] Col = { 1, 0, 2 };
        public static Vector2 CourtAt(int i) => new Vector2((Col[i % 3] - 1) * 11.6f, i < 3 ? -3.6f : 4.6f);
        public static Vector2 LessonAt => new Vector2(12.3f, 10.6f);
        public static Vector2 SeatAt(int i) => new Vector2(-16.6f + i / 2 * 1.75f + (i % 2 == 0 ? -0.55f : 0.55f), 10.6f);
        public static Vector2 StandAt(int i) => new Vector2(1.2f + i % 8 * 0.8f, 10.7f + i / 8 * 0.9f);
        public static int StandRows(int lv) => Mathf.Min(3, lv); static Vector2 QueueAt(int k) => new Vector2(-2.0f - k % 6 * 0.95f, k < 6 ? -8.8f : -9.5f);

        public readonly Club club; public readonly List<Guest> guests = new List<Guest>(); public readonly Rally[] courts = new Rally[6]; public readonly List<Coin> coins = new List<Coin>(); public readonly List<Happen> events = new List<Happen>();
        public float hour = 9; public Club.Event pending; public float cupLeft; readonly Party[] lines = new Party[Lines]; readonly System.Random rng; readonly Progress prog;
        int ids; float carry, rate, nextParty = 0.5f, nextPass = 1, nextEvent = 35, nextLesson = 2, boostT, boost = 1; bool mute, cupAsked;
        float R(float a, float b) => a + (b - a) * (float)rng.NextDouble();

        public ClubLife(Club c, Progress p, int seed, bool warm = true)
        {
            club = c; prog = p; rng = new System.Random(seed); rate = c.rating; for (int i = 0; i < 6; i++) courts[i] = new Rally(); if (!warm) return;
            mute = true; for (int i = 0; i < 1500; i++) Step(1 / 30f); mute = false; hour = 9; coins.Clear(); events.Clear(); pending = null; cupAsked = false; rate = c.rating;   // vào là thấy sân đang đông sẵn
        }

        public bool Open => hour < club.Close; public int Inside { get { int n = 0; foreach (var g in guests) if (g.goal != Goal.Pass) n++; return n; } }
        public int Waiting { get { int n = 0; foreach (var l in lines) if (l != null) n += l.g.Count; return n; } }
        void Say(Ev k, Vector2 at, int n = 0) { if (!mute) events.Add(new Happen { kind = k, pos = at, n = n }); }
        void Pay(float amount, Vector2 at)
        {
            if (mute) return; carry += amount; int n = (int)carry; if (n <= 0) return; carry -= n; prog.coins += n; club.earned += n; Say(Ev.Pay, at, n);
        }
        void Rate(float d) { if (mute) return; rate = Mathf.Clamp(rate + d, 5, 100); club.rating = Mathf.RoundToInt(rate); }

        public void Step(float dt)
        {
            float slow = Open || Inside > 1 ? 1 : 4; hour += dt * 0.16f * slow; if (hour >= 24) { hour = 8; cupAsked = false; if (!mute) { club.day++; Say(Ev.NewDay, Vector2.zero, club.day); } }
            if (boostT > 0 && (boostT -= dt) <= 0) boost = 1;
            if (Open && (nextParty -= dt) <= 0)
            {
                int n = rng.NextDouble() < 0.5 ? 4 : 2; nextParty = n * 60 / (club.Arrivals * boost) * R(0.75f, 1.25f); if (guests.Count + n <= MaxGuests) Arrive(n);
            }
            if ((nextPass -= dt) <= 0) { nextPass = R(2.5f, 6f) * (Open ? 1 : 2); if (guests.Count < MaxGuests) Passer(); }
            if (club.lv[4] > 0 && Open && (nextLesson -= dt) <= 0 && guests.Count < MaxGuests && !guests.Exists(g => g.goal == Goal.Lesson)) { var g = Spawn(); g.goal = Goal.Lesson; Enter(g); Route(g, LessonAt, Back); }
            if (!mute && pending == null && Open)
            {
                if (club.CupDay) { if (!cupAsked && hour > 10) { cupAsked = true; pending = Club.Cup; } }
                if (pending == null && cupLeft <= 0 && (nextEvent -= dt) <= 0) { nextEvent = R(50, 80); pending = Club.Events[rng.Next(Club.Events.Length)]; }
            }
            if (cupLeft > 0 && (cupLeft -= dt) <= 0) { int n = club.CupPrize; prog.coins += n; club.earned += n; Rate(4); Say(Ev.Cup, StandAt(3), n); foreach (var g in guests) if (g.goal == Goal.Stand && g.st == St.Watch) g.t = Mathf.Min(g.t, R(0.5f, 3f)); }
            Lineup(dt); for (int i = 0; i < 6; i++) if (courts[i].p != null) Play(i, courts[i], dt);
            for (int i = guests.Count - 1; i >= 0; i--) if (!Live(guests[i], dt)) guests.RemoveAt(i);
            for (int i = coins.Count - 1; i >= 0; i--) if ((coins[i].t += dt) > 16) coins.RemoveAt(i);
        }

        // ---------- Vào cổng và xếp hàng ----------
        Guest Spawn() { float s = rng.Next(2) == 0 ? -1 : 1; var g = new Guest { id = ids++, pos = new Vector2(s * Edge, Walkway), yaw = -s * 90, lane = R(-0.32f, 0.32f), speed = R(2.7f, 3.2f), cor = Front }; guests.Add(g); return g; }
        void Enter(Guest g) { g.st = St.Walk; g.path.Add(new Vector2(g.lane, Walkway)); g.path.Add(new Vector2(g.lane, Front)); }
        void Arrive(int n)
        {
            var p = new Party { line = -1 }; for (int i = 0; i < Lines; i++) if (lines[i] == null) { p.line = i; break; }
            float s = rng.Next(2) == 0 ? -1 : 1; if (p.line >= 0) lines[p.line] = p;
            for (int i = 0; i < n; i++)
            {
                var g = Spawn(); g.pos = new Vector2(s * (Edge + i * 0.9f), Walkway + (i % 2 - 0.5f) * 0.5f); g.yaw = -s * 90; g.speed = 2.9f; g.party = p; p.g.Add(g); g.st = St.Walk; g.path.Add(new Vector2(g.lane, Walkway)); g.face = Vector2.up;
                if (p.line < 0) { g.goal = Goal.Turned; g.path.Add(new Vector2(g.lane - i * 0.5f, -9.2f)); } else { g.goal = Goal.Queue; g.path.Add(new Vector2(g.lane, -8.9f)); g.path.Add(QueueAt(p.line * 4 + i)); }
            }
        }
        void Passer()
        {
            var g = Spawn(); bool far = rng.Next(3) == 0; g.goal = Goal.Pass; g.speed = R(1.6f, 2.6f); if (far) g.pos.y = -17.2f; else g.pos.y += 0.35f * Mathf.Sign(g.pos.x) - 0.5f; g.path.Add(new Vector2(-g.pos.x, g.pos.y));
        }
        void Lineup(float dt)
        {
            for (int c = 0; c < club.lv[0]; c++)
            {
                if (courts[c].p != null) continue; Party best = null; foreach (var l in lines) if (l != null && l.g.TrueForAll(g => g.st == St.Wait) && (best == null || l.wait > best.wait)) best = l; if (best == null) break;
                lines[best.line] = null; best.line = -1; best.court = c; courts[c].p = best; courts[c].on = false; var at = CourtAt(c); int n = best.g.Count;
                for (int i = 0; i < n; i++) { var g = best.g[i]; int s = i % 2 == 0 ? -1 : 1; g.goal = Goal.Court; g.home = at + (n == 2 ? new Vector2(s * 3.4f, 0) : new Vector2(s * 3.1f, i < 2 ? 1.25f : -1.25f)); g.face = new Vector2(-s, 0); Route(g, g.home, c < 3 ? Front : Mid); }
            }
            foreach (var l in lines)
            {
                if (l == null || !l.g.TrueForAll(g => g.st == St.Wait)) continue; if ((l.wait += dt) < 40 && Open || l.wait < 12) continue;
                lines[l.line] = null; Rate(Open ? -0.7f : 0); if (Open) Say(Ev.Angry, l.g[0].pos); foreach (var g in l.g) { g.st = St.Angry; g.t = 1.1f; g.goal = Goal.Turned; }
            }
        }

        // ---------- Đi lại: các lối ngang nối bằng bốn lối dọc ----------
        void Route(Guest g, Vector2 to, float cor)
        {
            g.st = St.Walk; var o = new Vector2(g.lane, g.lane); if (g.path.Count == 0) g.path.Add(new Vector2(g.pos.x, g.cor + g.lane)); float x0 = g.path[g.path.Count - 1].x;
            if (Mathf.Abs(cor - g.cor) > 0.1f) { float x = 0, best = 1e9f; foreach (var a in Aisles) { float d = Mathf.Abs(a - x0) + Mathf.Abs(a - to.x); if (d < best) { best = d; x = a; } } g.path.Add(new Vector2(x, g.cor) + o); g.path.Add(new Vector2(x, cor) + o); }
            g.path.Add(new Vector2(to.x, cor + g.lane)); g.path.Add(to); g.cor = cor;
        }
        void Leave(Guest g)
        {
            g.goal = Goal.Exit; g.party = null; g.seat = -1; g.h = 0; Route(g, new Vector2(g.lane, Front), Front); g.path.Add(new Vector2(g.lane, Walkway)); g.path.Add(new Vector2((g.id % 2 == 0 ? -1 : 1) * Edge, Walkway + g.lane));
        }
        /// Trả về false khi khách đã đi khỏi khung.
        bool Live(Guest g, float dt)
        {
            g.swing += dt;
            if (g.st == St.Walk)
            {
                float go = g.speed * dt; while (go > 0 && g.path.Count > 0) { var d = g.path[0] - g.pos; float L = d.magnitude; if (L <= go) { g.pos = g.path[0]; g.path.RemoveAt(0); go -= L; } else { g.pos += d / L * go; Turn(g, d, dt * 9); go = 0; } }
                if (g.path.Count == 0) return Reached(g); return true;
            }
            if (g.st == St.Play) return true; Turn(g, g.face, dt * 8); if (g.st == St.Wait) return true;
            if ((g.t -= dt) > 0) return true;
            switch (g.st)
            {
                case St.Angry: Leave(g); break;
                case St.Sit: Pay(Club.CafePay, g.pos); Leave(g); break;
                case St.Browse: Pay(Club.ShopPay, g.pos); Leave(g); break;
                case St.Lesson: Pay(1, g.pos); nextLesson = club.LessonGap; Leave(g); break;
                case St.Watch: Leave(g); break;
            }
            return true;
        }
        static void Turn(Guest g, Vector2 d, float k) { if (d.sqrMagnitude > 1e-5f) g.yaw = Mathf.LerpAngle(g.yaw, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, Mathf.Clamp01(k)); }
        bool Reached(Guest g)
        {
            switch (g.goal)
            {
                case Goal.Pass: case Goal.Exit: return false;
                case Goal.Queue: g.st = St.Wait; g.face = Vector2.up; break;
                case Goal.Turned: g.st = St.Angry; g.t = 1.2f; g.face = Vector2.up; if (g.party != null && g.party.g[0] == g) { Rate(-0.7f); Say(Ev.Angry, g.pos); } break;
                case Goal.Court: g.st = St.Play; break;
                case Goal.Cafe: g.st = St.Sit; g.t = R(7, 11); g.face = new Vector2(g.seat % 2 == 0 ? 1 : -1, 0); break;
                case Goal.Shop: g.st = St.Browse; g.t = R(4, 6); g.face = Vector2.up; break;
                case Goal.Lesson: g.st = St.Lesson; g.t = 14; g.face = Vector2.up; break;
                case Goal.Stand: g.st = St.Watch; g.t = cupLeft > 0 ? cupLeft + R(0.5f, 3) : R(8, 13); g.h = g.seat / 8 * 0.45f + (club.lv[5] > 0 ? 0.35f : 0); g.face = Vector2.down; break;
            }
            return true;
        }
        int FreeSeat(Goal goal, int n) { for (int k = 0, i = rng.Next(Math.Max(1, n)); k < n; k++, i = (i + 1) % n) if (!guests.Exists(g => g.goal == goal && g.seat == i)) return i; return -1; }

        // ---------- Trên sân ----------
        void Play(int c, Rally r, float dt)
        {
            var at = CourtAt(c); if (!r.on)
            {
                if (!r.p.g.TrueForAll(g => g.st == St.Play)) return; r.on = true; r.left = Game * R(0.85f, 1.15f); r.pause = 0.6f; r.side = 1; Pay(r.p.g.Count * club.Fee, at); r.from = r.to = new Vector3(at.x - 3.4f, 0.8f, at.y); r.t = r.dur = 1; r.arc = 0; r.hitter = null;
            }
            r.left -= dt;
            foreach (var g in r.p.g)
            {
                float s = Mathf.Sign(g.home.x - at.x); var want = g == r.hitter ? new Vector2(r.to.x + s * 0.35f, r.to.z) : g.home; g.pos = Vector2.MoveTowards(g.pos, want, 3.4f * dt); Turn(g, new Vector2(-s, 0), dt * 10);
            }
            if (r.pause > 0) { if ((r.pause -= dt) <= 0) { if (r.left <= 0) Finish(c, r); else Shot(r, at); } return; }
            if ((r.t += dt) < r.dur) return;
            if (r.hitter != null) { r.hitter.swing = 0; if (rng.Next(3) == 0) Say(Ev.Swing, r.hitter.pos); }
            if (r.left <= 0 || rng.NextDouble() < 0.10) { r.pause = r.left <= 0 ? 1.3f : 0.9f; r.t = r.dur; r.hitter = null; } else Shot(r, at);
        }
        void Shot(Rally r, Vector2 at)
        {
            r.side = -r.side; r.from = r.to; r.t = 0; r.to = new Vector3(at.x + r.side * R(1.5f, 4f), R(0.6f, 1.1f), at.y + R(-1.9f, 1.9f)); r.dur = R(0.6f, 1.05f); r.arc = 0.5f + r.dur * 0.9f; r.hitter = null; float best = 1e9f;
            foreach (var g in r.p.g) if (Mathf.Sign(g.home.x - at.x) == r.side) { float d = Mathf.Abs(g.home.y - r.to.z); if (d < best) { best = d; r.hitter = g; } }
        }
        void Finish(int c, Rally r)
        {
            if (!mute) { prog.total[(int)Stat.Served] += r.p.g.Count; prog.Track(Task.Serve, r.p.g.Count); } Rate((club.Goal - rate) * 0.02f); foreach (var g in r.p.g)
            {
                g.cor = c < 3 ? Front : Mid; g.party = null; if (coins.Count < 7 && !mute && rng.NextDouble() < 0.45) { coins.Add(new Coin { pos = g.pos + new Vector2(R(-0.4f, 0.4f), R(-0.4f, 0.4f)) }); Say(Ev.Tip, g.pos); }
                double x = rng.NextDouble(); int seat; if (x < club.CafeOdds && (seat = FreeSeat(Goal.Cafe, club.lv[2] * 2)) >= 0) { g.goal = Goal.Cafe; g.seat = seat; Route(g, SeatAt(seat), Back); }
                else if ((x -= club.CafeOdds) < club.ShopOdds && x >= 0 && (seat = FreeSeat(Goal.Shop, 5)) >= 0) { g.goal = Goal.Shop; g.seat = seat; Route(g, new Vector2(-6.2f + seat * 0.85f, 10.9f), Back); }
                else if ((x -= club.ShopOdds) < 0.04 * club.lv[5] && x >= 0 && cupLeft <= 0 && (seat = FreeSeat(Goal.Stand, 8 * StandRows(club.lv[5]))) >= 0) { g.goal = Goal.Stand; g.seat = seat; Route(g, StandAt(seat), Back); }
                else Leave(g);
            }
            r.p = null; r.on = false; r.hitter = null;
        }

        // ---------- Bạn can thiệp ----------
        public bool Collect(Coin c) { if (!coins.Remove(c)) return false; prog.coins++; club.earned++; return true; }
        /// Giải quyết chuyện phát sinh; trả về số xu được hoặc mất.
        public int Answer(bool first)
        {
            var e = pending; if (e == null) return 0; pending = null; var c = first ? e.a : e.b; int n = Mathf.RoundToInt(c.coins * club.Scale); if (n < 0) n = -Math.Min(prog.coins, -n); prog.coins += n; club.earned = Math.Max(0, club.earned + n); Rate(c.rating * 0.8f);
            if (c.crowd != 0) { boost = c.crowd > 0 ? 1 + c.crowd / 20f : 0.5f; boostT = 35; if (c.crowd > 0) nextParty = Mathf.Min(nextParty, 1); }
            if (e == Club.Cup && first)
            {
                cupLeft = 32; int seats = Mathf.Max(8, 8 * StandRows(club.lv[5])), fans = 6 + 3 * club.lv[5];
                for (int i = 0; i < fans && guests.Count < MaxGuests; i++) { int s = FreeSeat(Goal.Stand, seats); if (s < 0) break; var g = Spawn(); g.pos.x += Mathf.Sign(g.pos.x) * i * 0.35f; g.speed = 3.6f; g.goal = Goal.Stand; g.seat = s; Enter(g); Route(g, StandAt(s), Back); }
            }
            return n;
        }
    }
}
