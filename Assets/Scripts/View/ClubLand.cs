using UnityEngine;

namespace Pickle.View
{
    /// Đất hai bên câu lạc bộ: nền, hàng rào chạy theo mép đất đã mua, và lô kế tiếp đang rao bán.
    public partial class ClubView
    {
        const float Wide = 11.6f, PlotBack = 9.4f; ClubSign sign;
        public static float EdgeOf(int lots) => 19 + lots * Wide;
        static MeshKit Land(int land)
        {
            var k = new MeshKit(); for (int s = -1; s <= 1; s += 2)
            {
                int n = s > 0 ? Club.Right(land) : Club.Left(land); float e = EdgeOf(n); void F(float x0, float z0, float x1, float z1, float y, Color32 c) => Flat(k, Mathf.Min(x0 * s, x1 * s), z0, Mathf.Max(x0 * s, x1 * s), z1, y, c); void Row(float x0, float z0, float x1, float z1) => HedgeRow(k, x0 * s, z0, x1 * s, z1);
                if (n == 0) Row(19, -10.2f, 19, 14.9f); else { F(18.7f, -10.1f, e - 0.2f, PlotBack - 0.2f, 0.002f, H(0xCFC6B4)); Row(19, PlotBack, 19, 14.9f); Row(19, PlotBack, e, PlotBack); Row(e, -10.2f, e, PlotBack); Row(19, -10.2f, e, -10.2f); }
                if (land >= Club.Lots || (land % 2 == 0) != s > 0) continue;
                // lô kế tiếp: bãi đất trống có cọc, dây và biển dấu cộng
                float a = e + 0.9f, b = e + Wide - 0.6f; F(a, -9.6f, b, PlotBack - 0.6f, -0.012f, H(0xA9B070)); F(a + 0.7f, -8.9f, b - 0.7f, PlotBack - 1.3f, -0.006f, H(0xB9A878)); Vector3 C(int i) => new Vector3((i == 0 || i == 3 ? a : b) * s, 0, i < 2 ? -9.6f : PlotBack - 0.6f);
                for (int i = 0; i < 4; i++) { var p = C(i); var q = C((i + 1) % 4); k.color = H(0xF4F1E8); k.Rod(p, p + Vector3.up * 0.9f, 0.09f, 6); k.color = H(0xE5484D); k.Rod(p + Vector3.up * 0.75f, q + Vector3.up * 0.75f, 0.035f, 4); }
                float m = (a + b) / 2 * s; for (int i = -1; i <= 1; i += 2) Box(k, m + i * 1.3f, 0, -0.4f, 0.2f, 1.5f, 0.2f, H(0x8A6A48)); Box(k, m, 1.2f, -0.45f, 3.6f, 2.2f, 0.18f, H(0xF7B82C)); Box(k, m, 2.1f, -0.58f, 1.4f, 0.34f, 0.1f, H(0x1E2228)); Box(k, m, 1.57f, -0.58f, 0.34f, 1.4f, 0.1f, H(0x1E2228));
            }
            return k;
        }
        /// Cây mọc trong đất đã mua hoặc lô đang rao bán thì phải dọn đi.
        static bool Cleared(int land, float x, float z) { if (z < -11 || z > PlotBack + 1.6f) return false; int n = x > 0 ? Club.Right(land) : Club.Left(land); if (land < Club.Lots && (land % 2 == 0) == x > 0) n++; return Mathf.Abs(x) < EdgeOf(n) + 1; }
        static System.Collections.Generic.IEnumerable<Vector2> Masts(int lv, int land)
        {
            for (int i = 0; i < lv; i++) yield return Mast[i]; if (lv > 0) for (int i = 0; i < land; i++) yield return new Vector2((i % 2 == 0 ? 1 : -1) * (EdgeOf(i / 2 + 1) - 1.6f), 0.5f);
        }
        /// Tên và logo trên cổng; chưa đặt tên thì dùng tên chung.
        public void Brand(Club c) { if (!sign) sign = ClubSign.Create(transform); sign.Set(c, c.name == "" ? UI.Lang.T("My club") : c.name, decor[2]); }
    }
}
