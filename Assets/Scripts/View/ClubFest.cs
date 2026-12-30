using UnityEngine;
using UnityEngine.UI;
using Ring = Pickle.View.MeshKit.Ring;

namespace Pickle.View
{
    /// Hoạt động của câu lạc bộ dựng ngay trong khu sân: dây cờ, bóng bay, lò nướng, lâu đài hơi, bàn tiệc, sân khấu, pháo hoa; cùng biển tài trợ và học trò.
    public partial class ClubView
    {
        GameObject fest; int festOn = -1; float festT, shell; Transform[] puffs; Material[] lamps; SponsorSign ad; public System.Action bang; public bool pupil, pupilBusy; public int pupilName; public float beat = -1;   // beat: phách của bản nhạc đang vang, âm là không có nhạc
        const float FX = 11.6f, FZ = -9.2f; static readonly int[] Gay = { 0xE5484D, 0xF7B82C, 0x2F9BE0, 0x45B36B, 0xE77FA0 };
        /// Giờ dùng để tô trời: đêm nhạc và pháo hoa thì trời tối dần, xong lại sáng lên.
        float dusk; public float Sky(ClubLife life, float dt) { float to = life.fun == 5 ? 21 : life.fun == 4 ? 18.4f : 0; dusk = Mathf.MoveTowards(dusk, to > life.hour ? 1 : 0, dt * 0.7f); if (to > 0) duskTo = to; return Mathf.Lerp(life.hour, Mathf.Max(life.hour, duskTo), Mathf.SmoothStep(0, 1, dusk)); } float duskTo = 21;

        static void Balloon(MeshKit k, Vector3 p, float r, int i) { k.color = H(Gay[(i % 5 + 5) % 5]); k.Ellipsoid(p, new Vector3(r, r * 1.15f, r), 10, 7); }
        static void Cone(MeshKit k, Vector3 p, float r, float h, Color32 c) => k.Loft(new[] { new Ring(p + Vector3.up * h, 0.02f, 0.02f, c), new Ring(p, r, r, c) }, 10);
        static void Bunting(MeshKit k, float z, int style)
        {
            float[] x = { -17.2f, -5.25f, 5.25f, 17.2f }; foreach (float a in x) { k.color = H(0xF4F1E8); k.Rod(new Vector3(a, 0, z), new Vector3(a, 3.7f, z), 0.07f, 6); Balloon(k, new Vector3(a, 3.95f, z), 0.3f, style + (int)a); }
            for (int s = 0; s < 3; s++) { Vector3 P(float u) => new Vector3(Mathf.Lerp(x[s], x[s + 1], u), 3.65f - 0.9f * 4 * u * (1 - u), z); int n = 14; for (int i = 0; i < n; i++) { k.color = H(0xF4F1E8); k.Rod(P(i / (float)n), P((i + 1f) / n), 0.025f, 4); var m = P((i + 0.5f) / n); k.color = H(Gay[(i + style) % 5]); k.Box(m + Vector3.down * 0.24f, new Vector3(0.46f, 0.42f, 0.04f), Quaternion.Euler(-14, 0, 0)); } }
        }
        static MeshKit Props3D(int f)
        {
            var k = new MeshKit(); var W = H(0xF4F1E8); var dark = H(0x24282E); Bunting(k, -7.0f, f); Bunting(k, 8.15f, f + 2);
            if (f == 0)
            {   // cổng bóng bay và quả bóng khổng lồ
                for (int i = 0; i <= 26; i++) { float a = Mathf.PI * i / 26; Balloon(k, new Vector3(-Mathf.Cos(a) * 4.7f, 0.3f + Mathf.Sin(a) * 4.9f, -10.1f + (i % 2) * 0.25f), 0.42f, i); }
                var c = new Vector3(FX, 1.5f, FZ); k.color = H(0xF6DC2E); k.Ellipsoid(c, Vector3.one * 1.5f, 22, 16); k.color = H(0xC79A10); for (int i = 0; i < 40; i++) { float y = 1 - 2 * (i + 0.5f) / 40, r = Mathf.Sqrt(1 - y * y), a = i * 2.39996f; k.Ellipsoid(c + new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r) * 1.45f, Vector3.one * 0.13f, 7, 5); }
                Box(k, FX, 0, FZ, 1.5f, 0.3f, 1.5f, H(0xE5484D));
            }
            else if (f == 1)
            {   // ba lò nướng và bàn đồ ăn
                for (int i = 0; i < 3; i++) { float x = FX - 3.6f + i * 2.4f; for (int s = -1; s <= 1; s += 2) Box(k, x + s * 0.6f, 0, FZ, 0.1f, 0.75f, 0.6f, dark); Box(k, x, 0.7f, FZ, 1.6f, 0.4f, 0.85f, H(0xC8382C)); Box(k, x, 1.1f, FZ, 1.45f, 0.05f, 0.72f, dark); for (int j = 0; j < 4; j++) { k.color = H(j % 2 == 0 ? 0x9A4A22 : 0xD98E3A); k.Ellipsoid(new Vector3(x - 0.5f + j * 0.34f, 1.2f, FZ), new Vector3(0.13f, 0.08f, 0.27f), 8, 5); } }
                Box(k, FX + 4.1f, 0, FZ, 2.0f, 0.8f, 0.95f, W); for (int i = 0; i < 8; i++) { k.color = H(new[] { 0xE8A84A, 0xE5484D, 0x6BA544, 0xF6DC2E }[i % 4]); k.Ellipsoid(new Vector3(FX + 3.35f + i % 4 * 0.5f, 0.92f, FZ - 0.22f + i / 4 * 0.44f), new Vector3(0.17f, 0.14f, 0.17f), 8, 6); } Shade(k, FX + 4.1f, FZ, 2.6f, 1.5f, H(0xE5484D), W);
            }
            else if (f == 2)
            {   // lâu đài hơi
                Box(k, FX, 0.02f, FZ, 5.6f, 0.55f, 1.6f, H(0x2F9BE0)); for (int i = 0; i < 9; i++) { k.color = H(i % 2 == 0 ? 0xF7B82C : 0xE5484D); k.Ellipsoid(new Vector3(FX - 2.5f + i * 0.625f, 0.35f, FZ - 0.78f), new Vector3(0.34f, 0.34f, 0.2f), 10, 7); k.color = H(i % 2 == 0 ? 0xE5484D : 0xF7B82C); k.Tube(new[] { new Vector3(FX - 2.5f + i * 0.625f, 0.5f, FZ + 0.62f), new Vector3(FX - 2.5f + i * 0.625f, 1.75f, FZ + 0.62f) }, _ => 0.33f, 9); }
                for (int s = 0; s < 4; s++) { var p = new Vector3(FX + (s < 2 ? -2.75f : 2.75f), 0, FZ + (s % 2 == 0 ? -0.6f : 0.6f)); k.color = H(0x7A4A8C); k.Tube(new[] { p, p + Vector3.up * 2.3f }, _ => 0.42f, 12); Cone(k, p + Vector3.up * 2.25f, 0.56f, 1.0f, H(0xF7B82C)); Box(k, p.x + 0.25f, 3.3f, p.z, 0.5f, 0.3f, 0.04f, H(0xE5484D)); }
            }
            else if (f == 3)
            {   // bàn tiệc dài có bánh kem và quà
                Box(k, FX, 0, FZ, 5.6f, 0.78f, 1.0f, W); Box(k, FX, 0.78f, FZ, 5.8f, 0.05f, 1.15f, H(0xE77FA0)); var c = new Vector3(FX, 0.83f, FZ); for (int t = 0; t < 3; t++) { float r = 0.62f - t * 0.18f; var y = c + Vector3.up * t * 0.34f; var q = H(t == 1 ? 0xF7B8CB : 0xFFF6EA); k.Loft(new[] { new Ring(y + Vector3.up * 0.34f, 0.01f, 0.01f, q), new Ring(y + Vector3.up * 0.34f, r, r, q), new Ring(y, r, r, q) }, 18); } for (int i = 0; i < 3; i++) { Box(k, c.x - 0.15f + i * 0.15f, 1.85f, FZ, 0.05f, 0.25f, 0.05f, H(Gay[i])); k.color = H(0xFFD24A); k.Ellipsoid(new Vector3(c.x - 0.15f + i * 0.15f, 2.17f, FZ), new Vector3(0.05f, 0.08f, 0.05f), 6, 5); }
                for (int i = 0; i < 4; i++) { float x = FX + (i < 2 ? -2.3f + i * 0.9f : 1.4f + (i - 2) * 0.9f); Box(k, x, 0.83f, FZ, 0.5f, 0.4f, 0.5f, H(Gay[i])); Box(k, x, 0.83f, FZ, 0.12f, 0.43f, 0.53f, W); }
                for (int s = -1; s <= 1; s += 2) for (int i = 0; i < 5; i++) { var p = new Vector3(FX + s * 3.6f + (i % 3 - 1) * 0.42f, 2.6f + i / 2 * 0.5f, FZ + (i % 2 - 0.5f) * 0.5f); k.color = W; k.Rod(new Vector3(FX + s * 3.6f, 0.1f, FZ), p, 0.015f, 3); Balloon(k, p, 0.38f, i + s); }
            }
            else if (f == 4)
            {   // sân khấu, loa, trống
                Box(k, FX, 0, FZ, 6.4f, 0.5f, 1.7f, H(0x3A2F4A)); Box(k, FX, 0.5f, FZ, 6.4f, 0.04f, 1.7f, H(0x8A5A3A)); for (int s = -1; s <= 1; s += 2) { k.color = H(0xAEB6BF); k.Rod(new Vector3(FX + s * 3.05f, 0.5f, FZ + 0.7f), new Vector3(FX + s * 3.05f, 3.7f, FZ + 0.7f), 0.08f, 6); Box(k, FX + s * 2.7f, 0.54f, FZ - 0.2f, 0.75f, 1.35f, 0.65f, dark); for (int i = 0; i < 2; i++) { k.color = H(0x6B7785); k.Ellipsoid(new Vector3(FX + s * 2.7f, 0.9f + i * 0.62f, FZ - 0.54f), new Vector3(0.24f, 0.24f, 0.05f), 12, 6); } }
                k.color = H(0xAEB6BF); k.Rod(new Vector3(FX - 3.05f, 3.65f, FZ + 0.7f), new Vector3(FX + 3.05f, 3.65f, FZ + 0.7f), 0.08f, 6); k.color = H(0xE5484D); k.Tube(new[] { new Vector3(FX + 1.0f, 0.9f, FZ - 0.05f), new Vector3(FX + 1.0f, 0.9f, FZ + 0.35f) }, _ => 0.36f, 14); k.color = H(0xF7B82C); for (int s = -1; s <= 1; s += 2) k.Ellipsoid(new Vector3(FX + 1.0f + s * 0.5f, 1.45f, FZ + 0.1f), new Vector3(0.27f, 0.03f, 0.27f), 12, 4);
            }
            else for (int i = 0; i < 5; i++) { float x = FX - 2.4f + i * 1.2f; Box(k, x, 0, FZ, 0.8f, 0.35f, 0.8f, H(0x8A6A48)); for (int j = 0; j < 4; j++) { var p = new Vector3(x - 0.2f + j % 2 * 0.4f, 0.35f, FZ - 0.2f + j / 2 * 0.4f); k.color = H(Gay[(i + j) % 5]); k.Tube(new[] { p, p + Vector3.up * 0.6f }, _ => 0.11f, 8); Cone(k, p + Vector3.up * 0.58f, 0.15f, 0.26f, W); } }
            return k;
        }
        void Festival(ClubLife life, float dt)
        {
            if (life.fun != festOn)
            {
                if (fest) { foreach (var f in fest.GetComponentsInChildren<MeshFilter>()) Destroy(f.sharedMesh); Destroy(fest); } fest = null; puffs = null; lamps = null; festOn = life.fun; festT = 0; shell = 0.6f; if (festOn < 0) return;
                fest = Props3D(festOn).Spawn("fest", Props, transform);
                if (festOn == 1) { puffs = new Transform[9]; var k = new MeshKit { color = H(0xE9EAEC) }; k.Ellipsoid(Vector3.zero, Vector3.one * 0.3f, 9, 7); for (int i = 0; i < 9; i++) puffs[i] = k.Spawn("smoke", Mats.Surf("clubsmoke", 0.02f, 0, 0), fest.transform, false).transform; }
                if (festOn == 4) { lamps = new Material[5]; for (int i = 0; i < 5; i++) { var k = new MeshKit { color = H(0xFFFFFF) }; k.Ellipsoid(new Vector3(FX - 2.4f + i * 1.2f, 3.4f, FZ + 0.6f), Vector3.one * 0.24f, 9, 7); lamps[i] = Mats.Fx(3, Color.white, true); k.Spawn("lamp", lamps[i], fest.transform, false); } }
            }
            if (festOn < 0) return; festT += dt; float s = festT > 0.7f ? 1 : 1 + Mathf.Sin(festT * 14) * 0.12f * (1 - festT / 0.7f); fest.transform.localScale = new Vector3(1, s, 1); float now = Time.time;
            void Man(int id, float x, float z, float h, float yaw, MiniCrowd.Act a, float speed = 0) => crowd.Add(id, new MiniCrowd.Pose { at = new Vector3(x, h, z), yaw = yaw, act = a, swing = 9, speed = speed });
            if (festOn == 1) { for (int i = 0; i < puffs.Length; i++) { float u = Mathf.Repeat(now * 0.45f + i / 9f, 1); puffs[i].localPosition = new Vector3(FX - 3.6f + i % 3 * 2.4f + Mathf.Sin(now + i * 2) * 0.15f + u * 0.7f, 1.3f + u * 2.4f, FZ + 0.1f); puffs[i].localScale = Vector3.one * (0.25f + 1.1f * u) * Mathf.Clamp01((1 - u) * 3); } for (int i = 0; i < 2; i++) Man(9011 + i, FX - 2.4f + i * 2.4f, FZ + 0.35f, 0, 180, MiniCrowd.Act.Wave); }
            if (festOn == 2) for (int i = 0; i < 3; i++) Man(8903 + i, FX - 1.5f + i * 1.5f, FZ - 0.1f, 0.57f + Mathf.Abs(Mathf.Sin(now * 4 + i * 1.3f)) * 0.8f, 180 + 40 * Mathf.Sin(now + i * 2), MiniCrowd.Act.Cheer);
            if (festOn == 3) for (int i = 0; i < 4; i++) Man(8910 + i, FX - 2.4f + i * 1.6f, FZ + 0.95f, 0, 180, MiniCrowd.Act.Cheer);
            if (festOn == 4) { float bt = beat >= 0 ? beat : now * 1.9f, hop = Mathf.Abs(Mathf.Sin(bt * Mathf.PI)); Man(8921, FX - 0.5f, FZ - 0.35f, 0.54f + 0.10f * hop, 180, MiniCrowd.Act.Wave); Man(9014, FX - 1.6f, FZ + 0.05f, 0.54f + 0.16f * hop, 165, MiniCrowd.Act.Angry); Man(9015, FX + 1.0f, FZ + 0.45f, 0.54f, 180, MiniCrowd.Act.Cheer); for (int i = 0; i < 5; i++) { float p = (i + (int)bt) % 2 == 0 ? Mathf.Exp(-3.2f * Mathf.Repeat(bt, 1)) : 0; var c = Color.HSVToRGB(Mathf.Repeat((int)bt * 0.13f + i * 0.2f, 1), 0.65f, 1) * (0.6f + 3.4f * p); c.a = 1; lamps[i].color = c; } }
            if (festOn == 5 && life.funLeft > 8 && (shell -= dt) <= 0) { shell = 6.5f; var h = new GameObject("sky"); h.transform.SetParent(transform, false); h.transform.localPosition = new Vector3(0, -1, -33); h.transform.localScale = Vector3.one * 1.7f; Destroy(h, 12); Fireworks.Burst(h.transform, bang, 0.5f, 1.8f); }
        }
        /// Học trò tập cạnh huấn luyện viên; tập xong buổi thì đứng nghỉ.
        void Pupil(float now) { if (pupil) crowd.Add(MiniCrowd.PupilId + pupilName, new MiniCrowd.Pose { at = new Vector3(15.1f, 0, 9.9f), yaw = pupilBusy ? -20 : 180, act = pupilBusy ? MiniCrowd.Act.Play : MiniCrowd.Act.Stand, swing = Mathf.Repeat(now, 1.6f) }); }
        public void Ad(Club c) { if (!ad) ad = SponsorSign.Create(transform); ad.gameObject.SetActive(c.deal != null); if (c.deal != null) ad.Set(Club.Sponsors[c.deal.who]); }
    }

    /// Biển nhà tài trợ treo trên hàng rào phía đường.
    public class SponsorSign : MonoBehaviour
    {
        Image back, icon; Text title;
        public static SponsorSign Create(Transform parent)
        {
            var c = new GameObject("Ad", typeof(Canvas), typeof(CanvasScaler)); var s = c.AddComponent<SponsorSign>(); c.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace; c.GetComponent<CanvasScaler>().dynamicPixelsPerUnit = 3; var r = (RectTransform)c.transform; r.SetParent(parent, false); r.sizeDelta = new Vector2(620, 130); r.localScale = Vector3.one * 0.01f; r.localPosition = new Vector3(-11, 1.35f, -10.85f);
            RectTransform N<T>(string n, Vector2 at, Vector2 size, out T t) where T : Component { t = new GameObject(n, typeof(RectTransform)).AddComponent<T>(); var q = (RectTransform)t.transform; q.SetParent(r, false); q.anchoredPosition = at; q.sizeDelta = size; return q; }
            N<Image>("edge", Vector2.zero, new Vector2(640, 150), out var e); e.sprite = UI.Hud.Sp("round"); e.type = Image.Type.Sliced; e.pixelsPerUnitMultiplier = 0.8f; N("back", Vector2.zero, new Vector2(620, 130), out s.back); s.back.sprite = e.sprite; s.back.type = Image.Type.Sliced; s.back.pixelsPerUnitMultiplier = 0.8f; N("icon", new Vector2(-245, 0), new Vector2(90, 90), out s.icon);
            N("name", new Vector2(50, 0), new Vector2(470, 110), out s.title); s.title.font = Resources.Load<Font>("Fonts/PickleWide"); s.title.alignment = TextAnchor.MiddleCenter; s.title.resizeTextForBestFit = true; s.title.resizeTextMinSize = 20; s.title.resizeTextMaxSize = 70; s.title.color = Color.white; return s;
        }
        public void Set(Club.Sponsor p) { back.color = MeshKit.Hex(p.color); icon.sprite = UI.Hud.Sp(p.icon); title.text = p.name; }
    }
}
