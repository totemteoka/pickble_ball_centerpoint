using UnityEngine;

namespace Pickle
{
    /// Kích thước sân chuẩn (mét). Lưới ở z = 0, đội 0 đứng phía z âm (gần camera).
    public static class Court
    {
        public const float HalfW = 3.05f;
        public const float HalfL = 6.705f;
        public const float Kitchen = 2.13f;
        public const float NetSide = 0.914f;
        public const float NetMid = 0.86f;
        public const float PostX = 3.35f;
        public const float BallR = 0.037f;

        public static int SideSign(int team) => team == 0 ? -1 : 1;
        /// Hướng tay phải của đội khi quay mặt vào lưới.
        public static float RightX(int team) => team == 0 ? 1f : -1f;
        public static float NetHeight(float x) => Mathf.Lerp(NetMid, NetSide, Mathf.Clamp01(Mathf.Abs(x) / HalfW));

        /// Bóng chạm vạch tính là trong sân.
        public static bool InBounds(Vector3 p) => Mathf.Abs(p.x) <= HalfW + BallR && Mathf.Abs(p.z) <= HalfL + BallR;
        /// Từ giữa thân tới mũi giày: chạm vạch bếp cũng tính là trong bếp.
        public const float Foot = 0.22f;
        /// Chỗ đứng an toàn khi vô-lê: thân cách vạch thêm chút để cả bàn chân ở ngoài.
        public const float VolleyLine = Kitchen + 0.30f;
        public static bool InKitchen(Vector2 xz) => Mathf.Abs(xz.y) < Kitchen + Foot && Mathf.Abs(xz.x) <= HalfW + 0.12f;

        /// Ô nhận giao: chéo sân, sau vạch bếp; vạch bếp tính là lỗi.
        public static bool InServiceBox(Vector3 p, int recvTeam, bool recvRight)
        {
            if (!InBounds(p)) return false;
            if (Mathf.Sign(p.z) != SideSign(recvTeam) || Mathf.Abs(p.z) <= Kitchen + BallR) return false;
            float side = RightX(recvTeam) * (recvRight ? 1f : -1f);
            return p.x * side >= -BallR;
        }
    }
}
