using UnityEngine;

namespace Pickle
{
    /// Kích thước sân chuẩn (mét). Lưới ở z = 0, đội 0 đứng phía z âm (gần camera).
    public static class Court
    {
        /// Đang chơi thử padel: sân 10 × 20 m có kính và lưới thép bao quanh. Mỗi trận mới tự đặt lại.
        public static bool padel;
        public static float HalfW => padel ? 5f : 3.05f;
        public static float HalfL => padel ? 10f : 6.705f;
        /// Padel không có bếp: chỉ giữ người cách lưới một chút.
        public static float Kitchen => padel ? 0.6f : 2.13f;
        public static float NetSide => padel ? 0.92f : 0.914f;
        public static float NetMid => padel ? 0.88f : 0.86f;
        public static float PostX => padel ? 5.05f : 3.35f;
        /// Padel: vạch giao bóng cách lưới 6,95 m.
        public const float Service = 6.95f;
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
        public static float VolleyLine => Kitchen + 0.30f;
        public static bool InKitchen(Vector2 xz) => !padel && Mathf.Abs(xz.y) < Kitchen + Foot && Mathf.Abs(xz.x) <= HalfW + 0.12f;

        /// Ô nhận giao: chéo sân, sau vạch bếp; vạch bếp tính là lỗi.
        public static bool InServiceBox(Vector3 p, int recvTeam, bool recvRight)
        {
            if (!InBounds(p)) return false;
            if (Mathf.Sign(p.z) != SideSign(recvTeam) || (padel ? Mathf.Abs(p.z) > Service + BallR : Mathf.Abs(p.z) <= Kitchen + BallR)) return false;
            float side = RightX(recvTeam) * (recvRight ? 1f : -1f);
            return p.x * side >= -BallR;
        }
    }
}
