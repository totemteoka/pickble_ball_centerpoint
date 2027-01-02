using UnityEngine;
using Ring = Pickle.View.MeshKit.Ring;

namespace Pickle.View
{
    /// Sân padel: khung thép, kính hai đầu, lưới thép bên hông. Dựng lần đầu khi vào chơi thử, đặt gọn trong nhà thi đấu.
    public partial class BeachWorld
    {
        Transform cage;
        public void Padel(bool on)
        {
            if (on && !cage) BuildCage(); if (cage) cage.gameObject.SetActive(on); netTop.gameObject.SetActive(!on); Shader.SetGlobalFloat("_PkPadel", on ? 1 : 0);
            Shader.SetGlobalVector("_PkCourtA", on ? new Vector4(0.030f, 0.040f, 0.075f, 0) : CourtCol[venue, 0]); Shader.SetGlobalVector("_PkCourtB", on ? new Vector4(0.020f, 0.125f, 0.330f) : CourtCol[venue, 1]); Shader.SetGlobalVector("_PkCourtC", CourtCol[venue, 2]);
        }

        void BuildCage()
        {
            cage = new GameObject("Padel").transform; cage.SetParent(transform, false); var k = new MeshKit(); var glass = new MeshKit(); var shine = new MeshKit(); var mesh = new MeshKit(); glass.color = shine.color = mesh.color = Color.white; var steel = H(0x1B222E); var near = new MeshKit(); near.color = Color.white; var solid = k; var ghost = near;   // khung phía máy quay chỉ vẽ mờ để không che người chơi
            void Post(float x, float z, float h) { var q = z < -9 && Mathf.Abs(x) < 4.9f ? ghost : solid; if (q == solid) q.color = steel; q.Box(new Vector3(x, h / 2, z), new Vector3(0.08f, h, 0.08f)); }
            void Bar(Vector3 a, Vector3 b) { var q = a.z < -9 && b.z < -9 ? ghost : solid; if (q == solid) q.color = steel; q.Rod(a, b, 0.028f); }
            void Wire(Vector3 a, Vector3 b, float y0, float y1)
            {
                const float cell = 9; float L = (b - a).magnitude; int s = mesh.V(a + Vector3.up * y0, new Vector2(0, y0 * cell)); mesh.V(a + Vector3.up * y1, new Vector2(0, y1 * cell)); mesh.V(b + Vector3.up * y1, new Vector2(L * cell, y1 * cell)); mesh.V(b + Vector3.up * y0, new Vector2(L * cell, y0 * cell)); mesh.Quad(s, s + 1, s + 2, s + 3);
            }
            void Pane(Vector3 a, Vector3 b, float h)
            {
                glass.Face(a + Vector3.up * 0.03f, a + Vector3.up * h, b + Vector3.up * h, b + Vector3.up * 0.03f); Vector3 P(float u, float v) => Vector3.Lerp(a, b, u) + Vector3.up * (h * v);
                shine.Face(P(0.16f, 0.04f), P(0.52f, 0.97f), P(0.68f, 0.97f), P(0.32f, 0.04f)); shine.Face(P(0.42f, 0.04f), P(0.78f, 0.97f), P(0.83f, 0.97f), P(0.47f, 0.04f));   // vệt sáng chéo để nhìn ra là kính
            }
            for (int e = -1; e <= 1; e += 2)
            {
                float z = e * 10.04f; for (int i = 0; i <= 5; i++) Post(-5 + i * 2, z, 4); for (int i = 0; i < 5; i++) Pane(new Vector3(-5 + i * 2, 0, z), new Vector3(-3 + i * 2, 0, z), 3);
                Bar(new Vector3(-5, 3, z), new Vector3(5, 3, z)); Bar(new Vector3(-5, 4, z), new Vector3(5, 4, z)); if (e > 0) Wire(new Vector3(-5, 0, z), new Vector3(5, 0, z), 3, 4);
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * 5.04f; Vector3 A(float q) => new Vector3(x, 0, e * q); Pane(A(10), A(8), 3); Pane(A(8), A(6), 2); Post(x, e * 8, 4); Post(x, e * 6, 3); Post(x, e * 4, 3); Post(x, e * 2, 3); Post(x, e * 0.55f, 3);
                    Wire(A(10), A(8), 3, 4); Wire(A(8), A(6), 2, 3); Wire(A(6), A(0.55f), 0, 3); Vector3 U(float q, float y) => A(q) + Vector3.up * y;
                    Bar(U(10, 3), U(8, 3)); Bar(U(10, 4), U(8, 4)); Bar(U(8, 2), U(6, 2)); Bar(U(8, 3), U(0.55f, 3)); Bar(U(6, 0.04f), U(0.55f, 0.04f));
                }
            }
            for (int s = -1; s <= 1; s += 2) k.Rod(new Vector3(s * 5.04f, 3, -0.55f), new Vector3(s * 5.04f, 3, 0.55f), 0.028f);
            // lưới giữa: rộng hết sân, giữa võng 88 cm
            const int n = 30; for (int i = 0; i < n; i++)
            {
                float x0 = Mathf.Lerp(-5, 5, i / (float)n), x1 = Mathf.Lerp(-5, 5, (i + 1) / (float)n), y0 = Mid(x0), y1 = Mid(x1); k.color = H(0xF8F8F4); const float d = 0.014f, b = 0.06f;
                k.Face(new Vector3(x0, y0 - b, -d), new Vector3(x0, y0, -d), new Vector3(x1, y1, -d), new Vector3(x1, y1 - b, -d)); k.Face(new Vector3(x1, y1 - b, d), new Vector3(x1, y1, d), new Vector3(x0, y0, d), new Vector3(x0, y0 - b, d)); k.Face(new Vector3(x0, y0, -d), new Vector3(x0, y0, d), new Vector3(x1, y1, d), new Vector3(x1, y1, -d));
            }
            k.color = H(0xF2F2EE); k.Box(new Vector3(0, 0.44f, 0), new Vector3(0.05f, 0.88f, 0.018f)); k.color = steel; for (int s = -1; s <= 1; s += 2) k.Box(new Vector3(s * 4.98f, 0.5f, 0), new Vector3(0.07f, 1.0f, 0.07f));
            k.Spawn("Steel", Mats.Surf("props", 0.25f, 0.05f, 0.08f), cage);
            var net = new MeshKit(); net.color = Color.white; for (int i = 0; i < n; i++) { const float cell = 21; float x0 = Mathf.Lerp(-5, 5, i / (float)n), x1 = Mathf.Lerp(-5, 5, (i + 1) / (float)n); int a = net.V(new Vector3(x0, 0.03f, 0), new Vector2(x0 * cell, 0)); net.V(new Vector3(x0, Mid(x0) - 0.05f, 0), new Vector2(x0 * cell, Mid(x0) * cell)); net.V(new Vector3(x1, Mid(x1) - 0.05f, 0), new Vector2(x1 * cell, Mid(x1) * cell)); net.V(new Vector3(x1, 0.03f, 0), new Vector2(x1 * cell, 0)); net.Quad(a, a + 1, a + 2, a + 3); }
            net.Spawn("Net", Mats.Fx(1, new Color(0.03f, 0.05f, 0.07f, 0.80f)), cage, false);
            near.Spawn("Near", Mats.Fx(3, new Color(0.10f, 0.14f, 0.20f, 0.20f)), cage, false); mesh.Spawn("Wire", Mats.Fx(1, new Color(0.07f, 0.09f, 0.13f, 0.50f)), cage, false); glass.Spawn("Glass", Mats.Fx(3, new Color(0.55f, 0.80f, 0.95f, 0.07f)), cage, false); shine.Spawn("Shine", Mats.Fx(3, new Color(0.9f, 0.97f, 1f, 0.055f)), cage, false);
        }
        static float Mid(float x) => Mathf.Lerp(0.88f, 0.92f, Mathf.Abs(x) / 5);
    }
}
