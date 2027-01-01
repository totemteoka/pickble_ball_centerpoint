using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pickle
{
    /// Đời sống trong sân: từng nhóm khách vào cổng, chờ, ra sân đánh, ghé quán hay cửa hàng rồi về. Thuần luật, không dính hình ảnh.
    /// Toạ độ: x sang phải, y (của Vector2) vào sâu trong sân; đường cái ở phía trước cổng.
    public class ClubLife
    {
        public enum St { Walk, Wait, Play, Sit, Browse, Watch, Lesson, Angry, Relax }
        public enum Goal { Queue, Turned, Court, Cafe, Shop, Lesson, Stand, Exit, Pass, Area, Fest }
        public class Guest { public int id, seat = -1, area, who = -1; public bool vip; public Vector2 pos, home, face; public float yaw, speed, t, swing = 9, lane, cor, h; public St st; public Goal goal; public Party party; public readonly List<Vector2> path = new List<Vector2>(); }
        public class Party { public readonly List<Guest> g = new List<Guest>(); public int court = -1, line, who = -1; public bool hello; public float wait; public bool vip, greeted; }
        public class Rally { public Party p; public bool on; public float left, rest, t, dur = 1, pause; public Vector3 from, to; public float arc; public int side = 1; public Guest hitter; public Vector3 Ball { get { float k = Mathf.Clamp01(t / dur); var b = Vector3.Lerp(from, to, k); b.y += arc * 4 * k * (1 - k); return b; } } }
        public class Coin { public Vector2 pos; public float t; }
        public enum Ev { Pay, Tip, Angry, Swing, Cup, NewDay, Vip, Fun }
        public struct Happen { public Ev kind; public Vector2 pos; public int n; }

        public const float Front = -7.9f, Mid = 0.5f, Back = 8.9f, Walkway = -11.3f, GateZ = -9.9f, Game = 22, Far = 15.9f; 
        /// Nơi khách hiện ra trên vỉa hè, luôn ở ngoài mép đất.
        float Edge => 24 + 11.6f * Club.Right(club.land); int Lines => 3 + club.land; int MaxGuests => 54 + 12 * club.land; float Length => Game + 3 * club.land;
        static readonly float[] Aisles = { -5.8f, 5.8f, -17.6f, 17.6f, -29f, 29f }; static readonly int[] Col = { 1, 0, 2 };
        public static Vector2 CourtAt(int i) => i >= Club.BaseCourts ? new Vector2(((i - 6) / 2 % 2 == 0 ? 1 : -1) * (23.2f + (i - 6) / 4 * 11.6f), i % 2 == 0 ? -3.6f : 4.6f) : new Vector2((Col[i % 3] - 1) * 11.6f, i < 3 ? -3.6f : 4.6f);
        static float Lane(int c) => CourtAt(c).y < 0 ? Front : Mid;
        public static Vector2 LessonAt => new Vector2(12.3f, 10.6f);
        public static Vector2 SeatAt(int i) => new Vector2(-16.6f + i / 2 * 1.75f + (i % 2 == 0 ? -0.55f : 0.55f), 10.6f);
        public static Vector2 StandAt(int i) => new Vector2(1.2f + i % 8 * 0.8f, 10.7f + i / 8 * 0.9f);
        static readonly float[] Gaps = { -8, 8.7f }; public static Vector2 AreaAt(int a) => new Vector2((a - 1) * 12.2f, 20);
        public static Vector2 SpotAt(int a, int i) => AreaAt(a) + (a == 0 ? new Vector2(-3.75f + i * 1.5f, -1.5f) : a == 1 ? new Vector2(-3.5f + i * 1.4f, -1.9f + i % 2 * 0.7f) : new Vector2(-4f + i * 1.6f, -2.1f));
        public static int StandRows(int lv) => Mathf.Min(3, lv); static Vector2 QueueAt(int k) => new Vector2(-2.0f - k / 12 * 5.9f - k % 6 * 0.95f, k % 12 < 6 ? -8.8f : -9.5f);

        public readonly Club club; public readonly List<Guest> guests = new List<Guest>(); public readonly Rally[] courts = new Rally[Club.MostCourts]; public readonly List<Coin> coins = new List<Coin>(); public readonly List<Happen> events = new List<Happen>();
        public float hour = 9; public Club.Event pending; public float cupLeft; readonly Party[] lines = new Party[3 + Club.Lots]; readonly System.Random rng; readonly Progress prog;
        int ids; float clock, carry, rate, nextParty = 0.5f, nextPass = 1, nextEvent = 35, nextLesson = 2, nextVip = 25, boostT, boost = 1; bool mute, cupAsked; public float bonus = 1;   // bonus: nhân đôi tiền khi vừa xem video
        float R(float a, float b) => a + (b - a) * (float)rng.NextDouble();

        public ClubLife(Club c, Progress p, int seed, bool warm = true)
        {
            club = c; prog = p; rng = new System.Random(seed); rate = c.rating; for (int i = 0; i < courts.Length; i++) courts[i] = new Rally(); if (!warm) return;
            mute = true; for (int i = 0; i < 1500 + 240 * club.land; i++) Step(1 / 30f); mute = false; hour = 9; coins.Clear(); events.Clear(); pending = null; cupAsked = false; rate = c.rating;   // vào là thấy sân đang đông sẵn
        }

        public bool Open => hour < club.Close; public int Inside { get { int n = 0; foreach (var g in guests) if (g.goal != Goal.Pass && g.goal != Goal.Fest) n++; return n; } }
        public int Waiting { get { int n = 0; foreach (var l in lines) if (l != null) n += l.g.Count; return n; } }
        void Say(Ev k, Vector2 at, int n = 0) { if (!mute) events.Add(new Happen { kind = k, pos = at, n = n }); }
        void Pay(float amount, Vector2 at)
        {
            if (mute) return; carry += bonus * amount * (fun >= 0 ? Club.Funs[fun].spend : 1); int n = (int)carry; if (n <= 0) return; carry -= n; prog.coins += n; club.earned += n; Say(Ev.Pay, at, n);
        }
        /// Người nhặt bóng: tự chạy tới đồng xu nằm lâu nhất rồi nhặt.
        public Vector2 kid = new Vector2(-4, -8.6f); public bool kidRuns; public float kidYaw = 180;
        void Kid(float dt)
        {
            kidRuns = false; if (club.staff[0] == 0) return; Coin c = null; foreach (var k in coins) if (k.t > 2.2f && (c == null || k.t > c.t)) c = k; var to = c != null ? c.pos : new Vector2(-4, -8.6f); var d = to - kid;
            if (d.magnitude > 0.3f) { kidRuns = true; kid = Vector2.MoveTowards(kid, to, (2.4f + 1.3f * club.staff[0]) * dt); kidYaw = Mathf.LerpAngle(kidYaw, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, Mathf.Clamp01(dt * 9)); } else if (c != null && Collect(c)) Say(Ev.Pay, c.pos, 1); else kidYaw = Mathf.LerpAngle(kidYaw, 180, Mathf.Clamp01(dt * 6));
        }
        /// Nhóm VIP đang đợi mà bạn chưa ra đón.
        public Party VipWaiting { get { foreach (var l in lines) if (l != null && l.vip && !l.greeted && l.g.TrueForAll(g => g.st == St.Wait)) return l; return null; } }
        public bool Greet() { var v = VipWaiting; if (v == null) return false; v.greeted = true; Rate(1); return true; }
        /// Khách quen đang đợi sân mà bạn chưa chào.
        public Party Regular { get { foreach (var l in lines) if (l != null && l.who >= 0 && !l.hello && l.g[0].st == St.Wait) return l; return null; } }
        public int Hello() { var r = Regular; if (r == null) return -1; r.hello = true; club.Warm(r.who, 1); return r.who; }
        /// Hoạt động đang diễn ra (-1 là không có) và số giây còn lại.
        public int fun = -1; public float funLeft; int funCost;
        public bool Host(int i) { if (fun >= 0 || !Open || !club.CanHost(i, prog)) return false; funCost = club.FunCost(i); prog.coins -= funCost; club.funDay[i] = club.day + Club.FunRest; fun = i; funLeft = Club.FunTime; nextParty = Mathf.Min(nextParty, 0.5f); return true; }
        /// Kết thúc buổi: tiền vé, đánh giá, và khách quen thích trò này thì quý bạn hơn.
        public int EndFun()
        {
            if (fun < 0) return 0; var f = Club.Funs[fun]; int n = club.FunPay(funCost); prog.coins += n; club.earned += n; club.funs++; Rate(f.rate); for (int i = 0; i < Crew.Size; i++) if (Club.Known(i, prog)) club.Warm(i, f.warm + (Club.Loves[i] == fun ? 2 : 0)); Say(Ev.Fun, new Vector2(fun, 0), n); fun = -1; funLeft = 0; return n;
        }
        void Rate(float d) { if (mute) return; rate = Mathf.Clamp(rate + d, 5, 100); club.rating = Mathf.RoundToInt(rate); }

        public void Step(float dt)
        {
            clock += dt; float slow = Open || Inside > 1 ? 1 : 4; hour += dt * 0.16f * slow; if (hour >= 24) { hour = 8; cupAsked = false; if (!mute) { club.day++; Say(Ev.NewDay, Vector2.zero, club.day); } }
            if (fun >= 0 && (funLeft -= dt) <= 0) EndFun();
            if (boostT > 0 && (boostT -= dt) <= 0) boost = 1;
            if (Open && (nextParty -= dt) <= 0)
            {
                int n = rng.NextDouble() < 0.5 ? 4 : 2; nextParty = n * 60 / (club.Arrivals * boost * (fun >= 0 ? Club.Funs[fun].crowd : 1)) * R(0.75f, 1.25f); if (guests.Count + n <= MaxGuests && (fun < 0 || Array.IndexOf(lines, null, 0, Lines) >= 0)) Arrive(n);   // đang có hoạt động mà hết chỗ xếp hàng thì họ đứng xem
            }
            if (!mute && Open && prog.Level >= Club.VipLevel && (nextVip -= dt) <= 0) { if (Array.IndexOf(lines, null, 0, Lines) < 0 || guests.Count + 2 > MaxGuests) nextVip = 3; else { nextVip = R(75, 120); Arrive(2, true); } } Kid(dt);
            if ((nextPass -= dt) <= 0) { nextPass = R(2.5f, 6f) * (Open ? 1 : 2); if (guests.Count < MaxGuests) Passer(); }
            if (fun >= 0 && funLeft > 6 && (nextFan -= dt) <= 0) { nextFan = R(0.6f, 1.4f); int s = FreeSeat(Goal.Fest, Fans); if (s >= 0) { var g = Spawn(); g.goal = Goal.Fest; g.seat = s; g.path.Add(FestAt(s)); } }
            if (club.lv[4] > 0 && Open && (nextLesson -= dt) <= 0 && guests.Count < MaxGuests && !guests.Exists(g => g.goal == Goal.Lesson)) { var g = Spawn(); g.goal = Goal.Lesson; Enter(g); Route(g, LessonAt, Back); }
            if (!mute && pending == null && Open)
            {
                if (club.CupDay) { if (!cupAsked && hour > 10) { cupAsked = true; pending = Club.Cup; } }
                if (pending == null && cupLeft <= 0 && (nextEvent -= dt) <= 0) { nextEvent = R(50, 80); pending = Club.Events[rng.Next(Club.Events.Length)]; }
            }
            if (cupLeft > 0 && (cupLeft -= dt) <= 0) { int n = club.CupPrize; prog.coins += n; club.earned += n; club.cups++; Rate(4); Say(Ev.Cup, StandAt(3), n); foreach (var g in guests) if (g.goal == Goal.Stand && g.st == St.Watch) g.t = Mathf.Min(g.t, R(0.5f, 3f)); }
            Lineup(dt); for (int i = 0; i < courts.Length; i++) if (courts[i].p != null) Play(i, courts[i], dt);
            for (int i = guests.Count - 1; i >= 0; i--) if (!Live(guests[i], dt)) guests.RemoveAt(i);
            for (int i = coins.Count - 1; i >= 0; i--) if ((coins[i].t += dt) > 16) coins.RemoveAt(i);
        }

        // ---------- Vào cổng và xếp hàng ----------
        Guest Spawn() { float s = rng.Next(2) == 0 ? -1 : 1; var g = new Guest { id = ids++, pos = new Vector2(s * Edge, Walkway), yaw = -s * 90, lane = R(-0.32f, 0.32f), speed = R(2.7f, 3.2f), cor = Front }; guests.Add(g); return g; }
        void Enter(Guest g) { g.st = St.Walk; g.path.Add(new Vector2(g.lane, Walkway)); g.path.Add(new Vector2(g.lane, Front)); }
        void Arrive(int n, bool vip = false)
        {
            var p = new Party { line = -1, vip = vip }; for (int i = 0; i < Lines; i++) if (lines[i] == null) { p.line = i; break; }
            if (!mute && !vip && p.line >= 0 && rng.NextDouble() < 0.34) p.who = Someone(); float s = rng.Next(2) == 0 ? -1 : 1; if (p.line >= 0) lines[p.line] = p;
            for (int i = 0; i < n; i++)
            {
                var g = Spawn(); if (i == 0 && p.who >= 0) g.who = p.who; g.pos = new Vector2(s * (Edge + i * 0.9f), Walkway + (i % 2 - 0.5f) * 0.5f); g.yaw = -s * 90; g.speed = 2.9f; g.vip = vip; g.party = p; p.g.Add(g); g.st = St.Walk; g.path.Add(new Vector2(g.lane, Walkway)); g.face = Vector2.up;
                if (p.line < 0) { g.goal = Goal.Turned; g.path.Add(new Vector2(g.lane - i * 0.5f, -9.2f)); } else { g.goal = Goal.Queue; g.path.Add(new Vector2(g.lane, -8.9f)); g.path.Add(QueueAt(p.line * 4 + i)); }
            }
        }
        public const int RegularId = 8000;   // số dùng để vẽ khách quen: lần nào tới cũng cùng một dáng
        /// Chọn một khách quen đang không có mặt; ai ít thân hơn thì hay ghé hơn một chút.
        int Someone() { int best = -1; double top = -1; for (int i = 0; i < Crew.Size; i++) { if (!Club.Known(i, prog) || guests.Exists(g => g.who == i)) continue; double x = rng.NextDouble() + (Club.Hearts - club.Heart(i)) * 0.06; if (x > top) { top = x; best = i; } } return best; }
        /// Người tới xem hoạt động đứng thành hai hàng trên vỉa hè.
        public const int Fans = 14; float nextFan; public static Vector2 FestAt(int i) => new Vector2(8.4f + i % 7 * 1.05f + i / 7 * 0.5f, -10.95f - i / 7 * 0.85f);
        void Passer()
        {
            var g = Spawn(); bool far = rng.Next(3) == 0; g.goal = Goal.Pass; g.speed = R(1.6f, 2.6f); if (far) g.pos.y = -17.2f; else g.pos.y += 0.35f * Mathf.Sign(g.pos.x) - 0.5f; g.path.Add(new Vector2(-g.pos.x, g.pos.y));
        }
        void Lineup(float dt)
        {
            for (int k = 0; k < club.lv[0]; k++)
            {   // sân trống lâu nhất được dùng trước, để sân nào cũng có người
                int c = -1; for (int i = 0; i < club.lv[0]; i++) if (courts[i].p == null && (c < 0 || courts[i].rest < courts[c].rest)) c = i; if (c < 0) break; Party best = null; foreach (var l in lines) if (l != null && l.g.TrueForAll(g => g.st == St.Wait) && (best == null || l.wait + (l.greeted ? 999 : 0) > best.wait + (best.greeted ? 999 : 0))) best = l; if (best == null) break;
                lines[best.line] = null; best.line = -1; if (best.vip) { club.vips++; if (best.greeted) { int tip = club.VipTip; prog.coins += tip; club.earned += tip; Say(Ev.Vip, best.g[0].pos, tip); } } best.court = c; courts[c].p = best; courts[c].on = false; var at = CourtAt(c); int n = best.g.Count;
                for (int i = 0; i < n; i++) { var g = best.g[i]; int s = i % 2 == 0 ? -1 : 1; g.goal = Goal.Court; g.home = at + (n == 2 ? new Vector2(s * 3.4f, 0) : new Vector2(s * 3.1f, i < 2 ? 1.25f : -1.25f)); g.face = new Vector2(-s, 0); Route(g, g.home, Lane(c)); }
            }
            foreach (var l in lines)
            {
                if (l == null || !l.g.TrueForAll(g => g.st == St.Wait)) continue; if ((l.wait += dt) < club.Patience && Open || l.wait < 12) continue;
                lines[l.line] = null; Rate(Open ? l.vip ? -3 : -0.7f : 0); if (Open) Say(Ev.Angry, l.g[0].pos); foreach (var g in l.g) { g.st = St.Angry; g.t = 1.1f; g.goal = Goal.Turned; }
            }
        }

        // ---------- Đi lại: các lối ngang nối bằng bốn lối dọc ----------
        void Route(Guest g, Vector2 to, float cor)
        {
            g.st = St.Walk; var o = new Vector2(g.lane, g.lane); if (g.path.Count == 0) g.path.Add(new Vector2(g.pos.x, g.cor + g.lane)); float x0 = g.path[g.path.Count - 1].x;
            bool up = cor == Far, down = g.cor == Far; if (up != down)
            {   // khu phía sau chỉ thông với sân chính qua hai lối hở giữa các nhà
                float gap = Gaps[0]; foreach (var a in Gaps) if (Mathf.Abs(a - x0) + Mathf.Abs(a - to.x) < Mathf.Abs(gap - x0) + Mathf.Abs(gap - to.x)) gap = a;
                if (up) { Route(g, new Vector2(gap + g.lane, Back + g.lane), Back); g.path.Add(new Vector2(gap + g.lane, Far + g.lane)); } else { g.path.Add(new Vector2(gap + g.lane, Far + g.lane)); g.path.Add(new Vector2(gap + g.lane, Back + g.lane)); g.cor = Back; Route(g, to, cor); return; }
                x0 = gap; g.cor = Far;
            }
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
                case St.Relax: Pay(Club.AreaPay[g.area], g.pos); g.cor = Far; After(g); break;
                case St.Sit: Pay(club.DrinkPay, g.pos); Leave(g); break;
                case St.Browse: Pay(Club.ShopPay, g.pos); Leave(g); break;
                case St.Lesson: Pay(1, g.pos); nextLesson = club.LessonGap; Leave(g); break;
                case St.Watch: if (g.goal == Goal.Fest) { g.goal = Goal.Exit; g.st = St.Walk; g.seat = -1; g.path.Add(new Vector2((g.id % 2 == 0 ? -1 : 1) * Edge, g.pos.y)); } else Leave(g); break;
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
                case Goal.Fest: g.st = St.Watch; g.t = Mathf.Max(0, funLeft) + R(0.3f, 4); g.face = Vector2.up; break;
                case Goal.Cafe: g.st = St.Sit; g.t = R(7, 11); g.face = new Vector2(g.seat % 2 == 0 ? 1 : -1, 0); break;
                case Goal.Area: g.st = St.Relax; g.t = R(8, 13); g.face = Vector2.down; break;
                case Goal.Shop: g.st = St.Browse; g.t = R(4, 6); g.face = Vector2.up; break;
                case Goal.Lesson: g.st = St.Lesson; g.t = 14; g.face = Vector2.up; break;
                case Goal.Stand: g.st = St.Watch; g.t = cupLeft > 0 ? cupLeft + R(0.5f, 3) : R(8, 13); g.h = g.seat / 8 * 0.45f + (club.lv[5] > 0 ? 0.35f : 0); g.face = Vector2.down; break;
            }
            return true;
        }
        int FreeSeat(Goal goal, int n) { for (int k = 0, i = rng.Next(Math.Max(1, n)); k < n; k++, i = (i + 1) % n) if (!guests.Exists(g => g.goal == goal && g.seat == i)) return i; return -1; }

        int FreeSpot(int a) { for (int i = 0; i < club.area[a] * 2; i++) if (!guests.Exists(g => g.goal == Goal.Area && g.area == a && g.seat == i)) return i; return -1; }

        // ---------- Trên sân ----------
        void Play(int c, Rally r, float dt)
        {
            var at = CourtAt(c); if (!r.on)
            {
                if (!r.p.g.TrueForAll(g => g.st == St.Play)) return; r.on = true; r.left = Length * R(0.85f, 1.15f); r.pause = 0.6f; r.side = 1; Pay(r.p.g.Count * club.Fee * (r.p.vip ? Club.VipPay : 1), at); r.from = r.to = new Vector3(at.x - 3.4f, 0.8f, at.y); r.t = r.dur = 1; r.arc = 0; r.hitter = null;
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
        /// Chơi hay nghỉ xong: uống nước, mua đồ, lên khán đài hoặc ra về.
        void After(Guest g)
        {
            double x = rng.NextDouble(); int seat; if (x < club.CafeOdds && (seat = FreeSeat(Goal.Cafe, club.lv[2] * 2)) >= 0) { g.goal = Goal.Cafe; g.seat = seat; Route(g, SeatAt(seat), Back); }
            else if ((x -= club.CafeOdds) < club.ShopOdds && x >= 0 && (seat = FreeSeat(Goal.Shop, 5)) >= 0) { g.goal = Goal.Shop; g.seat = seat; Route(g, new Vector2(-6.2f + seat * 0.85f, 10.9f), Back); }
            else if ((x -= club.ShopOdds) < 0.04 * club.lv[5] && x >= 0 && cupLeft <= 0 && (seat = FreeSeat(Goal.Stand, 8 * StandRows(club.lv[5]))) >= 0) { g.goal = Goal.Stand; g.seat = seat; Route(g, StandAt(seat), Back); }
            else Leave(g);
        }
        void Finish(int c, Rally r)
        {
            if (!mute) { prog.total[(int)Stat.Served] += r.p.g.Count; prog.Track(Task.Serve, r.p.g.Count); } Rate((club.Goal - rate) * 0.02f); foreach (var g in r.p.g)
            {
                g.cor = Lane(c); g.party = null; if (coins.Count < 7 && !mute && rng.NextDouble() < 0.45) { coins.Add(new Coin { pos = g.pos + new Vector2(R(-0.4f, 0.4f), R(-0.4f, 0.4f)) }); Say(Ev.Tip, g.pos); }
                double x = rng.NextDouble(); int ar = -1, seat; for (int a = 0; a < club.area.Length && ar < 0; a++) { if (x >= 0 && x < club.AreaOdds(a) && (seat = FreeSpot(a)) >= 0) { ar = a; g.goal = Goal.Area; g.area = a; g.seat = seat; Route(g, SpotAt(a, seat), Far); } x -= club.AreaOdds(a); }
                if (ar < 0) After(g);
            }
            if (!mute && r.p.who >= 0) club.Warm(r.p.who, 1); r.p = null; r.on = false; r.hitter = null; r.rest = clock;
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
