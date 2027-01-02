using UnityEngine;

namespace Pickle
{
    /// Chơi thử padel: sân có kính bao quanh. Kích thước, cách giao và tính điểm theo luật của liên đoàn padel quốc tế (FIP),
    /// rút gọn cho một trận ngắn: ai thắng trước 2 ván, 40 đều thì quả kế tiếp quyết định ván.
    public static class Padel
    {
        public const int Games = 2;
        /// Tường sau cao 4 m, kính tới 3 m. Hông sân: 2 m sát góc kính cao 3 m, 2 m kế tiếp kính cao 2 m, còn lại là lưới thép.
        public static float WallTop(float z) => Mathf.Abs(z) > 8 ? 4 : 3;
        public static bool SideGlass(float z, float y) => Mathf.Abs(z) > 8 ? y < 3 : Mathf.Abs(z) > 6 && y < 2;
        public static bool Outside(Vector3 p) => Mathf.Abs(p.x) > 5.02f || Mathf.Abs(p.z) > 10.02f;
        /// Chỗ người đứng được, chừa vai và vợt khỏi kính.
        public static Vector2 Stay(Vector2 p) => new Vector2(Mathf.Clamp(p.x, -4.6f, 4.6f), Mathf.Clamp(p.y, -9.5f, 9.5f));

        /// Bóng chạm tường trong bước này thì bật lại. Kính bật đều; lưới thép hãm bóng và làm bóng chệch hướng.
        public static bool Hit(Vector3 was, ref Vector3 p, ref Vector3 v, ref bool fence)
        {
            const float X = 5 - Court.BallR, Z = 10 - Court.BallR; bool hit = false;
            if (Mathf.Abs(p.z) > Z && Mathf.Abs(was.z) <= Z && Mathf.Abs(was.x) <= X && p.y < 4)
            {
                fence = p.y > 3; p.z = Mathf.Sign(p.z) * Z; Turn(ref v.z, ref v.x, ref v.y, fence, p); hit = true;
            }
            if (Mathf.Abs(p.x) > X && Mathf.Abs(was.x) <= X && Mathf.Abs(was.z) <= Z && p.y < WallTop(p.z))
            {
                fence = !SideGlass(p.z, p.y); p.x = Mathf.Sign(p.x) * X; Turn(ref v.x, ref v.z, ref v.y, fence, p); hit = true;
            }
            return hit;
        }
        static void Turn(ref float into, ref float along, ref float up, bool fence, Vector3 p)
        {
            if (!fence) { into *= -0.72f; along *= 0.86f; up *= 0.90f; return; }
            float odd = Mathf.Repeat(Mathf.Sin(p.x * 12.9898f + p.y * 78.233f + p.z * 37.719f) * 43758.5f, 1) * 2 - 1;   // chệch theo mắt lưới nhưng cùng một chỗ thì luôn như nhau
            into *= -0.42f; along = along * 0.55f + odd * 0.9f; up = up * 0.6f + odd * 0.5f;
        }

        /// Độ khó: bóng lệch thêm bao nhiêu (bạn và đồng đội, đối thủ theo ba mức), đỡ cú đập khó gấp mấy, đối thủ hay trả bổng tới đâu.
        public static float Mine = 1.85f, AfterSmash = 2f, Steady = 0.8f, Run = 0.92f, Beat = 0.05f, SmashAt = 3.6f, NetRisk = 0.8f; public static float[] Theirs = { 1.1f, 1.1f, 1.1f }, Pop = { 0.35f, 0.2f, 0.12f };

        static readonly string[] Call = { "0", "15", "30", "40" };
        public static string Point(int n) => Call[Mathf.Clamp(n, 0, 3)];
    }

    public partial class Rules
    {
        public readonly bool padel;
        /// Điểm trong ván đang chơi (0, 1, 2, 3 là 0, 15, 30, 40); score là số ván đã thắng.
        public readonly int[] points = new int[2], lastPoints = new int[2];
        public bool secondServe, onServe; readonly int[] turn = new int[2];
        public bool Golden => padel && points[0] == 3 && points[1] == 3;
        /// Đội này thắng quả tới là thắng ván.
        public bool GamePoint(int t) => padel && points[t] == 3;

        RallyResult EndPadel(int winner)
        {
            if (onServe && winner != servingTeam && !secondServe) { onServe = false; secondServe = true; serverNumber = 2; return RallyResult.Again; }
            onServe = secondServe = false; serverNumber = 1; points[winner]++; lastPoints[0] = points[0]; lastPoints[1] = points[1]; if (points[winner] < 4) return RallyResult.Point;
            score[winner]++; points[0] = points[1] = 0; turn[servingTeam] ^= 1; servingTeam = 1 - servingTeam; server = turn[servingTeam]; return RallyResult.Game;
        }

        /// Bóng chạm kính hoặc lưới thép. Trả về đội phạm lỗi, -1 nếu bóng còn sống.
        public int OnWall(Vector3 p, bool fence, out Fault fault)
        {
            fault = Fault.None; if (lastTeam < 0) return -1; bool far = Mathf.Sign(p.z) != Court.SideSign(lastTeam);
            if (bounces == 0 && (far || fence)) { fault = hitCount == 1 ? Fault.ServeOut : Fault.Out; return lastTeam; }   // phải nảy xuống sân trước; qua kính bên mình thì được
            if (bounces == 1 && hitCount == 1 && fence) { fault = Fault.ServeOut; return lastTeam; }                       // giao nảy rồi chạm lưới thép là hỏng
            return -1;
        }
    }

    public partial class MatchSim
    {
        public readonly bool padel;
        /// Số quả bạn đánh được sau khi bóng đã bật kính, và quả vừa rồi hỏng vì bay thẳng vào tường.
        public int offGlass; public bool straightIn;
        float Wide => padel ? 1.6f : 1; float SideRoom => padel ? 4.65f : 5.2f; float BackRoom => padel ? 9.55f : Court.HalfL + 2.6f;

        Vector2 PadelSpot(Agent a, float s, float rx)
        {
            if (a.team == rules.servingTeam) return a == Server ? new Vector2(rx * 2.2f, s * (Court.Service + 0.42f)) : new Vector2(rx * 2.4f, s * 2.9f);
            return a.slot == rules.Receiver ? new Vector2(rx * 2.9f, s * 8.7f) : new Vector2(rx * 2.5f, s * 6.3f);
        }

        void TouchWall(BallSample s, bool live)
        {
            if (!live || phase != Phase.Rally) return;
            Emit(new SimEvent { kind = EvKind.Wall, pos = s.pos, strength = Mathf.Clamp01(s.vel.magnitude / 12f), agent = s.fence ? 1 : 0 });
            int bad = rules.OnWall(s.pos, s.fence, out var f); if (bad < 0) return; straightIn = f == Fault.Out; End(1 - bad, f);
        }
        /// Cú vừa đánh bay thẳng vào tường bên kia mà chưa nảy.
        bool WallFirst()
        {
            foreach (var p in path) { if (p.mark == BallMark.Bounce) return false; if (p.walls > 0) { if (Mathf.Sign(p.pos.z) == Court.SideSign(rules.lastTeam)) return false; landing = new Vector3(p.pos.x, Court.BallR, p.pos.z); hasLanding = true; return true; } } return false;
        }

        /// Bóng nảy sâu đang lao về kính: để nó bật ra rồi đánh dễ hơn nhiều so với đánh với ở góc sân.
        float GlassCost(BallSample b, float s) => !padel || b.bounces != 1 ? 0 : b.walls > 0 ? Mathf.Abs(b.pos.z) > 9 ? 0.5f : 0 : Mathf.Abs(b.pos.z) > 7.2f && b.vel.z * s > 2 ? 1.6f : 0;
        /// Bạn đã bấm nút nhưng nên chờ bóng bật kính: cú đánh đứng chờ sẵn.
        bool WaitForGlass(Agent a, BallSample s) => padel && plannedFor == a.id && !planLeave && plan.i >= 0 && idx + plan.i < path.Count && path[idx + plan.i].walls > s.walls;

        float PadelShake(Agent a, float far) => (a.team == 0 ? Padel.Mine : Padel.Theirs[(int)level]) * (lastShot == Shot.Smash && rules.hitCount > 1 ? Mathf.Lerp(Padel.AfterSmash, 1, 0.5f * a.skill.edge) : 1);

        void ChoosePadel(Agent a, BallSample b, out Shot shot, ref float power)
        {
            float depth = Mathf.Abs(b.pos.z), y = b.pos.y, r = R; int o = (1 - a.team) * 2; bool up = Mathf.Abs(agents[o].pos.y) < 4.6f && Mathf.Abs(agents[o + 1].pos.y) < 4.6f;
            if (CanSmash(a, b) && rules.hitCount > 1) { shot = Shot.Smash; power = 0.4f + R * 0.5f; return; }
            if (depth < 4.8f) { shot = y > 0.9f ? r < 0.82f ? Shot.Drive : Shot.Soft : r < 0.55f ? Shot.Soft : r < 0.75f ? Shot.Lob : Shot.Drive; return; }   // ở lưới: vô-lê sâu, bóng thấp thì bỏ nhỏ
            shot = up ? r < 0.46f ? Shot.Lob : r < 0.66f ? Shot.Soft : Shot.Drive : r < 0.72f ? Shot.Drive : r < 0.90f ? Shot.Lob : Shot.Soft;                // ở cuối sân: đối thủ giữ lưới thì lốp qua đầu để giành lưới
        }

        Vector3 PadelTarget(Agent a, int opp, Shot shot, float power, Vector2 aim, bool aimed)
        {
            float depth = shot == Shot.Soft ? 2.4f + power * 0.9f : shot == Shot.Lob ? 7.1f + power * 0.8f : shot == Shot.Smash ? Padel.SmashAt + power * 1.4f : 5.5f + power * 1.5f, x;
            if (aimed) { x = aim.sqrMagnitude < 0.02f ? OpenWing(opp, depth) : aim.x * 4.0f; depth = Mathf.Clamp(depth + aim.y * 1.4f, 1.3f, 8.9f); }
            else x = R < 0.5f + 0.33f * a.skill.edge ? OpenSpot(a, opp, depth) : (R * 2f - 1f) * 3.6f;
            return new Vector3(Mathf.Clamp(x, -4.3f, 4.3f), Court.BallR, Court.SideSign(opp) * depth);
        }

        /// Ai giữ lưới: bên giao lên lưới ngay sau khi giao; lốp qua đầu thì đổi chỗ.
        void PadelShift(Agent a, int o, Shot shot, bool serve)
        {
            int me = a.team * 2; void Net(int t, bool on) { agents[t].atNet = agents[t + 1].atNet = on; }
            if (serve) Net(me, true); else if (rules.hitCount == 2) Net(me, shot == Shot.Lob);
            else if (shot == Shot.Lob || Mathf.Abs(a.pos.y) < 6 || shot == Shot.Soft && R < 0.5f) Net(me, true); else Net(me, false);
            if (shot == Shot.Lob || shot == Shot.Smash) Net(o, false);
        }

        void PadelHome(Agent a, float s)
        {
            var mate = agents[a.id ^ 1]; bool chase = mate.id == responder && plannedFor == mate.id && !planLeave; float mx = chase ? planStand.x : mate.pos.x, gap = a.pos.x - mx;
            bool left = Mathf.Abs(gap) > 0.35f ? gap < 0 : mate.pos.x != a.pos.x ? a.pos.x < mate.pos.x : a.id < mate.id;
            float x = (left ? -2.35f : 2.35f) + Mathf.Clamp(hasLanding ? landing.x : ballPos.x, -4.6f, 4.6f) * 0.22f; if (chase) x = left ? Mathf.Min(x, mx - 2.2f) : Mathf.Max(x, mx + 2.2f);
            a.home = new Vector2(Mathf.Clamp(x, -4.2f, 4.2f), s * (a.atNet ? 2.9f : 8.2f));
        }
    }
}
