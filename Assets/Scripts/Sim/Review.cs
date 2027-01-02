using System.Collections.Generic;
using UnityEngine;

namespace Pickle
{
    public enum Slip { Leave, LowHard, Net, Long, DriveAtNet, ShortLob, PopUp, NoSmash, ToThem, Late, Kitchen }
    /// Một pha bạn để mất: lỗi gì, lúc đánh đứng đâu, nên đánh cú nào vào đâu.
    public class Look
    {
        public Slip slip; public int lesson; public Vector3 from, better; public Shot use; public bool line;
        static readonly string[] Whats = { "You hit a ball that was flying out.", "You hit a low ball hard, into the net.", "Your shot did not clear the net.", "Your shot flew out.", "You drove the ball at two rivals waiting at the net.", "Your lob was too short and they attacked it.", "Your ball floated up and they attacked it.", "You had a high ball but did not smash it.", "You hit the ball right to them.", "The ball got past you before you swung.", "You hit in the air with your feet in the kitchen." };
        static readonly int[] Weight = { 9, 9, 3, 3, 9, 7, 6, 8, 5, 4, 7 };
        public int Worth => Weight[(int)slip]; public string What => Whats[(int)slip];
        public string How => slip == Slip.Long ? "Hit a little softer, or aim closer to the middle." : slip == Slip.Net ? "Open the paddle face a bit more and lift." : slip == Slip.Late ? "Press a little earlier, while the ball is still coming." : slip == Slip.Kitchen ? "In the air, hit from behind the kitchen line." : Lesson.All[lesson].how;
        public string Why => slip == Slip.Long || slip == Slip.Net || slip == Slip.Late || slip == Slip.Kitchen ? "" : Lesson.All[lesson].why;
    }

    /// Theo dõi cú đánh của bạn để cuối trận chỉ ra pha mất điểm đáng học.
    public partial class MatchSim
    {
        class Mine { public int no = -1; public Shot shot; public Vector3 from; public bool goingOut; public readonly Vector2[] pos = new Vector2[4]; }
        readonly Mine mine = new Mine(); int lastBy = -1;
        /// Pha vừa mất do bạn; rỗng nếu không phải lỗi của bạn.
        public Look look;
        void NoteHit(Agent a, Vector3 from, Shot shot)
        {   // gọi trước khi đổi đường bóng: còn biết quả đang tới sẽ rơi ở đâu
            lastBy = a.id; if (a.id != 0) return; mine.no = rules.hitCount; mine.shot = shot; mine.from = from; mine.goingOut = rules.hitCount > 1 && rules.bounces == 0 && hasLanding && !landingIn; for (int i = 0; i < 4; i++) mine.pos[i] = agents[i].pos;
        }
        /// Đối thủ vừa đánh: đo ngay lúc này xem bạn có kịp tới bóng không (chờ bóng nảy xong mới đo thì lúc nào cũng trễ).
        float farOff; void NoteChance() { var o = BestIntercept(agents[0]); farOff = o.i < 0 ? 9 : o.shortage; }
        bool FoesUp { get { bool up = true; foreach (var g in squad) if (g.team == 1) up &= mine.pos[g.id].y < 4.0f; return up; } }
        void Judge(int winner, Fault f, int by)
        {
            look = null; if (winner != 1 || !agents[0].human || second >= 0 || rules.seven || rules.hitCount < (f == Fault.DoubleBounce ? 1 : 2)) return; bool back = mine.from.z < -4.2f, near = Mathf.Abs(mine.from.z) < 3.4f; var v = mine;
            if (f == Fault.KitchenVolley) { if (by == 0) Found(Slip.Kitchen, 2, false); return; }
            if (lastBy == 0 && v.no > 0 && (f == Fault.Out || f == Fault.Net))
            {
                if (v.goingOut) Found(Slip.Leave, 8, false); else if (f == Fault.Net) { if (v.from.y < 0.62f && v.shot != Shot.Soft && v.shot != Shot.Lob) Found(Slip.LowHard, near ? 2 : 7, true); else Found(Slip.Net, near ? 2 : back ? 1 : 7, true); } else Found(Slip.Long, near ? 2 : 0, true); return;
            }
            if (rules.lastTeam != 1 || f != Fault.DoubleBounce || responder != 0) return; bool hard = lastShot == Shot.Smash || farOff > 0.12f;
            if (!hard) { Found(Slip.Late, ballPos.z > -3.6f ? 4 : 0, false); return; } if (v.no < 1 || v.no != rules.hitCount - 2) return;   // cú của bạn phải ngay trước cú họ ăn điểm
            if (v.shot == Shot.Lob) Found(Slip.ShortLob, 5, true); else if (v.from.y > 1.28f && v.from.y < MaxY && v.shot != Shot.Smash) Found(Slip.NoSmash, 3, true); else if (v.shot == Shot.Drive && FoesUp && !near) Found(Slip.DriveAtNet, 1, true); else if (lastShot == Shot.Smash) Found(Slip.PopUp, back ? 1 : near ? 2 : 7, true); else if (v.shot == Shot.Drive) Found(Slip.ToThem, 6, true);
        }
        void Found(Slip s, int k, bool line)
        {
            var l = Lesson.All[k]; var use = s == Slip.Long || s == Slip.Net ? mine.shot : l.use; if (use == Shot.Serve) return; float z = use == Shot.Soft ? 1.6f : use == Shot.Lob ? 5.7f : use == Shot.Smash ? 4.7f : 5.2f, best = -9, x = 0;
            foreach (float t in new[] { -2.1f, -1f, 0f, 1f, 2.1f }) { float d = 9; foreach (var g in squad) if (g.team == 1) d = Mathf.Min(d, Mathf.Abs(mine.pos[g.id].x - t)); d -= Mathf.Abs(t) * 0.12f; if (d > best) { best = d; x = t; } }
            if (k == 2) x = mine.from.x > 0 ? -2 : 2; look = new Look { slip = s, lesson = k, from = mine.from, better = new Vector3(x, Court.BallR, z), use = use, line = line };
        }
        /// Đường bóng nên đánh của một pha xem lại.
        public static void BetterLine(Look k, List<Vector3> into)
        {
            into.Clear(); var (speed, margin) = Speeds(k.use, 0.5f); var p = new List<BallSample>(700); BallPath.Compute(k.from, BallPath.SolveOverNet(k.from, k.better, speed, margin, k.use == Shot.Lob ? 5.2f : 3.6f), p); for (int i = 0; i < p.Count && p[i].bounces == 0; i += 3) into.Add(p[i].pos);
        }
    }
}
