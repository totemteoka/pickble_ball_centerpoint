using UnityEngine;

namespace Pickle
{
    public enum Fault { None, Out, Net, DoubleBounce, KitchenVolley, TwoBounceRule, ServeOut, ServeShort }
    public enum RallyResult { Point, SecondServer, SideOut, Game, Again }

    /// Luật tính điểm truyền thống, đôi và đơn: chỉ bên giao bóng ghi điểm, hơn 2 điểm mới thắng.
    public partial class Rules
    {
        public readonly int target;
        public readonly int[] score = new int[2];
        /// Người (0/1 trong đội) đang đứng ô bên phải.
        public readonly int[] rightPlayer = { 0, 0 };
        public int servingTeam;
        public int serverNumber = 2;     // trận bắt đầu ở "0-0-2"
        public int server;               // 0/1 trong đội

        public int hitCount, lastTeam = -1, bounces;

        /// Đánh đơn: không có người giao thứ hai; điểm của người giao chẵn thì giao ô phải, lẻ thì ô trái.
        public readonly bool singles;
        public Rules(int target, int firstTeam, bool singles = false, bool padel = false)
        {
            this.padel = padel; if (padel) serverNumber = 1;
            this.singles = singles; if (singles) serverNumber = 1;
            this.target = target;
            servingTeam = firstTeam;
        }

        public bool ServeFromRight => padel ? (points[0] + points[1]) % 2 == 0 : singles ? score[servingTeam] % 2 == 0 : rightPlayer[servingTeam] == server;
        public int ReceivingTeam => 1 - servingTeam;
        /// Người nhận đứng chéo sân với người giao.
        public int Receiver => singles ? 0 : ServeFromRight ? rightPlayer[ReceivingTeam] : 1 - rightPlayer[ReceivingTeam];
        public bool VolleyAllowed => hitCount >= (padel ? 2 : 3);

        /// Trận nửa sân 7–11: đánh thẳng trên nửa sân bên phải, pha nào cũng có điểm.
        public bool seven; public bool In(Vector3 p) => Court.InBounds(p) && (!seven || p.x >= -Court.BallR);
        public void BeginRally() { hitCount = 0; lastTeam = -1; bounces = 0; }

        /// Trả về lỗi của chính người đánh (nếu có).
        public Fault OnHit(int team, bool feetInKitchen)
        {
            bool volley = bounces == 0 && hitCount > 0;
            bool twoBounce = volley && !VolleyAllowed;
            hitCount++; lastTeam = team; bounces = 0;
            if (twoBounce) return Fault.TwoBounceRule;
            if (volley && feetInKitchen) return Fault.KitchenVolley;
            return Fault.None;
        }

        /// Trả về đội phạm lỗi, -1 nếu bóng còn sống.
        public int OnBounce(Vector3 p, out Fault fault)
        {
            fault = Fault.None;
            if (lastTeam < 0) return -1;
            bounces++;
            if (bounces > 1) { fault = Fault.DoubleBounce; return 1 - lastTeam; }
            if (Mathf.Sign(p.z) == Court.SideSign(lastTeam)) { fault = Fault.Net; return lastTeam; }
            if (hitCount == 1)
            {
                if (!Court.InServiceBox(p, ReceivingTeam, ServeFromRight))
                {
                    fault = Court.InBounds(p) && Mathf.Abs(p.z) <= Court.Kitchen + Court.BallR ? Fault.ServeShort : Fault.ServeOut;
                    return lastTeam;
                }
                return -1;
            }
            if (!In(p)) { fault = Fault.Out; return lastTeam; }
            return -1;
        }

        public RallyResult EndRally(int winner)
        {
            if (padel) return EndPadel(winner);
            if (seven) { score[winner]++; return RallyResult.Point; }
            if (winner == servingTeam)
            {
                score[winner]++; if (singles) return RallyResult.Point;
                rightPlayer[winner] = 1 - rightPlayer[winner];
                return RallyResult.Point;
            }
            if (singles) { servingTeam = winner; return RallyResult.SideOut; }
            if (serverNumber == 1)
            {
                serverNumber = 2;
                server = 1 - server;
                return RallyResult.SecondServer;
            }
            servingTeam = 1 - servingTeam;
            serverNumber = 1;
            server = rightPlayer[servingTeam];
            return RallyResult.SideOut;
        }

        public int Winner
        {
            get
            {
                if (padel) return score[0] >= target ? 0 : score[1] >= target ? 1 : -1;
                if (seven) return score[0] >= 7 ? 0 : score[1] >= 11 ? 1 : -1;
                for (int t = 0; t < 2; t++)
                    if (score[t] >= target && score[t] - score[1 - t] >= 2) return t;
                return -1;
            }
        }
    }
}
