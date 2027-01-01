using System.Collections.Generic;
using UnityEngine;
using Ring = Pickle.View.MeshKit.Ring;

namespace Pickle.View
{
    public enum Hat { None, Cap, Band, Conical, Santa, Beanie, Visor, Back, Bucket, Pickle, Crown, Cat, Bunny, Flower }   // từ Crown trở đi: tóc để lộ như không mũ
    public enum Hair { Short, Pony, Bun, Bob, Twin, Afro, Mohawk, Bald, Curls }

    public class Look
    {
        public int skin = 0xD9A07A, hair = 0x1E1612, shirt = 0xC02A2C, shirt2 = 0x8E1C20, pants = 0x24262C, shoe = 0xE9E9E6, shoe2 = 0xC8302C, hatCol = 0xF2F0EA, emblem = -1;
        public Hat hat; public Hair hairStyle; public bool skirt, longPants, longSleeve; public float height = 1f, bulk = 1f; public int style, cut, shoeModel, print = -1, extra = -1, art = 103, sock = 0xF3F3EE, eye = 0x4A2A1A, beard, freckles; /// nét riêng: hàm vuông, mắt to, mũi to, mày dày, cằm dài, má đầy
        public float jaw, eyes, nose = 1, brow = 1, chin, cheek; public bool Bare => hat == Hat.None || hat >= Hat.Crown; public bool Open => Bare || hat == Hat.Band || hat == Hat.Visor;   // kiểu áo (0 trơn, 1 polo, 2 kẻ ngực, 3 vai khác màu) và kiểu tóc nam
    }

    /// Dựng cơ thể người có xương từ các vành loft. Tư thế gốc: đứng thẳng, tay xuôi, mặt nhìn +Z.
    public static partial class HumanBuilder
    {
        public const int Hips = 0, Spine = 1, Chest = 2, Neck = 3, Head = 4, UaL = 5, FaL = 6, HaL = 7, UaR = 8, FaR = 9, HaR = 10, ThL = 11, ShL = 12, FtL = 13, ThR = 14, ShR = 15, FtR = 16, Po1 = 17, Po2 = 18, Skirt = 19;
        public static readonly Vector3[] Bind =
        {
            new Vector3(0, 0.95f, 0), new Vector3(0, 1.07f, 0), new Vector3(0, 1.24f, -0.005f), new Vector3(0, 1.47f, -0.01f), new Vector3(0, 1.545f, 0.005f),
            new Vector3(-0.182f, 1.405f, -0.005f), new Vector3(-0.182f, 1.125f, -0.005f), new Vector3(-0.182f, 0.870f, -0.005f),
            new Vector3(0.182f, 1.405f, -0.005f), new Vector3(0.182f, 1.125f, -0.005f), new Vector3(0.182f, 0.870f, -0.005f),
            new Vector3(-0.092f, 0.91f, 0), new Vector3(-0.092f, 0.495f, 0), new Vector3(-0.092f, 0.085f, 0),
            new Vector3(0.092f, 0.91f, 0), new Vector3(0.092f, 0.495f, 0), new Vector3(0.092f, 0.085f, 0),
            new Vector3(0, 1.69f, -0.105f), new Vector3(0, 1.57f, -0.15f), new Vector3(0, 1.0f, 0),
        };
        /// Váy chia thành các mảnh quanh hông, mỗi mảnh một xương bản lề ở cạp để đùi nhấc tới đâu vải phủ lên tới đó.
        public const int Panel = 20, Panels = 12; public static Vector3 Around(int k) => new Vector3(Mathf.Cos(k * Mathf.PI * 2 / Panels), 0, Mathf.Sin(k * Mathf.PI * 2 / Panels));
        public static Vector3 Hinge(int k) { var u = Around(k); return new Vector3(u.x * 0.142f, 0.985f, u.z * 0.117f); }
        const float FemHead = 0.038f, FemShoulder = 0.152f, FemSize = 1.32f, ManSize = 1.34f, ManHead = 0.020f, ManShoulder = 0.196f;   // vai nữ hẹp, vai nam rộng và cổ ngắn, dày hơn
        static readonly int[] Parent = { -1, 0, 1, 2, 3, 2, 5, 6, 2, 8, 9, 0, 11, 12, 0, 14, 15, 4, 17, 0 };

        public static SkinnedMeshRenderer Build(Look L, Transform root, out Transform[] bones)
        {
            Shape(L); bones = new Transform[Bind.Length + (L.skirt ? Panels : 0)];
            for (int i = 0; i < Bind.Length; i++)
            {
                bones[i] = new GameObject("b" + i).transform;
                bones[i].SetParent(Parent[i] < 0 ? root : bones[Parent[i]], false);
                var at = Bind[i]; if (i >= UaL && i <= HaR) at.x = Mathf.Sign(at.x) * (L.skirt ? FemShoulder : ManShoulder); if (i == Head || i == Po1 || i == Po2) at = OnHead(at, L.skirt);
                bones[i].position = root.TransformPoint(at);
                bones[i].rotation = root.rotation;
            }
            for (int i = Bind.Length; i < bones.Length; i++) { bones[i] = new GameObject("b" + i).transform; bones[i].SetParent(bones[Skirt], false); bones[i].position = root.TransformPoint(Hinge(i - Panel)); bones[i].rotation = root.rotation * Quaternion.LookRotation(Around(i - Panel)); }
            var k = new MeshKit();
            Color32 skin = MeshKit.Hex(L.skin), sh = MeshKit.Hex(L.shirt), sh2 = MeshKit.Hex(L.shirt2), pa = MeshKit.Hex(L.pants), hair = MeshKit.Hex(L.hair);
            Color32 skinD = Color32.Lerp(skin, MeshKit.Hex(0x6A3420), 0.22f), paD = Color32.Lerp(pa, Color.black, 0.25f);
            float B = L.bulk; bool fem = L.skirt, printed = L.print >= 0; if (printed) sh = Color.white;
            BoneWeight O(int b) => MeshKit.One(b); BoneWeight M(int a, int b, float x) => MeshKit.Mix(a, b, x);
            Vector3 P(float x, float y, float z) => new Vector3(x, y, z);

            // --- thân áo
            float wa = fem ? 0.125f : 0.147f, ch = (fem ? 0.158f : 0.190f) * B;
            Color32 yoke = L.style == 3 ? sh2 : sh, hoop = L.style == 2 ? sh2 : sh;
            var torso = fem ? new List<Ring>
            {   // áo ôm, cổ rộng, thắt eo, nhét trong váy
                new Ring(P(0,1.450f,-0.006f), 0.092f, 0.072f, sh2, O(Chest)),
                new Ring(P(0,1.440f,-0.006f), 0.106f, 0.079f, sh2, O(Chest)),
                new Ring(P(0,1.438f,-0.006f), 0.108f, 0.080f, yoke, O(Chest)),
                new Ring(P(0,1.416f,-0.006f), 0.136f, 0.090f, yoke, O(Chest)),
                new Ring(P(0,1.372f,-0.001f), 0.141f, 0.101f, yoke, O(Chest), 0.06f),
                new Ring(P(0,1.370f,-0.001f), 0.141f, 0.101f, hoop, O(Chest), 0.06f),
                new Ring(P(0,1.327f,0.010f), 0.138f, 0.114f, hoop, O(Chest), 0.05f),
                new Ring(P(0,1.325f,0.010f), 0.137f, 0.114f, sh, O(Chest), 0.05f),
                new Ring(P(0,1.285f,0.012f), 0.133f, 0.113f, sh, M(Chest,Spine,0.1f)),
                new Ring(P(0,1.235f,0.004f), 0.120f, 0.096f, sh, M(Chest,Spine,0.4f)),
                new Ring(P(0,1.170f,0), 0.106f, 0.084f, sh, M(Chest,Spine,0.75f)),
                new Ring(P(0,1.115f,0), 0.101f, 0.081f, sh, M(Spine,Hips,0.25f)),
                new Ring(P(0,1.060f,0), 0.107f, 0.087f, sh, M(Spine,Hips,0.65f)),
                new Ring(P(0,1.000f,0), 0.122f, 0.100f, sh, O(Hips)),
                new Ring(P(0,0.950f,0), 0.130f, 0.105f, sh, O(Hips)),
            } : new List<Ring>
            {
                new Ring(P(0,1.462f,-0.010f), 0.074f, 0.068f, sh2, O(Chest)){ q = Quaternion.Euler(15,0,0) },
                new Ring(P(0,1.473f,-0.010f), 0.079f, 0.073f, sh2, O(Chest)){ q = Quaternion.Euler(15,0,0) },
                new Ring(P(0,1.467f,-0.010f), 0.090f, 0.080f, sh2, O(Chest)){ q = Quaternion.Euler(13,0,0) },
                new Ring(P(0,1.465f,-0.010f), 0.092f, 0.081f, yoke, O(Chest)){ q = Quaternion.Euler(13,0,0) },
                new Ring(P(0,1.455f,-0.011f), 0.120f*B, 0.090f, yoke, O(Chest)){ q = Quaternion.Euler(7,0,0) },
                new Ring(P(0,1.439f,-0.012f), 0.153f*B, 0.097f, yoke, O(Chest)){ q = Quaternion.Euler(3,0,0) },
                new Ring(P(0,1.416f,-0.011f), 0.178f*B, 0.103f*B, yoke, O(Chest)),
                new Ring(P(0,1.372f,-0.010f), ch+0.010f, 0.118f*B, yoke, O(Chest), 0.08f),
                new Ring(P(0,1.370f,-0.010f), ch+0.010f, 0.118f*B, hoop, O(Chest), 0.08f),
                new Ring(P(0,1.322f,-0.002f), ch+0.001f, 0.128f*B, hoop, O(Chest), 0.08f),
                new Ring(P(0,1.320f,fem?0.006f:-0.002f), ch, (fem?0.124f:0.128f)*B, sh, O(Chest), 0.08f),
                new Ring(P(0,1.250f,0), ch-0.010f, 0.116f*B, sh, M(Chest,Spine,0.3f), 0.06f),
                new Ring(P(0,1.170f,0), wa*B+0.004f, 0.106f*B, sh, M(Chest,Spine,0.75f)),
                new Ring(P(0,1.090f,0), wa*B, 0.102f*B, sh, M(Spine,Hips,0.35f)),
                new Ring(P(0,1.010f,0), wa*B+0.012f, 0.112f*B, sh, M(Spine,Hips,0.75f)),
                new Ring(P(0,0.930f,0), wa*B+0.022f, 0.122f*B, sh, O(Hips)),
                new Ring(P(0,0.900f,0), wa*B+0.024f, 0.124f*B, sh2, O(Hips)),
                new Ring(P(0,0.905f,0), wa*B+0.010f, 0.110f*B, sh2, O(Hips)),
            };
            var inked = new HashSet<int>(); int t0 = k.v.Count; void Print() { if (printed) for (int i = t0; i < k.v.Count; i++) { k.uv[i] = ShirtUv(k.v[i]); inked.Add(i); } }
            k.Loft(torso, 28, false, false); Print();
            // cổ
            if (fem) k.Loft(new[]
            {
                new Ring(P(0,1.58f,0.004f), 0.043f,0.047f, skinD, O(Head)), new Ring(P(0,1.535f,-0.002f), 0.0425f,0.046f, skinD, M(Neck,Head,0.55f)), new Ring(P(0,1.502f,-0.008f), 0.047f,0.049f, skin, O(Neck)),
                new Ring(P(0,1.478f,-0.010f), 0.066f,0.056f, skin, M(Neck,Chest,0.5f)), new Ring(P(0,1.458f,-0.009f), 0.080f,0.062f, skin, O(Chest)), new Ring(P(0,1.440f,-0.007f), 0.090f,0.070f, skin, O(Chest)), new Ring(P(0,1.420f,-0.006f), 0.096f,0.072f, skin, O(Chest)),
            }, 18, false, false);
            else k.Loft(new[] { new Ring(P(0,1.60f,0.004f), 0.050f,0.054f, skinD, O(Head)), new Ring(P(0,1.54f,-0.004f), 0.050f,0.054f, skinD, M(Neck,Head,0.5f)), new Ring(P(0,1.505f,-0.010f), 0.055f,0.058f, skin, O(Neck)), new Ring(P(0,1.478f,-0.011f), 0.068f,0.064f, skin, M(Neck,Chest,0.5f)), new Ring(P(0,1.452f,-0.009f), 0.074f,0.066f, skin, O(Chest)), new Ring(P(0,1.420f,-0.008f), 0.080f,0.070f, skin, O(Chest)) }, 20, false, false);
            if (!fem && L.style == 1) k.Loft(new[]
            {   // cổ áo polo bẻ
                new Ring(P(0,1.462f,-0.010f), 0.074f,0.069f, sh2, O(Chest)){ q = Quaternion.Euler(16,0,0) }, new Ring(P(0,1.498f,-0.013f), 0.070f,0.068f, sh2, M(Chest,Neck,0.4f)){ q = Quaternion.Euler(16,0,0) }, new Ring(P(0,1.502f,-0.013f), 0.074f,0.072f, sh2, M(Chest,Neck,0.4f)){ q = Quaternion.Euler(16,0,0) }, new Ring(P(0,1.468f,-0.010f), 0.103f,0.092f, sh2, O(Chest)){ q = Quaternion.Euler(13,0,0) }, new Ring(P(0,1.463f,-0.010f), 0.097f,0.086f, sh2, O(Chest)){ q = Quaternion.Euler(13,0,0) },
            }, 20, false, false);

            // --- tay
            for (int side = -1; side <= 1; side += 2)
            {
                int ua = side < 0 ? UaL : UaR, fa = ua + 1, ha = ua + 2; float x = (fem ? FemShoulder : ManShoulder) * side, z = -0.005f;
                float r = (fem ? 0.78f : 1.06f) * B;
                float slv = L.longSleeve ? 0.90f : fem ? 1.310f : 1.215f; bool cap = fem && !L.longSleeve;
                var a = cap ? new List<Ring>
                {
                    new Ring(P(side*0.088f,1.406f,z), 0.028f,0.048f, yoke, O(Chest)){ q = Quaternion.Euler(0,0,side*76) },
                    new Ring(P(side*0.120f,1.396f,z), 0.035f,0.051f, yoke, M(Chest,ua,0.35f)){ q = Quaternion.Euler(0,0,side*48) },
                    new Ring(P(x+side*0.001f,1.378f,z), 0.0390f,0.0500f, yoke, M(Chest,ua,0.75f)){ q = Quaternion.Euler(0,0,side*24) },
                    new Ring(P(x+side*0.004f,1.342f,z), 0.0425f,0.0475f, sh, O(ua)),
                } : new List<Ring>
                {
                    new Ring(P(side*0.112f,1.408f,z), 0.040f,0.060f, yoke, O(Chest)){ q = Quaternion.Euler(0,0,side*76) },
                    new Ring(P(side*0.158f,1.394f,z), 0.050f,0.070f, yoke, M(Chest,ua,0.35f)){ q = Quaternion.Euler(0,0,side*48) },
                    new Ring(P(x-side*0.004f,1.370f,z), 0.053f*r,0.067f*r, yoke, M(Chest,ua,0.75f)){ q = Quaternion.Euler(0,0,side*22) },
                    new Ring(P(x+side*0.004f,1.330f,z), 0.057f*r,0.066f*r, yoke, O(ua)),
                    new Ring(P(x,Mathf.Max(slv,1.24f),z), 0.059f*r,0.064f*r, yoke, O(ua)),
                };
                if (L.longSleeve)
                {
                    float lr = fem ? 0.86f : r; a.Add(new Ring(P(x,1.165f,z), 0.050f*lr,0.053f*lr, sh, M(ua,fa,0.15f))); a.Add(new Ring(P(x,1.125f,z), 0.049f*lr,0.052f*lr, sh, M(ua,fa,0.5f))); a.Add(new Ring(P(x,1.085f,z), 0.049f*lr,0.051f*lr, sh, M(ua,fa,0.85f))); a.Add(new Ring(P(x,1.02f,z), 0.048f*lr,0.048f*lr, sh, O(fa)));
                    a.Add(new Ring(P(x,slv,z), 0.044f,0.044f, sh, O(fa)));
                }
                a.Add(new Ring(P(x,slv-0.012f,z), cap?0.0445f:0.062f*r*(L.longSleeve?0.7f:1),cap?0.0480f:0.066f*r*(L.longSleeve?0.7f:1), sh2, O(L.longSleeve?fa:ua)));
                a.Add(new Ring(P(x,slv-0.006f,z), 0.046f*r*(L.longSleeve?0.7f:1),0.048f*r*(L.longSleeve?0.7f:1), sh2, O(L.longSleeve?fa:ua)));
                t0 = k.v.Count; k.Loft(a, 14, true, false); Print();
                if (L.longSleeve) k.Loft(new[] { new Ring(P(x,0.935f,z), 0.029f*r,0.027f*r, skin, O(fa)), new Ring(P(x,0.895f,z), 0.025f*r,0.022f*r, skin, M(fa,ha,0.2f)), new Ring(P(x,0.865f,z), 0.026f*r,0.022f*r, skin, O(ha)) }, 12, false, false);
                else k.Loft(new[]
                {
                    new Ring(P(x,1.36f,z), 0.047f*r,0.050f*r, skin, O(ua)), new Ring(P(x,1.26f,z), 0.047f*r,0.051f*r, skin, O(ua)),
                    new Ring(P(x,1.18f,z), 0.041f*r,0.043f*r, skin, M(ua,fa,0.10f)), new Ring(P(x,1.145f,z), 0.038f*r,0.040f*r, skin, M(ua,fa,0.32f)),
                    new Ring(P(x,1.125f,z), 0.038f*r,0.040f*r, skin, M(ua,fa,0.5f)), new Ring(P(x,1.105f,z), 0.039f*r,0.040f*r, skin, M(ua,fa,0.68f)),
                    new Ring(P(x,1.05f,z), 0.041f*r,0.040f*r, skin, O(fa)), new Ring(P(x,0.97f,z), 0.034f*r,0.033f*r, skin, O(fa)),
                    new Ring(P(x,0.895f,z), 0.025f*r,0.022f*r, skin, M(fa,ha,0.2f)), new Ring(P(x,0.865f,z), 0.026f*r,0.022f*r, skin, O(ha)),
                }, 12, false, false);
                // bàn tay: phải nắm trọn cán vợt (cán chạy dọc trục Y của tay, ngón trỏ gần mặt vợt nhất), trái thả lỏng, lòng bàn tay úp vào người
                k.bone = O(ha); k.color = skin; bool grip = side > 0; float hs = fem ? 0.90f : 1.06f; Vector3 H(float hx, float hy, float hz) => P(x + hx, 0.870f + hy, z + hz);
                if (grip)
                {
                    k.Ellipsoid(H(0, 0, 0), new Vector3(0.026f, 0.026f, 0.023f) * r, 10, 7);
                    k.Ellipsoid(H(0.002f, -0.062f, -0.013f), new Vector3(0.033f * hs, 0.052f, 0.0175f * hs), 12, 9);
                    for (int f = 0; f < 4; f++)
                    {
                        float fy = -0.104f + f * 0.0192f, fr = (f == 3 ? 0.0088f : 0.0100f) * hs, u = f == 3 ? 0.9f : 1;
                        k.Tube(new[] { H(-0.018f,fy+0.004f,-0.017f), H(-0.032f*u,fy+0.002f,-0.004f), H(-0.032f*u,fy,0.018f), H(-0.018f,fy-0.002f,0.033f), H(0.004f,fy-0.003f,0.036f), H(0.018f,fy-0.003f,0.028f) }, t => fr * (1 - 0.14f * t), 7);
                    }
                    k.Tube(new[] { H(0.016f,-0.030f,-0.010f), H(0.031f,-0.056f,0.004f), H(0.029f,-0.082f,0.024f), H(0.014f,-0.102f,0.040f), H(-0.002f,-0.112f,0.043f) }, t => (0.0135f - 0.0035f * t) * hs, 8);
                }
                else
                {
                    k.Loft(new[] { new Ring(H(0,0.004f,0), 0.022f*hs,0.026f*hs, skin, O(ha)), new Ring(H(0,-0.018f,0), 0.0205f*hs,0.031f*hs, skin, O(ha)), new Ring(H(0,-0.045f,0), 0.0185f*hs,0.038f*hs, skin, O(ha)), new Ring(H(0.001f,-0.070f,0), 0.0165f*hs,0.039f*hs, skin, O(ha)), new Ring(H(0.002f,-0.084f,0), 0.0125f*hs,0.036f*hs, skin, O(ha)) }, 12);
                    float[] len = { 0.92f, 1f, 0.94f, 0.76f };
                    for (int f = 0; f < 4; f++)
                    {
                        float fz = (0.0275f - f * 0.0184f) * hs, n = len[f] * hs, c = 1 + f * 0.18f;
                        k.Tube(new[] { H(0,-0.072f,fz), H(0.001f,-0.072f-0.026f*n,fz*1.03f), H(0.010f*c,-0.072f-0.049f*n,fz*1.02f), H(0.024f*c,-0.072f-0.066f*n,fz) }, t => (0.0100f - t * 0.0022f) * hs, 7);
                    }
                    k.Tube(new[] { H(0.002f,-0.022f,0.018f), H(0.006f,-0.046f,0.040f*hs), H(0.012f,-0.070f,0.049f*hs), H(0.018f,-0.090f,0.047f*hs) }, t => (0.0130f - 0.0036f * t) * hs, 7);
                }
                if (side < 0 && !L.longSleeve) { k.color = MeshKit.Hex(0xF4F4F0); k.Loft(new[] { new Ring(P(x,0.925f,z),0.031f*r,0.029f*r,k.color,O(fa)), new Ring(P(x,0.888f,z),0.029f*r,0.027f*r,k.color,O(fa)) }, 12); }
            }

            // --- hông + quần/váy
            var tight = Color32.Lerp(pa, MeshKit.Hex(0x1C2029), 0.82f);   // quần đùi thể thao tối màu mặc trong váy
            if (fem) k.Loft(new[]
            {
                new Ring(P(0,1.02f,0), 0.110f, 0.092f, tight, O(Hips)), new Ring(P(0,0.95f,0), 0.142f, 0.104f, tight, O(Hips)), new Ring(P(0,0.88f,-0.006f), 0.154f, 0.104f, tight, O(Hips)), new Ring(P(0,0.81f,0), 0.120f, 0.090f, tight, O(Hips)), new Ring(P(0,0.79f,0), 0.04f, 0.04f, tight, O(Hips)),
            }, 18);
            else k.Loft(new[]
            {
                new Ring(P(0,1.00f,0), wa*B, 0.100f*B, paD, O(Hips)), new Ring(P(0,0.93f,0), 0.160f*B, 0.114f*B, pa, O(Hips)),
                new Ring(P(0,0.86f,0), 0.166f*B, 0.116f*B, pa, O(Hips)), new Ring(P(0,0.815f,0), 0.128f*B, 0.100f*B, pa, O(Hips)), new Ring(P(0,0.775f,0), 0.070f, 0.076f, pa, O(Hips)), new Ring(P(0,0.755f,0), 0.030f, 0.045f, pa, O(Hips)),
            }, 18);
            if (L.skirt)
            {
                var pale = Color32.Lerp(pa, Color.white, 0.1f); int sk0 = k.v.Count;
                k.Loft(new[]
                {
                    new Ring(P(0,1.052f,0), 0.108f,0.088f, sh2, O(Hips)), new Ring(P(0,1.050f,0), 0.114f,0.094f, sh2, O(Hips)), new Ring(P(0,1.022f,0), 0.122f,0.101f, sh2, O(Hips)),
                    new Ring(P(0,1.018f,0), 0.124f,0.103f, pa, O(Hips)), new Ring(P(0,0.955f,0), 0.160f,0.130f, pale, O(Hips)){pleat=0.012f},
                    new Ring(P(0,0.865f,0), 0.202f,0.172f, pa, O(Skirt)){pleat=0.035f}, new Ring(P(0,0.765f,0), 0.250f,0.222f, pale, O(Skirt)){pleat=0.062f},
                    new Ring(P(0,0.768f,0), 0.232f,0.204f, paD, O(Skirt)){pleat=0.062f}, new Ring(P(0,0.88f,0), 0.175f,0.138f, paD, O(Hips)),
                }, 48, false, false);
                for (int i = sk0; i < k.v.Count; i++)
                {   // mỗi đỉnh bám hai mảnh váy kề nhau, sát cạp thì bám dần vào hông
                    float d = Mathf.InverseLerp(1.01f, 0.93f, k.v[i].y); if (d <= 0) continue; float a = (i - sk0) % 48 * Panels / 48f, u = a % 1; int n = (int)a;
                    k.w[i] = u < 0.5f ? new BoneWeight { boneIndex0 = Panel + n, weight0 = d * (1 - u), boneIndex1 = Panel + (n + 1) % Panels, weight1 = d * u, boneIndex2 = Hips, weight2 = 1 - d } : new BoneWeight { boneIndex0 = Panel + (n + 1) % Panels, weight0 = d * u, boneIndex1 = Panel + n, weight1 = d * (1 - u), boneIndex2 = Hips, weight2 = 1 - d };
                }
            }
            for (int side = -1; side <= 1; side += 2)
            {
                int th = side < 0 ? ThL : ThR, shn = th + 1, ft = th + 2; float x = 0.092f * side, r = (fem ? 0.88f : 1.07f) * B, rt = fem ? 0.98f : r;
                if (!L.longPants || L.skirt) k.Loft(new[]
                {
                    new Ring(P(x,fem?0.84f:0.76f,0), 0.060f*rt,0.068f*rt, skin, O(th)), new Ring(P(x,fem?0.77f:0.72f,0), 0.070f*rt,0.078f*rt, skin, O(th)),
                    new Ring(P(x,0.64f,0.004f), 0.063f*Mathf.Lerp(r,rt,0.5f),0.070f*Mathf.Lerp(r,rt,0.5f), skin, O(th)), new Ring(P(x,0.555f,0.006f), 0.053f*r,0.058f*r, skin, M(th,shn,0.12f)),
                    new Ring(P(x,0.52f,0.010f), 0.050f*r,0.056f*r, skin, M(th,shn,0.35f)), new Ring(P(x,0.490f,0.008f), 0.049f*r,0.054f*r, skin, M(th,shn,0.6f)),
                    new Ring(P(x,0.455f,0), 0.048f*r,0.051f*r, skin, M(th,shn,0.88f)), new Ring(P(x,0.38f,-0.014f), 0.054f*r,0.058f*r, skin, O(shn)),
                    new Ring(P(x,0.31f,-0.012f), 0.049f*r,0.053f*r, skin, O(shn)), new Ring(P(x,0.20f,-0.003f), 0.034f*r,0.037f*r, skin, O(shn)),
                    new Ring(P(x,0.12f,0), 0.031f*r,0.035f*r, skin, O(shn)), new Ring(P(x,0.06f,0), 0.034f*r,0.038f*r, skin, M(shn,ft,0.6f)),
                }, 14, false, false);
                if (L.skirt) k.Loft(new[]
                {
                    new Ring(P(x,0.86f,0), 0.058f,0.066f, tight, O(th)), new Ring(P(x,0.82f,0), 0.067f,0.075f, tight, O(th)), new Ring(P(x,0.77f,0), 0.0725f,0.0800f, tight, O(th)),
                    new Ring(P(x,0.725f,0.001f), 0.0700f,0.0775f, tight, O(th)), new Ring(P(x,0.727f,0.001f), 0.062f,0.070f, tight, O(th)),
                }, 16, false, false);
                if (!L.skirt)
                {
                    float hem = L.longPants ? 0.11f : 0.535f;
                    var p = new List<Ring>
                    {
                        new Ring(P(side*0.064f,0.915f,0), 0.070f*B,0.084f*B, pa, M(Hips,th,0.15f)), new Ring(P(side*0.084f,0.85f,0), 0.088f*B,0.106f*B, pa, M(Hips,th,0.55f)),
                        new Ring(P(x,0.78f,0), 0.092f*B,0.106f*B, pa, O(th)), new Ring(P(x,0.66f,0.002f), 0.086f*B,0.094f*B, pa, O(th)),
                    };
                    if (L.longPants) { p.Add(new Ring(P(x,0.56f,0.004f),0.074f,0.079f,pa,M(th,shn,0.12f))); p.Add(new Ring(P(x,0.52f,0.006f),0.071f,0.077f,pa,M(th,shn,0.35f))); p.Add(new Ring(P(x,0.49f,0.005f),0.070f,0.076f,pa,M(th,shn,0.6f))); p.Add(new Ring(P(x,0.455f,0),0.069f,0.074f,pa,M(th,shn,0.88f))); p.Add(new Ring(P(x,0.3f,-0.005f),0.066f,0.070f,pa,O(shn))); }
                    int hb = L.longPants ? shn : th;
                    p.Add(new Ring(P(x+side*0.003f,hem,0.004f), L.longPants?0.064f:0.086f,L.longPants?0.068f:0.090f, pa, O(hb)));
                    p.Add(new Ring(P(x+side*0.003f,hem+0.004f,0.004f), L.longPants?0.05f:0.070f,L.longPants?0.05f:0.074f, paD, O(hb)));
                    int leg0 = k.v.Count; k.Loft(p, 16, true, false);
                    for (int i = leg0; i < k.v.Count; i++)
                    {   // mặt trong đùi bám theo hông nên đứng dạng chân đáy quần vẫn liền
                        var q = k.v[i]; if (q.y < 0.70f || q.y > 0.80f) continue; k.w[i] = M(Hips, th, Mathf.Lerp(0.45f, 1, Mathf.Abs(q.x) / 0.10f));
                    }
                }
                // tất + giày
                Shoe(k, L, side, x, shn, ft, fem);
            }

            int hd0 = k.v.Count; parts.Clear(); BuildHead(k, L, skin, hair); var rest = k.v.GetRange(hd0, k.v.Count - hd0); MoreHats(k, L); HeadGear(k, L); for (int i = hd0; i < k.v.Count; i++) k.v[i] = OnHead(k.v[i], fem);
            BodyGear(k, L, fem);
            if (L.emblem >= 0)
            {   // huy hiệu tròn sau lưng áo
                void Disc(float r0, float r1, Color32 co, float off)
                {
                    k.color = co; k.bone = O(Chest); int s0 = k.v.Count;
                    for (int i = 0; i <= 28; i++) foreach (var rr in new[] { r0, r1 })
                    { float a = i * Mathf.PI * 2 / 28, px = Mathf.Cos(a) * rr, py = Mathf.Sin(a) * rr; float cz = -0.124f * B * Mathf.Sqrt(Mathf.Max(0.1f, 1 - px * px / (0.196f * 0.196f))) - off + Mathf.Max(0, py - 0.03f) * 0.18f; k.V(P(px, 1.300f + py, cz)); }
                    for (int i = 0; i < 28; i++) { int a = s0 + i * 2; k.Quad(a + 2, a + 3, a + 1, a); }
                }
                var e = MeshKit.Hex(L.emblem); Disc(0, 0.085f, e, 0.004f); Disc(0.058f, 0.068f, sh, 0.006f); Disc(0, 0.030f, sh, 0.006f); Disc(0, 0.012f, e, 0.008f);
            }

            var go = new GameObject("body", typeof(SkinnedMeshRenderer)); go.transform.SetParent(root, false);
            var smr = go.GetComponent<SkinnedMeshRenderer>();
            if (printed) for (int i = 0; i < k.uv.Count; i++) if (!inked.Contains(i)) k.uv[i] = Vector2.zero;   // hoa văn chỉ in lên áo, không dính ra tay và mặt
            var body = k.Build("human", bones, root); AddFaces(body, rest, hd0, fem); smr.sharedMesh = body; smr.bones = bones; smr.rootBone = bones[0];
            smr.localBounds = new Bounds(Vector3.zero, Vector3.one * 3.2f);
            var mat = Mats.Surf(printed ? "human" + L.print : "human", 0.16f, 0.10f, 0.05f, 0.75f, detailScale: 3f).Bare(); if (printed) mat.SetTexture("_BaseMap", ShirtArt(L.print, MeshKit.Hex(L.shirt), MeshKit.Hex(L.shirt2))); smr.sharedMaterial = mat;
            smr.quality = SkinQuality.Bone2; root.localScale = Vector3.one * L.height;
            return smr;
        }

        static float fJaw, fEyes, fNose, fChin, fCheek;
        static void Shape(Look L) { fJaw = L.jaw; fEyes = L.eyes; fNose = L.nose; fChin = L.chin; fCheek = L.cheek; }
        /// Hạ đầu xuống sát vai và phóng to quanh khớp cổ cho cân với thân; vùng mắt nở thêm theo từng người.
        static Vector3 OnHead(Vector3 p, bool fem)
        {
            if (p.z > 0.03f && fEyes != 0) { var c = new Vector2(Mathf.Sign(p.x) * 0.0325f, 1.6670f); var d = new Vector2(p.x, p.y) - c; d *= fEyes * Mathf.Exp(-d.sqrMagnitude / (0.026f * 0.026f)) * Mathf.Min(1, Mathf.Abs(p.x) / 0.016f); p.x += d.x; p.y += d.y; }
            if (fChin != 0) p.y -= 0.012f * fChin * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1.60f, 1.54f, p.y)) * Mathf.InverseLerp(-0.02f, 0.04f, p.z);
            var o = Bind[Head]; return o + (p - o) * (fem ? FemSize : ManSize) + Vector3.down * (fem ? FemHead : ManHead);
        }

        /// Hộp sọ: trán tròn, má đầy, hàm và cằm rõ; gáy thon vào cổ. d là hướng nhìn từ tâm đầu.
        static Vector3 HeadShape(Vector3 d, bool fem)
        {
            var c = new Vector3(0, 1.655f, 0.012f); float y = d.y, jaw = Mathf.InverseLerp(0.1f, -1f, y), kx = 1, kz = 1;
            if (y < 0) { float q = Mathf.Min(0.995f, -y), old = Mathf.Sqrt(1 - q * q); kx = Mathf.Pow(1 - Mathf.Pow(q, (fem ? 2.35f : 2.75f) + fJaw), 0.5f) / old; kz = Mathf.Lerp(1, Mathf.Pow(1 - Mathf.Pow(q, 3.3f), 0.46f) / old, Mathf.InverseLerp(0.42f, 0.70f, q)); }
            float side = fem ? 0.0775f * (1 - jaw * jaw * 0.42f) : 0.0775f * (1 - jaw * jaw * 0.34f); side += fCheek * 0.004f * Mathf.Exp(-Mathf.Pow((y + 0.28f) / 0.30f, 2));
            var r = new Vector3(side * kx, y > 0 ? 0.113f : 0.114f, (d.z > 0 ? (fem ? 0.092f : 0.094f) : 0.101f) * (1 - jaw * (d.z > 0 ? 0.11f : 0.44f)) * (d.z > 0 ? kz : 1));
            return c + Vector3.Scale(d, r) + new Vector3(0, 0, jaw * 0.012f);
        }
        static float Bump(float x, float y, float cx, float cy, float sx, float sy) { float a = (x - cx) / sx, b = (y - cy) / sy; return Mathf.Exp(-a * a - b * b); }
        /// Nặn nét mặt ngay trên lưới da: hốc mắt, gờ mày, sống mũi và cánh mũi, gò má, cằm.
        static Vector3 Sculpt(Vector3 p, bool fem)
        {
            if (p.z < 0.02f) return p; float x = Mathf.Abs(p.x), y = p.y, z = 0;
            z -= (fem ? 0.0050f : 0.0070f) * Bump(x, y, 0.033f, 1.667f, 0.020f, 0.014f); if (!fem) z += 0.0028f * Bump(x, y, 0.028f, 1.694f, 0.024f, 0.007f);
            z += 0.0022f * Bump(x, y, 0.050f, 1.640f, 0.016f, 0.013f) + (fem ? 0.0022f : 0.0042f) * Bump(x, y, 0, 1.562f, fem ? 0.014f : 0.022f, 0.012f) - 0.0022f * Bump(x, y, 0, 1.589f, 0.016f, 0.006f);
            const float tip = 1.6400f; float h = y > tip ? Mathf.Pow(Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1.6960f, tip, y)), fem ? 1.5f : 1.15f) : Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1.6265f, tip, y)), w = Mathf.Lerp(0.0062f, fem ? 0.0092f : 0.0112f, h) * Mathf.Lerp(1, fNose, 0.7f);
            z += (fem ? 0.0150f : 0.0175f) * fNose * h * Mathf.Exp(-x * x / (w * w)) + 0.0052f * fNose * Bump(x, y, fem ? 0.0095f : 0.0118f, 1.6355f, 0.0046f, 0.0055f);
            p.z += z; return p;
        }
        static float Ease(float a, float b, float v) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, v));
        /// Râu vẽ thẳng lên da: 1 râu dê, 2 râu quai nón, 3 râu lún phún.
        static float Beard(int kind, Vector3 p)
        {
            if (kind == 0 || p.z < -0.035f) return 0; float x = Mathf.Abs(p.x), y = p.y, lips = Bump(x, y, 0, 1.6065f, 0.026f, 0.0085f), tash = Mathf.Exp(-Mathf.Pow((y - 1.6200f + x * 0.16f) / 0.0058f, 2)) * Ease(0.032f, 0.020f, x);
            if (kind == 1) return Mathf.Clamp01(Mathf.Max(tash, Bump(x, y, 0, 1.574f, 0.021f, 0.016f) * 1.25f)) * (1 - Mathf.Clamp01(lips * 1.5f));
            float line = 1.594f + 0.056f * Mathf.Pow(Mathf.Clamp01(x / 0.074f), 2.6f); return Mathf.Clamp01(Mathf.Max(tash, Ease(line + 0.012f, line - 0.011f, y))) * (1 - Mathf.Clamp01(lips * 1.5f)) * Ease(-0.035f, 0.0f, p.z);
        }

        static void BuildHead(MeshKit k, Look L, Color32 skin, Color32 hair)
        {
            k.bone = MeshKit.One(Head);
            bool fem = L.skirt; const int seg = 60, rows = 48; int s0 = k.v.Count;
            // lưới dày ở phía mặt, thưa dần ra gáy
            Vector3 D(int i, int j) { float th = Mathf.PI * j / rows, u = i % seg / (float)seg * Mathf.PI * 2, ph = u - 0.55f * Mathf.Sin(u); return new Vector3(Mathf.Sin(th) * Mathf.Sin(ph), Mathf.Cos(th), Mathf.Sin(th) * Mathf.Cos(ph)); }
            Color32 lip = Color32.Lerp(skin, MeshKit.Hex(fem ? 0xCF3F55 : 0x9A3C36), fem ? 0.62f : 0.42f), blush = Color32.Lerp(skin, MeshKit.Hex(fem ? 0xF07A78 : 0xD06A50), fem ? 0.42f : 0.30f), low = Color32.Lerp(skin, MeshKit.Hex(0x6A3420), 0.30f);
            for (int j = 0; j <= rows; j++) for (int i = 0; i <= seg; i++)
            {
                var p = HeadShape(D(i, j), fem); float ax = Mathf.Abs(p.x); Color32 co = skin; if (p.z > 0.02f) { co = Color32.Lerp(co, blush, Mathf.Max(Bump(ax, p.y, 0.046f, 1.634f, 0.020f, 0.014f), 0.5f * Bump(ax, p.y, 0, 1.638f, 0.012f, 0.009f))); co = Color32.Lerp(co, low, (fem ? 0.45f : 0.30f) * Bump(ax, p.y, 0.034f, 1.682f, 0.019f, 0.007f)); }
                co = Color32.Lerp(co, low, 0.55f * Ease(1.560f, 1.543f, p.y)); float bd = Beard(L.beard, p); co = Color32.Lerp(co, hair, bd * (L.beard == 3 ? 0.24f : 0.74f)); k.color = co; p = Sculpt(p, fem); if (L.beard == 1 || L.beard == 2) p += (p - new Vector3(0, 1.64f, 0)).normalized * 0.0028f * bd; k.V(p);
            }
            for (int j = 0; j < rows; j++) for (int i = 0; i < seg; i++) { int a = s0 + j * (seg + 1) + i; k.Quad(a, a + seg + 1, a + seg + 2, a + 1); }
            Mark(k, Fp.Skin, 0, Vector3.zero, s0); k.color = skin;
            var white = MeshKit.Hex(0xFCFAF7); var eyeC = MeshKit.Hex(L.eye); var browC = Color32.Lerp(hair, MeshKit.Hex(0x5A3A2A), fem ? 0.35f : 0.10f);
            for (int s = -1; s <= 1; s += 2)
            {   // mắt to, lòng đen có viền và hai đốm sáng để nhìn từ xa vẫn có hồn
                float X = fem ? 0.0325f : 0.0315f, E = fem ? 1.24f : 1.20f; var c = new Vector3(s * X, 1.6665f, 0.0895f); var tilt = Quaternion.Euler(0, s * 16, 0);
                var er = Quaternion.Euler(0, s * 22, s * -8); k.color = skin; k.Ellipsoid(new Vector3(s * (fem ? 0.0790f : 0.0805f), 1.655f, 0.000f), fem ? new Vector3(0.0075f, 0.0215f, 0.0145f) : new Vector3(0.0090f, 0.0250f, 0.0165f), 12, 9, er); k.color = Color32.Lerp(blush, low, 0.45f); k.Ellipsoid(new Vector3(s * (fem ? 0.0835f : 0.0860f), 1.657f, 0.0035f), new Vector3(0.0045f, 0.0140f, 0.0085f), 10, 7, er);
                if (fem) { k.color = MeshKit.Hex(0xF3E2B0); k.Ellipsoid(new Vector3(s * 0.0795f, 1.626f, 0.006f), Vector3.one * 0.0052f, 8, 6); }
                int n = k.v.Count; k.color = white; k.Ellipsoid(c, new Vector3(0.0158f, fem ? 0.0118f : 0.0102f, 0.0080f) * E, 14, 10, tilt); Mark(k, Fp.Eye, s, c, n);
                n = k.v.Count; float ix = s * (X - 0.001f), r = (fem ? 0.0100f : 0.0092f) * E; k.color = Color32.Lerp(eyeC, MeshKit.Hex(0x100806), 0.55f); k.Ellipsoid(new Vector3(ix, 1.6665f, 0.0962f), new Vector3(r, r * 1.08f, 0.0040f), 14, 7); k.color = eyeC; k.Ellipsoid(new Vector3(ix, 1.6660f, 0.0974f), new Vector3(r * 0.80f, r * 0.86f, 0.0036f), 12, 6);
                k.color = MeshKit.Hex(0x0E0807); k.Ellipsoid(new Vector3(ix, 1.6665f, 0.0990f), new Vector3(r * 0.48f, r * 0.52f, 0.0028f), 10, 5); k.color = MeshKit.Hex(0xFFFFFF); k.Ellipsoid(new Vector3(ix + 0.0038f, 1.6712f, 0.1008f), new Vector3(0.0030f, 0.0033f, 0.0014f), 8, 5); k.Ellipsoid(new Vector3(ix - 0.0032f, 1.6622f, 0.1006f), new Vector3(0.0014f, 0.0015f, 0.0009f), 6, 4); Mark(k, Fp.Iris, s, c, n);
                n = k.v.Count; k.color = MeshKit.Hex(fem ? 0x1A100E : 0x2A1A14); k.Ellipsoid(new Vector3(s * (X + 0.0012f), fem ? 1.6822f : 1.6796f, 0.0920f), new Vector3(0.0188f * (fem ? 1.13f : 1.06f), fem ? 0.0034f : 0.0028f, 0.0080f), 12, 6, Quaternion.Euler(0, s * 18, s * 1)); if (fem) k.Ellipsoid(new Vector3(s * (X + 0.0195f), 1.6822f, 0.0845f), new Vector3(0.0062f, 0.0022f, 0.0040f), 8, 5, Quaternion.Euler(0, s * 30, s * 28)); Mark(k, Fp.Lash, s, new Vector3(s * X, 1.68f, 0.09f), n);
                n = k.v.Count; k.color = browC; var at = new Vector3(s * 0.0335f, fem ? 1.7035f : 1.6975f, 0.0905f); k.Ellipsoid(at, fem ? new Vector3(0.0120f, 0.0028f * L.brow, 0.0046f) : new Vector3(0.0140f, 0.0046f * L.brow, 0.0052f), 12, 6, Quaternion.Euler(0, s * 15, s * 9)); k.Ellipsoid(at + new Vector3(s * 0.0125f, -0.0006f, -0.0045f), fem ? new Vector3(0.0105f, 0.0023f * L.brow, 0.0042f) : new Vector3(0.0115f, 0.0036f * L.brow, 0.0048f), 10, 6, Quaternion.Euler(0, s * 30, s * -14)); Mark(k, Fp.Brow, s, at, n);
            }
            if (L.freckles > 0) for (int s = -1; s <= 1; s += 2) for (int i = 0; i < 5; i++) { k.color = Color32.Lerp(skin, MeshKit.Hex(0x8A4A2A), 0.55f); k.Ellipsoid(OnFace(s * (0.022f + 0.0065f * i), 1.640f + (i % 2) * 0.006f, 0.0002f, fem), new Vector3(0.0017f, 0.0017f, 0.0009f), 6, 4); }
            BuildMouth(k, fem);
            {   // môi: hai dải cong, khoé miệng thuộc môi trên
                int n = k.v.Count; float m = fem ? 1 : 1.12f; k.color = lip; k.Ellipsoid(new Vector3(0, 1.6085f, 0.0968f), new Vector3(0.0168f * m, fem ? 0.0037f : 0.0030f, 0.0068f), 16, 6); for (int s = -1; s <= 1; s += 2) k.Ellipsoid(new Vector3(s * 0.0165f * m, 1.6097f, 0.0935f), new Vector3(0.0064f, 0.0021f, 0.0050f), 8, 5, Quaternion.Euler(0, s * 16, s * 26)); Mark(k, Fp.LipU, 0, Vector3.zero, n);
                n = k.v.Count; k.Ellipsoid(new Vector3(0, 1.6030f, 0.0962f), new Vector3(0.0142f * m, fem ? 0.0044f : 0.0036f, 0.0068f), 16, 6); Mark(k, Fp.LipL, 0, Vector3.zero, n);
            }
            // tóc: vỏ phồng quanh sọ, chừa mặt
            // tóc luôn có, nón lá chụp bên ngoài
            bool afro = L.hairStyle == Hair.Afro, curls = L.hairStyle == Hair.Curls; if (L.hairStyle != Hair.Bald) HairShell(k, L, fem, hair);
            k.color = hair;
            MoreHair(k, L, fem, hair);
            if (fem && !afro && !curls)
            {   // tóc mai ôm mặt và mái lệch
                Vector3 On(float x, float y, float off) { var d = new Vector3(x, y, Mathf.Sqrt(Mathf.Max(0.02f, 1 - x * x - y * y))); return HeadShape(d, true) + d * off; }
                for (int s = -1; s <= 1; s += 2)
                {
                    float w = s < 0 ? 1f : 0.85f;
                    k.Tube(new[] { On(s * 0.70f, 0.60f, 0.004f), On(s * 0.88f, 0.30f, 0.008f), On(s * 0.93f, 0.02f, 0.009f), On(s * 0.93f, -0.20f, 0.010f), On(s * 0.90f, -0.38f, 0.011f) }, q => 0.0105f * w * (1 - 0.85f * q * q), 7);
                    k.Tube(new[] { On(s * 0.78f, 0.58f, 0.002f), On(s * 0.93f, 0.32f, 0.004f), On(s * 0.98f, 0.10f, 0.003f), On(s * 0.985f, -0.04f, 0.002f) }, q => 0.0140f * (1 - 0.55f * q), 7);
                }
                k.color = MeshKit.Hex(L.hatCol);
                if (L.hairStyle == Hair.Pony) k.Ellipsoid(new Vector3(0, 1.722f, -0.103f), new Vector3(0.023f, 0.023f, 0.012f), 10, 6);
                k.color = hair;
            }
            if (L.hairStyle == Hair.Pony && fem)
                k.Tube(new[] { new Vector3(0,1.716f,-0.082f), new Vector3(0,1.726f,-0.112f), new Vector3(0,1.722f,-0.138f), new Vector3(0,1.700f,-0.158f), new Vector3(0,1.66f,-0.168f), new Vector3(0,1.60f,-0.170f), new Vector3(0,1.53f,-0.167f), new Vector3(0,1.46f,-0.161f), new Vector3(0,1.40f,-0.154f), new Vector3(0,1.355f,-0.147f) },
                    q => q < 0.15f ? 0.017f : 0.040f * Mathf.Sin(Mathf.PI * Mathf.Lerp(0.24f, 0.97f, q)), 12, null, q => q < 0.24f ? MeshKit.One(Head) : q < 0.35f ? MeshKit.Mix(Head, Po1, 0.6f) : MeshKit.Mix(Po1, Po2, Mathf.InverseLerp(0.40f, 0.85f, q)));
            else if (L.hairStyle == Hair.Pony)
                k.Tube(new[] { new Vector3(0,1.700f,-0.085f), new Vector3(0,1.705f,-0.125f), new Vector3(0,1.66f,-0.152f), new Vector3(0,1.59f,-0.158f), new Vector3(0,1.51f,-0.156f), new Vector3(0,1.44f,-0.150f), new Vector3(0,1.40f,-0.146f) },
                    q => q < 0.12f ? 0.014f : 0.032f * Mathf.Sin(Mathf.PI * Mathf.Lerp(0.30f, 0.97f, q)), 10, null, q => q < 0.15f ? MeshKit.One(Head) : MeshKit.Mix(Po1, Po2, Mathf.InverseLerp(0.3f, 0.75f, q)));
            if (L.hairStyle == Hair.Bun && fem) { var bn = L.hat == Hat.Cap || L.hat == Hat.Back || L.hat == Hat.Bucket || L.hat == Hat.Pickle ? new Vector3(0, 1.690f, -0.128f) : new Vector3(0, 1.752f, -0.098f); k.Ellipsoid(bn, new Vector3(0.043f, 0.040f, 0.040f), 14, 10); k.color = MeshKit.Hex(L.hatCol); k.Ellipsoid(Vector3.Lerp(bn, new Vector3(0, 1.690f, -0.02f), 0.28f), new Vector3(0.030f, 0.030f, 0.030f), 10, 7); k.color = hair; }
            else if (L.hairStyle == Hair.Bun) k.Ellipsoid(new Vector3(0, 1.70f, -0.112f), new Vector3(0.036f, 0.036f, 0.032f), 10, 8);
            var hc = MeshKit.Hex(L.hatCol);
            if (L.hat == Hat.Band)
                k.Loft(new[] { new Ring(new Vector3(0,1.742f,0.000f),0.074f,0.096f,hc,k.bone){q=Quaternion.Euler(-9,0,0)}, new Ring(new Vector3(0,1.735f,0.002f),0.0815f,0.1045f,hc,k.bone){q=Quaternion.Euler(-9,0,0)}, new Ring(new Vector3(0,1.716f,0.004f),0.0855f,0.1085f,hc,k.bone){q=Quaternion.Euler(-9,0,0)}, new Ring(new Vector3(0,1.708f,0.004f),0.080f,0.103f,hc,k.bone){q=Quaternion.Euler(-9,0,0)} }, 24, false, false);
            if (L.hat == Hat.Cap)
            {
                int c0 = k.v.Count; var hd = Color32.Lerp(hc, Color.black, 0.16f);
                k.Loft(new[] { new Ring(new Vector3(0,1.7965f,-0.004f),0.006f,0.006f,hd,k.bone), new Ring(new Vector3(0,1.7945f,-0.004f),0.009f,0.009f,hd,k.bone), new Ring(new Vector3(0,1.7915f,-0.004f),0.010f,0.011f,hc,k.bone), new Ring(new Vector3(0,1.788f,-0.004f),0.028f,0.034f,hc,k.bone), new Ring(new Vector3(0,1.778f,-0.003f),0.049f,0.061f,hc,k.bone), new Ring(new Vector3(0,1.763f,-0.001f),0.066f,0.083f,hc,k.bone), new Ring(new Vector3(0,1.744f,0),0.079f,0.099f,hc,k.bone), new Ring(new Vector3(0,1.720f,0.002f),0.0875f,0.1095f,hc,k.bone), new Ring(new Vector3(0,1.702f,0.002f),0.0905f,0.1140f,hc,k.bone), new Ring(new Vector3(0,1.692f,0.002f),0.0905f,0.1145f,hd,k.bone), new Ring(new Vector3(0,1.694f,0.002f),0.080f,0.102f,hd,k.bone) }, 36, true, false);
                for (int under = 0; under < 2; under++)
                {   // lưỡi trai: mặt trên và mặt dưới riêng, cong hai bên
                    int s1 = k.v.Count; k.color = under == 0 ? hc : hd; float dy = under * -0.004f;
                    for (int i = 0; i <= 16; i++) { float a = Mathf.Lerp(-1.15f, 1.15f, i / 16f); float x = Mathf.Sin(a), z = Mathf.Cos(a); k.V(new Vector3(x * 0.086f, 1.704f - x * x * 0.004f + dy, 0.002f + z * 0.108f)); k.V(new Vector3(x * 0.080f, 1.699f - x * x * 0.022f + dy, 0.030f + z * 0.168f)); }
                    for (int i = 0; i < 16; i++) { int a = s1 + i * 2; if (under == 0) k.Quad(a, a + 1, a + 3, a + 2); else k.Quad(a + 2, a + 3, a + 1, a); }
                }
                for (int i = c0; i < k.v.Count; i++) k.v[i] += new Vector3(0, 0.012f + Mathf.Max(0, k.v[i].z) * 0.06f, 0);   // đội cao lên cho lộ mày mắt
            }
            if (L.hat == Hat.Santa || L.hat == Hat.Beanie)
            {
                bool xmas = L.hat == Hat.Santa; Color32 fold = xmas ? MeshKit.Hex(0xF6F4EE) : Color32.Lerp(hc, Color.white, 0.22f), pom = MeshKit.Hex(0xF6F4EE); var q = Quaternion.Euler(-9, 0, 0);
                Ring W(float x, float y, float z, float a, float b, Color32 c, bool tilt = true) => new Ring(new Vector3(x, y, z), a, b, c, k.bone) { q = tilt ? q : Quaternion.identity };
                k.Loft(new[] { W(0,1.748f,0,0.080f,0.102f,fold), W(0,1.745f,0.001f,0.093f,0.115f,fold), W(0,1.722f,0.003f,0.0985f,0.1205f,fold), W(0,1.700f,0.004f,0.094f,0.116f,fold), W(0,1.697f,0.004f,0.080f,0.102f,fold) }, 24, false, false);
                if (xmas) k.Loft(new[] { W(0.088f,1.848f,-0.098f,0.008f,0.008f,hc,false), W(0.062f,1.868f,-0.075f,0.020f,0.020f,hc,false), W(0.032f,1.862f,-0.045f,0.033f,0.036f,hc,false), W(0.010f,1.830f,-0.020f,0.054f,0.062f,hc), W(0,1.785f,-0.006f,0.076f,0.090f,hc), W(0,1.740f,0,0.088f,0.108f,hc) }, 20, true, false);
                else k.Loft(new[] { W(0,1.823f,-0.005f,0.005f,0.005f,hc), W(0,1.819f,-0.005f,0.030f,0.036f,hc), W(0,1.803f,-0.004f,0.060f,0.074f,hc), W(0,1.775f,-0.002f,0.081f,0.100f,hc), W(0,1.740f,0,0.088f,0.110f,hc) }, 20, true, false);
                k.color = pom; k.Ellipsoid(xmas ? new Vector3(0.094f, 1.838f, -0.104f) : new Vector3(0, 1.838f, -0.006f), Vector3.one * (xmas ? 0.025f : 0.028f), 10, 8); k.color = hair;
            }
            if (L.hat == Hat.Conical)
            {
                int n0 = k.v.Count;
                Color32 h1 = MeshKit.Hex(0xE6D3A4), h2 = MeshKit.Hex(0xC9AE78);
                k.Loft(new[] { new Ring(new Vector3(0,1.905f,-0.01f),0.004f,0.004f,h2,k.bone), new Ring(new Vector3(0,1.86f,-0.008f),0.062f,0.062f,h1,k.bone), new Ring(new Vector3(0,1.81f,-0.004f),0.128f,0.128f,h1,k.bone), new Ring(new Vector3(0,1.745f,0),0.215f,0.215f,h2,k.bone), new Ring(new Vector3(0,1.750f,0),0.200f,0.200f,h2,k.bone), new Ring(new Vector3(0,1.86f,0),0.03f,0.03f,h2,k.bone) }, 24, true, false); for (int i = n0; i < k.v.Count; i++) k.v[i] += Vector3.down * 0.048f;
            }
        }
    }
}
