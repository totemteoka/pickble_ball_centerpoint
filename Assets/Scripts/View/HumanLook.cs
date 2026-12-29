using System.Collections.Generic;
using UnityEngine;
using Ring = Pickle.View.MeshKit.Ring;

namespace Pickle.View
{
    public enum Hat { None, Cap, Band, Conical, Santa, Beanie }
    public enum Hair { Short, Pony, Bun }

    public class Look
    {
        public int skin = 0xD9A07A, hair = 0x1E1612, shirt = 0xC02A2C, shirt2 = 0x8E1C20, pants = 0x24262C, shoe = 0xE9E9E6, shoe2 = 0xC8302C, hatCol = 0xF2F0EA, emblem = -1;
        public Hat hat; public Hair hairStyle; public bool skirt, longPants, longSleeve; public float height = 1f, bulk = 1f; public int style, cut;   // kiểu áo (0 trơn, 1 polo, 2 kẻ ngực, 3 vai khác màu) và kiểu tóc nam
    }

    /// Dựng cơ thể người có xương từ các vành loft. Tư thế gốc: đứng thẳng, tay xuôi, mặt nhìn +Z.
    public static class HumanBuilder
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
        const float FemHead = 0.038f, FemShoulder = 0.152f, FemSize = 1.07f, ManSize = 1.11f, ManHead = 0.020f, ManShoulder = 0.196f;   // vai nữ hẹp, vai nam rộng và cổ ngắn, dày hơn
        static readonly int[] Parent = { -1, 0, 1, 2, 3, 2, 5, 6, 2, 8, 9, 0, 11, 12, 0, 14, 15, 4, 17, 0 };

        public static SkinnedMeshRenderer Build(Look L, Transform root, out Transform[] bones)
        {
            bones = new Transform[Bind.Length];
            for (int i = 0; i < bones.Length; i++)
            {
                bones[i] = new GameObject("b" + i).transform;
                bones[i].SetParent(Parent[i] < 0 ? root : bones[Parent[i]], false);
                var at = Bind[i]; if (i >= UaL && i <= HaR) at.x = Mathf.Sign(at.x) * (L.skirt ? FemShoulder : ManShoulder); if (i == Head || i == Po1 || i == Po2) at = OnHead(at, L.skirt);
                bones[i].position = root.TransformPoint(at);
                bones[i].rotation = root.rotation;
            }
            var k = new MeshKit();
            Color32 skin = MeshKit.Hex(L.skin), sh = MeshKit.Hex(L.shirt), sh2 = MeshKit.Hex(L.shirt2), pa = MeshKit.Hex(L.pants), hair = MeshKit.Hex(L.hair);
            Color32 skinD = Color32.Lerp(skin, MeshKit.Hex(0x6A3420), 0.22f), paD = Color32.Lerp(pa, Color.black, 0.25f);
            float B = L.bulk; bool fem = L.skirt;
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
                new Ring(P(0,1.492f,-0.012f), 0.060f, 0.062f, sh2, O(Neck)),
                new Ring(P(0,1.478f,-0.012f), 0.074f, 0.070f, sh2, M(Chest,Neck,0.4f)),
                new Ring(P(0,1.476f,-0.012f), 0.076f, 0.071f, yoke, M(Chest,Neck,0.4f)),
                new Ring(P(0,1.462f,-0.012f), 0.108f*B, 0.080f, yoke, O(Chest)),
                new Ring(P(0,1.444f,-0.012f), 0.146f*B, 0.090f, yoke, O(Chest)),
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
            k.Loft(torso, 22, !fem, false);
            // cổ
            if (fem) k.Loft(new[]
            {
                new Ring(P(0,1.58f,0.004f), 0.043f,0.047f, skinD, O(Head)), new Ring(P(0,1.535f,-0.002f), 0.0425f,0.046f, skinD, M(Neck,Head,0.55f)), new Ring(P(0,1.502f,-0.008f), 0.047f,0.049f, skin, O(Neck)),
                new Ring(P(0,1.478f,-0.010f), 0.066f,0.056f, skin, M(Neck,Chest,0.5f)), new Ring(P(0,1.458f,-0.009f), 0.080f,0.062f, skin, O(Chest)), new Ring(P(0,1.440f,-0.007f), 0.090f,0.070f, skin, O(Chest)), new Ring(P(0,1.420f,-0.006f), 0.096f,0.072f, skin, O(Chest)),
            }, 18, false, false);
            else k.Loft(new[] { new Ring(P(0,1.60f,0.004f), 0.050f,0.054f, skinD, O(Head)), new Ring(P(0,1.54f,-0.004f), 0.050f,0.054f, skinD, M(Neck,Head,0.5f)), new Ring(P(0,1.50f,-0.010f), 0.054f,0.057f, skin, O(Neck)), new Ring(P(0,1.47f,-0.012f), 0.064f,0.062f, skin, O(Neck)) }, 16, false, false);
            if (!fem && L.style == 1) k.Loft(new[]
            {   // cổ áo polo bẻ
                new Ring(P(0,1.484f,-0.012f), 0.060f,0.062f, sh2, O(Neck)), new Ring(P(0,1.512f,-0.014f), 0.060f,0.062f, sh2, O(Neck)), new Ring(P(0,1.515f,-0.014f), 0.064f,0.066f, sh2, O(Neck)), new Ring(P(0,1.478f,-0.010f), 0.088f,0.084f, sh2, M(Chest,Neck,0.4f)), new Ring(P(0,1.474f,-0.010f), 0.080f,0.076f, sh2, M(Chest,Neck,0.4f)),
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
                k.Loft(a, 14, true, false);
                if (L.longSleeve) k.Loft(new[] { new Ring(P(x,0.935f,z), 0.029f*r,0.027f*r, skin, O(fa)), new Ring(P(x,0.895f,z), 0.025f*r,0.022f*r, skin, M(fa,ha,0.2f)), new Ring(P(x,0.865f,z), 0.026f*r,0.022f*r, skin, O(ha)) }, 12, false, false);
                else k.Loft(new[]
                {
                    new Ring(P(x,1.36f,z), 0.047f*r,0.050f*r, skin, O(ua)), new Ring(P(x,1.26f,z), 0.047f*r,0.051f*r, skin, O(ua)),
                    new Ring(P(x,1.18f,z), 0.041f*r,0.043f*r, skin, M(ua,fa,0.10f)), new Ring(P(x,1.145f,z), 0.038f*r,0.040f*r, skin, M(ua,fa,0.32f)),
                    new Ring(P(x,1.125f,z), 0.038f*r,0.040f*r, skin, M(ua,fa,0.5f)), new Ring(P(x,1.105f,z), 0.039f*r,0.040f*r, skin, M(ua,fa,0.68f)),
                    new Ring(P(x,1.05f,z), 0.041f*r,0.040f*r, skin, O(fa)), new Ring(P(x,0.97f,z), 0.034f*r,0.033f*r, skin, O(fa)),
                    new Ring(P(x,0.895f,z), 0.025f*r,0.022f*r, skin, M(fa,ha,0.2f)), new Ring(P(x,0.865f,z), 0.026f*r,0.022f*r, skin, O(ha)),
                }, 12, false, false);
                // bàn tay: phải nắm vợt, trái khum
                k.bone = O(ha); k.color = skin;
                bool grip = side > 0;
                k.Ellipsoid(P(x,0.832f,z), new Vector3(0.024f,0.046f,0.038f)*r, 10, 7);
                for (int f = 0; f < 4; f++)
                {
                    float fz = z + 0.028f - f * 0.0185f;
                    if (grip) k.Tube(new[] { P(x+0.014f,0.812f,fz), P(x+0.030f,0.792f,fz), P(x+0.018f,0.768f,fz), P(x-0.010f,0.774f,fz) }, _ => 0.0098f, 6);
                    else k.Tube(new[] { P(x,0.805f,fz), P(x-0.004f,0.768f,fz), P(x+0.010f,0.738f,fz) }, q => 0.0100f - q*0.0025f, 6);
                }
                k.Tube(new[] { P(x+side*0.004f,0.850f,z+0.026f), P(x+0.010f,0.822f,z+0.052f), P(x+0.014f,0.795f,z+0.050f) }, _ => 0.0105f, 6);
                if (side < 0 && !L.longSleeve) { k.color = MeshKit.Hex(0xF4F4F0); k.Loft(new[] { new Ring(P(x,0.925f,z),0.031f*r,0.029f*r,k.color,O(fa)), new Ring(P(x,0.888f,z),0.029f*r,0.027f*r,k.color,O(fa)) }, 12); }
            }

            // --- hông + quần/váy
            if (fem) k.Loft(new[]
            {
                new Ring(P(0,1.02f,0), 0.110f, 0.092f, paD, O(Hips)), new Ring(P(0,0.95f,0), 0.146f, 0.112f, paD, O(Hips)), new Ring(P(0,0.88f,-0.006f), 0.160f, 0.122f, paD, O(Hips)), new Ring(P(0,0.81f,0), 0.120f, 0.090f, paD, O(Hips)), new Ring(P(0,0.79f,0), 0.04f, 0.04f, paD, O(Hips)),
            }, 18);
            else k.Loft(new[]
            {
                new Ring(P(0,1.00f,0), wa*B, 0.100f*B, paD, O(Hips)), new Ring(P(0,0.93f,0), 0.160f*B, 0.114f*B, pa, O(Hips)),
                new Ring(P(0,0.86f,0), 0.166f*B, 0.116f*B, pa, O(Hips)), new Ring(P(0,0.80f,0), 0.110f*B, 0.085f*B, paD, O(Hips)), new Ring(P(0,0.78f,0), 0.04f, 0.04f, paD, O(Hips)),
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
                {   // vạt váy vừa đung đưa vừa được đùi nâng lên khi nhấc chân
                    var p = k.v[i]; if (p.y > 0.90f) continue; float d = Mathf.InverseLerp(0.90f, 0.77f, p.y);
                    k.w[i] = M(Skirt, p.x < 0 ? ThL : ThR, Mathf.Clamp01(Mathf.Abs(p.x) / 0.10f) * (p.z > -0.05f ? 0.62f : 0.35f) * Mathf.Lerp(0.6f, 1f, d));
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
                if (!L.skirt)
                {
                    float hem = L.longPants ? 0.11f : 0.535f;
                    var p = new List<Ring>
                    {
                        new Ring(P(side*0.070f,0.93f,0), 0.080f*B,0.108f*B, pa, M(Hips,th,0.15f)), new Ring(P(side*0.084f,0.86f,0), 0.090f*B,0.112f*B, pa, M(Hips,th,0.55f)),
                        new Ring(P(x,0.78f,0), 0.092f*B,0.106f*B, pa, O(th)), new Ring(P(x,0.66f,0.002f), 0.086f*B,0.094f*B, pa, O(th)),
                    };
                    if (L.longPants) { p.Add(new Ring(P(x,0.56f,0.004f),0.074f,0.079f,pa,M(th,shn,0.12f))); p.Add(new Ring(P(x,0.52f,0.006f),0.071f,0.077f,pa,M(th,shn,0.35f))); p.Add(new Ring(P(x,0.49f,0.005f),0.070f,0.076f,pa,M(th,shn,0.6f))); p.Add(new Ring(P(x,0.455f,0),0.069f,0.074f,pa,M(th,shn,0.88f))); p.Add(new Ring(P(x,0.3f,-0.005f),0.066f,0.070f,pa,O(shn))); }
                    int hb = L.longPants ? shn : th;
                    p.Add(new Ring(P(x+side*0.003f,hem,0.004f), L.longPants?0.064f:0.086f,L.longPants?0.068f:0.090f, pa, O(hb)));
                    p.Add(new Ring(P(x+side*0.003f,hem+0.004f,0.004f), L.longPants?0.05f:0.070f,L.longPants?0.05f:0.074f, paD, O(hb)));
                    k.Loft(p, 16, true, false);
                }
                // tất + giày
                Color32 sock = MeshKit.Hex(0xF3F3EE), s1 = MeshKit.Hex(L.shoe), s2 = MeshKit.Hex(L.shoe2);
                k.Loft(new[] { new Ring(P(x,0.185f,-0.002f),0.037f,0.040f,sock,O(shn)), new Ring(P(x,0.13f,0),0.037f,0.040f,sock,O(shn)), new Ring(P(x,0.07f,0),0.040f,0.045f,sock,O(ft)) }, 12);
                k.bone = O(ft);
                var fwd = Quaternion.Euler(-90, 0, 0); float fs = fem ? 0.88f : 1;
                Ring S(float z, float y, float rx, float ry, Color32 co) => new Ring(P(x + side * 0.006f, y, z * fs), rx * fs, ry * (fem ? 0.94f : 1), co, O(ft), 0.25f) { q = fwd };
                k.Loft(new[] { S(-0.085f,0.055f,0.018f,0.026f,s2), S(-0.078f,0.058f,0.034f,0.046f,s2), S(-0.035f,0.062f,0.042f,0.054f,s1), S(0.02f,0.060f,0.044f,0.052f,s1), S(0.075f,0.048f,0.047f,0.038f,s1), S(0.13f,0.040f,0.045f,0.029f,s2), S(0.165f,0.034f,0.032f,0.020f,s2), S(0.178f,0.030f,0.012f,0.008f,s2) }, 14);
                Color32 so = MeshKit.Hex(0xFAFAF7);
                k.Loft(new[] { S(-0.092f,0.013f,0.022f,0.012f,so), S(-0.075f,0.014f,0.040f,0.014f,so), S(0.03f,0.013f,0.046f,0.013f,so), S(0.12f,0.014f,0.049f,0.013f,so), S(0.175f,0.018f,0.032f,0.011f,so), S(0.188f,0.022f,0.012f,0.006f,so) }, 12);
            }

            int hd0 = k.v.Count; BuildHead(k, L, skin, hair); for (int i = hd0; i < k.v.Count; i++) k.v[i] = OnHead(k.v[i], fem);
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
            smr.sharedMesh = k.Build("human", bones, root); smr.bones = bones; smr.rootBone = bones[0];
            smr.localBounds = new Bounds(Vector3.zero, Vector3.one * 3.2f);
            smr.sharedMaterial = Mats.Surf("human", 0.16f, 0.10f, 0.05f, 0.75f, detailScale: 3f).Bare();
            smr.quality = SkinQuality.Bone2; root.localScale = Vector3.one * L.height;
            return smr;
        }

        /// Hạ đầu xuống sát vai và phóng to quanh khớp cổ cho cân với thân.
        static Vector3 OnHead(Vector3 p, bool fem) { var o = Bind[Head]; return o + (p - o) * (fem ? FemSize : ManSize) + Vector3.down * (fem ? FemHead : ManHead); }

        static Vector3 HeadShape(Vector3 d, bool fem)
        {   // hộp sọ: cằm thon, gáy đầy
            var c = new Vector3(0, 1.655f, 0.012f); float y = d.y;
            float jaw = Mathf.InverseLerp(0.1f, -1f, y);
            var r = new Vector3(0.076f * (1 - jaw * 0.30f), y > 0 ? 0.112f : 0.116f, (d.z > 0 ? 0.094f : 0.100f) * (1 - jaw * (d.z > 0 ? 0.10f : 0.42f)));
            if (fem) r = new Vector3(0.0755f * (1 - jaw * jaw * 0.46f), y > 0 ? 0.114f : 0.112f, (d.z > 0 ? 0.092f : 0.100f) * (1 - jaw * (d.z > 0 ? 0.13f : 0.46f)));   // mặt trái xoan, cằm nhỏ
            return c + Vector3.Scale(d, r) + new Vector3(0, 0, jaw * 0.012f);
        }

        static void BuildHead(MeshKit k, Look L, Color32 skin, Color32 hair)
        {
            k.bone = MeshKit.One(Head);
            bool fem = L.skirt; const int seg = 26, rows = 18; int s0 = k.v.Count;
            Vector3 D(int i, int j) { float th = Mathf.PI * j / rows, ph = Mathf.PI * 2 * i / seg; return new Vector3(Mathf.Sin(th) * Mathf.Sin(ph), Mathf.Cos(th), Mathf.Sin(th) * Mathf.Cos(ph)); }
            Color32 lip = Color32.Lerp(skin, MeshKit.Hex(fem ? 0xD23A50 : 0xA03A34), fem ? 0.70f : 0.55f), blush = Color32.Lerp(skin, MeshKit.Hex(fem ? 0xF07A78 : 0xD06A50), fem ? 0.26f : 0.18f);
            for (int j = 0; j <= rows; j++) for (int i = 0; i <= seg; i++)
            {
                var d = D(i, j); var p = HeadShape(d, fem);
                if (d.z > 0.5f) { float ey = Mathf.Exp(-Mathf.Pow((d.y - 0.10f) / 0.13f, 2)); p.z -= (fem ? 0.004f : 0.007f) * ey * Mathf.Exp(-Mathf.Pow((Mathf.Abs(d.x) - 0.36f) / 0.18f, 2)); }
                k.color = d.z > 0.4f && d.y < -0.05f && d.y > -0.4f && Mathf.Abs(d.x) > 0.3f ? blush : skin; k.V(p);
            }
            for (int j = 0; j < rows; j++) for (int i = 0; i < seg; i++) { int a = s0 + j * (seg + 1) + i; k.Quad(a, a + seg + 1, a + seg + 2, a + 1); }
            // mũi, tai, mắt, mày, miệng
            k.color = skin;
            if (fem) k.Loft(new[] { new Ring(new Vector3(0,1.668f,0.097f),0.0045f,0.006f,skin,k.bone), new Ring(new Vector3(0,1.650f,0.103f),0.0062f,0.008f,skin,k.bone), new Ring(new Vector3(0,1.6365f,0.107f),0.0098f,0.010f,skin,k.bone), new Ring(new Vector3(0,1.629f,0.102f),0.008f,0.007f,skin,k.bone) }, 10);
            else k.Loft(new[] { new Ring(new Vector3(0,1.678f,0.098f),0.0055f,0.007f,skin,k.bone), new Ring(new Vector3(0,1.656f,0.1025f),0.0078f,0.010f,skin,k.bone), new Ring(new Vector3(0,1.639f,0.1065f),0.0125f,0.0125f,skin,k.bone), new Ring(new Vector3(0,1.630f,0.101f),0.0100f,0.008f,skin,k.bone) }, 10);
            for (int s = -1; s <= 1; s += 2)
            {
                if (fem)
                {   // mắt to, mi cong, mày thanh, khuyên tai
                    var tilt = Quaternion.Euler(0, s * 16, 0);
                    k.color = blush; k.Ellipsoid(new Vector3(s * 0.0765f, 1.652f, 0.002f), new Vector3(0.008f, 0.022f, 0.014f), 8, 6, Quaternion.Euler(0, s * 18, 0));
                    k.color = MeshKit.Hex(0xF3E2B0); k.Ellipsoid(new Vector3(s * 0.0795f, 1.626f, 0.006f), Vector3.one * 0.0052f, 8, 6);
                    k.color = MeshKit.Hex(0xFBF9F6); k.Ellipsoid(new Vector3(s * 0.031f, 1.667f, 0.0895f), new Vector3(0.0165f, 0.0118f, 0.0085f), 12, 8, tilt);
                    k.color = MeshKit.Hex(0x4A2A1A); k.Ellipsoid(new Vector3(s * 0.030f, 1.667f, 0.0955f), new Vector3(0.0092f, 0.0108f, 0.0042f), 10, 6);
                    k.color = MeshKit.Hex(0x120A08); k.Ellipsoid(new Vector3(s * 0.030f, 1.667f, 0.0980f), new Vector3(0.0050f, 0.0062f, 0.0028f), 8, 5);
                    k.color = MeshKit.Hex(0xFFFFFF); k.Ellipsoid(new Vector3(s * 0.030f + 0.003f, 1.6710f, 0.1004f), new Vector3(0.0021f, 0.0024f, 0.0012f), 6, 4);
                    k.color = MeshKit.Hex(0x1A100E); k.Ellipsoid(new Vector3(s * 0.0325f, 1.6785f, 0.0930f), new Vector3(0.0190f, 0.0030f, 0.0080f), 10, 5, Quaternion.Euler(0, s * 18, s * 1));
                    k.color = Color32.Lerp(hair, MeshKit.Hex(0x5A3A2A), 0.35f); k.Ellipsoid(new Vector3(s * 0.033f, 1.7000f, 0.0900f), new Vector3(0.0155f, 0.0021f, 0.0050f), 8, 4, Quaternion.Euler(0, s * 20, 0));
                    continue;
                }
                k.color = blush; k.Ellipsoid(new Vector3(s * 0.078f, 1.652f, 0.004f), new Vector3(0.010f, 0.027f, 0.017f), 8, 6, Quaternion.Euler(0, s * 18, 0));
                var turn = Quaternion.Euler(0, s * 16, 0);
                k.color = MeshKit.Hex(0xF9F7F3); k.Ellipsoid(new Vector3(s * 0.030f, 1.667f, 0.0895f), new Vector3(0.0155f, 0.0098f, 0.0085f), 12, 8, turn);
                k.color = MeshKit.Hex(0x3E2616); k.Ellipsoid(new Vector3(s * 0.029f, 1.667f, 0.0955f), new Vector3(0.0082f, 0.0092f, 0.0042f), 10, 6);
                k.color = MeshKit.Hex(0x100907); k.Ellipsoid(new Vector3(s * 0.029f, 1.667f, 0.0980f), new Vector3(0.0045f, 0.0053f, 0.0028f), 8, 5);
                k.color = MeshKit.Hex(0xFFFFFF); k.Ellipsoid(new Vector3(s * 0.029f + 0.003f, 1.6705f, 0.1003f), new Vector3(0.0019f, 0.0021f, 0.0012f), 6, 4);
                k.color = MeshKit.Hex(0x2A1A14); k.Ellipsoid(new Vector3(s * 0.0305f, 1.6768f, 0.0925f), new Vector3(0.0172f, 0.0026f, 0.0078f), 10, 5, Quaternion.Euler(0, s * 18, 0));
                k.color = Color32.Lerp(hair, skin, 0.12f); k.Ellipsoid(new Vector3(s * 0.0325f, 1.6925f, 0.0925f), new Vector3(0.0185f, 0.0040f, 0.0055f), 10, 5, Quaternion.Euler(0, s * 18, s * 5));   // mày hơi xếch, nhìn tự tin
            }
            k.color = lip; if (fem) { k.Ellipsoid(new Vector3(0, 1.6085f, 0.0965f), new Vector3(0.0165f, 0.0036f, 0.0070f), 12, 6); k.Ellipsoid(new Vector3(0, 1.6030f, 0.0960f), new Vector3(0.0135f, 0.0044f, 0.0070f), 12, 6); for (int s = -1; s <= 1; s += 2) k.Ellipsoid(new Vector3(s * 0.0160f, 1.6095f, 0.0935f), new Vector3(0.0062f, 0.0021f, 0.0050f), 8, 5, Quaternion.Euler(0, s * 15, s * 28)); }
            else { k.Ellipsoid(new Vector3(0, 1.6085f, 0.0975f), new Vector3(0.0185f, 0.0030f, 0.0066f), 12, 6); k.Ellipsoid(new Vector3(0, 1.6035f, 0.0970f), new Vector3(0.0150f, 0.0036f, 0.0066f), 12, 6); for (int s = -1; s <= 1; s += 2) k.Ellipsoid(new Vector3(s * 0.0190f, 1.6100f, 0.0930f), new Vector3(0.0068f, 0.0019f, 0.0050f), 8, 5, Quaternion.Euler(0, s * 18, s * 24)); }   // miệng hơi cười

            // tóc: vỏ phồng quanh sọ, chừa mặt
            // tóc luôn có, nón lá chụp bên ngoài
            {
                float Line(Vector3 d) => d.y - (d.z > 0.35f ? (fem ? 0.56f : 0.50f) : d.z > -0.05f ? Mathf.Lerp(-0.02f, 0.50f, (d.z + 0.05f) / 0.40f) : Mathf.Lerp(-0.62f, -0.02f, Mathf.InverseLerp(-0.75f, -0.05f, d.z)));
                int h0 = k.v.Count; var hi = Color32.Lerp(hair, MeshKit.Hex(0x7A5A40), 0.18f);
                for (int j = 0; j <= rows; j++) for (int i = 0; i <= seg; i++)
                {
                    var d = D(i, j); float m = Mathf.Clamp01(Line(d) / 0.22f);
                    float tuft = Mathf.PerlinNoise(i % seg * 0.9f + 3, j * 0.55f + 7);
                    float puff = (L.hairStyle == Hair.Short ? 0.010f + 0.013f * tuft : 0.009f) * (L.hat == Hat.None || L.hat == Hat.Band ? 1f : 0.6f);
                    k.color = Color32.Lerp(hair, hi, tuft); k.V(HeadShape(d, fem) + d * Mathf.Lerp(-0.004f, puff, m));
                }
                for (int j = 0; j < rows; j++) for (int i = 0; i < seg; i++)
                { if (Line(D(i, j)) < -0.05f && Line(D(i, j + 1)) < -0.05f) continue; int a = h0 + j * (seg + 1) + i; k.Quad(a, a + seg + 1, a + seg + 2, a + 1); }
            }
            k.color = hair;
            if (!fem && L.hairStyle == Hair.Short && (L.hat == Hat.None || L.hat == Hat.Band))
            {   // tóc nam có lọn: vuốt ngược, rẽ ngôi hoặc mái ngắn
                Vector3 On(float x, float y, float off) { float n = x * x + y * y; if (n > 0.97f) { float q = Mathf.Sqrt(0.97f / n); x *= q; y *= q; } var d = new Vector3(x, y, Mathf.Sqrt(1 - x * x - y * y)); return HeadShape(d, false) + d * off; }
                bool band = L.hat == Hat.Band; float low = band ? 0.74f : 0.47f;
                for (int i = 0; i < 11; i++)
                {
                    float x = Mathf.Lerp(-0.70f, 0.70f, i / 10f), j = Mathf.PerlinNoise(i * 1.7f, L.cut * 3.1f); float edge = low + 0.10f * x * x + 0.05f * j; k.color = Color32.Lerp(hair, MeshKit.Hex(0x7A5A40), 0.16f * j);
                    if (L.cut == 0) k.Tube(new[] { On(x, edge, 0.004f), On(x * 0.94f, edge + 0.13f, 0.024f + 0.008f * j), On(x * 0.80f, Mathf.Min(0.90f, edge + 0.30f), 0.026f), On(x * 0.62f, 0.95f, 0.014f) }, q => 0.0150f * (1 - 0.35f * q), 7);
                    else if (L.cut == 1) k.Tube(new[] { On(-0.42f, 0.86f, 0.012f), On(Mathf.Lerp(-0.42f, x, 0.5f), 0.80f, 0.022f), On(Mathf.Lerp(-0.42f, x, 0.85f), edge + 0.16f, 0.022f), On(x + 0.05f, edge, 0.007f) }, q => 0.0155f * (1 - 0.55f * q * q), 7);
                    else k.Tube(new[] { On(x * 0.55f, 0.93f, 0.012f), On(x * 0.80f, edge + 0.28f, 0.018f), On(x + 0.04f, edge + 0.10f, 0.014f), On(x + 0.09f, edge - 0.03f - 0.06f * j, 0.008f) }, q => 0.0150f * (1 - 0.70f * q * q), 7);
                }
                k.color = hair;
            }
            if (fem)
            {   // tóc mai ôm mặt và mái lệch
                bool bare = L.hat == Hat.None; Vector3 On(float x, float y, float off) { var d = new Vector3(x, y, Mathf.Sqrt(Mathf.Max(0.02f, 1 - x * x - y * y))); return HeadShape(d, true) + d * off; }
                for (int s = -1; s <= 1; s += 2)
                {
                    float w = s < 0 ? 1f : 0.85f;
                    k.Tube(new[] { On(s * 0.70f, 0.60f, 0.004f), On(s * 0.88f, 0.30f, 0.008f), On(s * 0.93f, 0.02f, 0.009f), On(s * 0.93f, -0.20f, 0.010f), On(s * 0.90f, -0.38f, 0.011f) }, q => 0.0105f * w * (1 - 0.85f * q * q), 7);
                    k.Tube(new[] { On(s * 0.78f, 0.58f, 0.002f), On(s * 0.93f, 0.32f, 0.004f), On(s * 0.98f, 0.10f, 0.003f), On(s * 0.985f, -0.04f, 0.002f) }, q => 0.0140f * (1 - 0.55f * q), 7);
                }
                if (bare) foreach (float e in new[] { -0.84f, -0.68f, -0.50f, -0.30f, -0.08f, 0.56f, 0.74f, 0.86f })
                {
                    float a = Mathf.Abs(e), end = Mathf.Lerp(0.42f, 0.16f, Mathf.InverseLerp(0.05f, 0.86f, a));
                    k.Tube(new[] { On(0.30f, 0.90f, 0.004f), On(Mathf.Lerp(0.30f, e, 0.5f), 0.74f, 0.009f), On(Mathf.Lerp(0.30f, e, 0.85f), Mathf.Min(0.60f, end + 0.20f), 0.010f), On(e, end, 0.007f) }, q => 0.0150f * (1 - 0.72f * q * q), 7);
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
            if (L.hairStyle == Hair.Bun && fem) { var bn = L.hat == Hat.Cap ? new Vector3(0, 1.690f, -0.128f) : new Vector3(0, 1.752f, -0.098f); k.Ellipsoid(bn, new Vector3(0.043f, 0.040f, 0.040f), 14, 10); k.color = MeshKit.Hex(L.hatCol); k.Ellipsoid(Vector3.Lerp(bn, new Vector3(0, 1.690f, -0.02f), 0.28f), new Vector3(0.030f, 0.030f, 0.030f), 10, 7); k.color = hair; }
            else if (L.hairStyle == Hair.Bun) k.Ellipsoid(new Vector3(0, 1.70f, -0.112f), new Vector3(0.036f, 0.036f, 0.032f), 10, 8);
            var hc = MeshKit.Hex(L.hatCol);
            if (L.hat == Hat.Band)
                k.Loft(new[] { new Ring(new Vector3(0,1.742f,0.000f),0.074f,0.096f,hc,k.bone){q=Quaternion.Euler(-9,0,0)}, new Ring(new Vector3(0,1.735f,0.002f),0.0815f,0.1045f,hc,k.bone){q=Quaternion.Euler(-9,0,0)}, new Ring(new Vector3(0,1.716f,0.004f),0.0855f,0.1085f,hc,k.bone){q=Quaternion.Euler(-9,0,0)}, new Ring(new Vector3(0,1.708f,0.004f),0.080f,0.103f,hc,k.bone){q=Quaternion.Euler(-9,0,0)} }, 24, false, false);
            if (L.hat == Hat.Cap)
            {
                int c0 = k.v.Count; var hd = Color32.Lerp(hc, Color.black, 0.16f);
                k.Loft(new[] { new Ring(new Vector3(0,1.788f,-0.002f),0.014f,0.016f,hd,k.bone), new Ring(new Vector3(0,1.783f,-0.002f),0.040f,0.050f,hc,k.bone), new Ring(new Vector3(0,1.762f,0),0.068f,0.086f,hc,k.bone), new Ring(new Vector3(0,1.730f,0.002f),0.085f,0.107f,hc,k.bone), new Ring(new Vector3(0,1.695f,0.002f),0.089f,0.113f,hd,k.bone), new Ring(new Vector3(0,1.697f,0.002f),0.080f,0.102f,hd,k.bone) }, 22, true, false);
                for (int under = 0; under < 2; under++)
                {   // lưỡi trai: mặt trên và mặt dưới riêng, cong hai bên
                    int s1 = k.v.Count; k.color = under == 0 ? hc : hd; float dy = under * -0.004f;
                    for (int i = 0; i <= 16; i++) { float a = Mathf.Lerp(-1.15f, 1.15f, i / 16f); float x = Mathf.Sin(a), z = Mathf.Cos(a); k.V(new Vector3(x * 0.086f, 1.704f - x * x * 0.004f + dy, 0.002f + z * 0.108f)); k.V(new Vector3(x * 0.082f, 1.701f - x * x * 0.018f + dy, 0.032f + z * 0.150f)); }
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

        public static GameObject Paddle(Transform hand, int face, int edge)
        {
            var k = new MeshKit(); Color32 f = MeshKit.Hex(face), e = MeshKit.Hex(edge), g = MeshKit.Hex(0x2A2A2E);
            var b = MeshKit.One(0);
            // cán dọc -Y, mặt vợt quay +Z
            k.Loft(new[] { new Ring(new Vector3(0,0.055f,0),0.017f,0.014f,g,b), new Ring(new Vector3(0,-0.075f,0),0.0155f,0.013f,g,b) }, 10);
            var o = new List<Vector2>(); float hw = 0.098f, top = -0.090f, bot = -0.345f;
            for (int i = 0; i < 40; i++)
            {
                float a = i * Mathf.PI * 2 / 40, ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                float px = Mathf.Sign(ca) * Mathf.Pow(Mathf.Abs(ca), 0.5f) * hw, py = Mathf.Sign(sa) * Mathf.Pow(Mathf.Abs(sa), 0.55f);
                if (py > 0) px *= 1 - 0.42f * py * py;
                o.Add(new Vector2(px, Mathf.Lerp(bot, top, py * 0.5f + 0.5f)));
            }
            foreach (int s in new[] { 1, -1 })
            {
                k.color = f; int m = k.V(new Vector3(0, -0.215f, 0.0068f * s)); int s0 = k.v.Count;
                foreach (var p in o) k.V(new Vector3(p.x * 0.955f, -0.215f + (p.y + 0.215f) * 0.965f, 0.0068f * s));
                for (int i = 0; i < 40; i++) { int a = s0 + i, d = s0 + (i + 1) % 40; if (s > 0) k.Tri(m, a, d); else k.Tri(m, d, a); }
            }
            k.color = e; int r0 = k.v.Count;
            foreach (var p in o) { k.V(new Vector3(p.x, p.y, 0.0075f)); k.V(new Vector3(p.x, p.y, -0.0075f)); }
            for (int i = 0; i < 40; i++) { int a = r0 + i * 2, d = r0 + (i + 1) % 40 * 2; k.Quad(a, a + 1, d + 1, d); }
            k.color = Color32.Lerp(f, Color.white, 0.75f);
            for (int s = -1; s <= 1; s += 2) { int m = k.v.Count; for (int i = 0; i <= 20; i++) { float a = i * Mathf.PI * 2 / 20; k.V(new Vector3(Mathf.Cos(a) * 0.030f, -0.22f + Mathf.Sin(a) * 0.030f, 0.0074f * s)); k.V(new Vector3(Mathf.Cos(a) * 0.040f, -0.22f + Mathf.Sin(a) * 0.040f, 0.0074f * s)); } for (int i = 0; i < 20; i++) { int a = m + i * 2; if (s > 0) k.Quad(a, a + 1, a + 3, a + 2); else k.Quad(a + 2, a + 3, a + 1, a); } }
            var go = k.Spawn("paddle", Mats.Surf("paddle", 0.35f, 0.08f, 0.03f, twoSided: true).Bare(), hand);
            go.transform.localPosition = new Vector3(0.012f, -0.075f, 0);
            return go;
        }
    }
}
