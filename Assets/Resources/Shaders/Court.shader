// Mặt sân: vạch kẻ tính bằng công thức theo toạ độ thật nên luôn sắc nét ở mọi độ phân giải.
Shader "Pickle/Court"
{
    Properties { _TextMap("Text", 2D) = "black" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "PickleCommon.hlsl"
        float _PkPadel; float4 _PkCourtA, _PkCourtB, _PkCourtC;   // màu ngoài sân, trong sân, bếp; A.w = độ đậm hoạ tiết sóng
        TEXTURE2D(_TextMap); SAMPLER(sampler_TextMap);
        CBUFFER_START(UnityPerMaterial) float4 _TextMap_ST; CBUFFER_END
        struct A { float4 p:POSITION; float3 n:NORMAL; };
        struct V { float4 cs:SV_POSITION; float3 ws:TEXCOORD0; half3 n:TEXCOORD1; };
        V vert(A i) { V o; o.ws = TransformObjectToWorld(i.p.xyz); o.cs = TransformWorldToHClip(o.ws); o.n = TransformObjectToWorldNormal(i.n); return o; }
        float Band(float d, float w) { float a = max(fwidth(d), 1e-4); return saturate((w - abs(d)) / a + 0.5) * saturate(w * 2 / a + 0.25); }
        float Inside(float d) { return saturate(d / max(fwidth(d), 1e-4) + 0.5); }
        ENDHLSL
        Pass
        {
            Name "Forward" Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            half4 frag(V i):SV_Target
            {
                bool pad = _PkPadel > 0.5; float W = pad ? 5.0 : 3.05, L = pad ? 10.0 : 6.705, K = pad ? 6.95 : 2.13, lw = 0.035;
                float2 p = i.ws.xz, a = abs(p);
                half3 fine = PkNoise(p * 1.7), mid = PkNoise(p * 0.21 + 0.3), big = PkNoise(p * 0.045);
                half3 blue = _PkCourtA.rgb, green = _PkCourtB.rgb, clay = _PkCourtC.rgb;
                // hoạ tiết sóng mảnh trên phần sân xanh
                float wv = sin((p.y + sin(p.x * 0.9 + p.y * 0.35) * 0.55 + big.g * 5) * 7.0);
                float lines2 = smoothstep(0.90, 0.99, wv) * smoothstep(3.6, 5.2, a.x) * smoothstep(0.42, 0.62, big.b);
                blue = lerp(blue, blue * 1.6 + 0.02, lines2 * 0.45 * _PkCourtA.w);
                blue *= 0.86 + 0.5 * (big.b - 0.3);
                float inC = Inside(W - a.x) * Inside(L - a.y);
                float inK = inC * Inside(K - a.y);
                half3 col = lerp(blue, green, inC); if (!pad) col = lerp(col, clay, inK);
                float ln = 0;
                if (!pad) ln = max(ln, Band(a.x - W, lw) * Inside(L + lw - a.y));
                if (!pad) ln = max(ln, Band(a.y - L, lw) * Inside(W + lw - a.x));
                ln = max(ln, Band(a.y - K, lw) * Inside(W - a.x));
                ln = max(ln, Band(p.x, lw) * (pad ? Inside(K + 0.2 - a.y) : Inside(a.y - K) * Inside(L - a.y)));
                float2 tuv = float2((p.x + 3.9) / 7.8, (p.y - 7.28) / 1.75);
                float tx = SAMPLE_TEXTURE2D(_TextMap, sampler_TextMap, tuv).r * step(0, tuv.x) * step(tuv.x, 1) * step(0, tuv.y) * step(tuv.y, 1) * (pad ? 0 : 1);
                float worn = saturate(1.15 - smoothstep(0.62, 0.8, fine.g) * 0.35);
                col = lerp(col, half3(0.80, 0.80, 0.77), max(ln, tx * 0.93) * worn);
                col *= 1 + (fine.r - 0.5) * 0.22 + (mid.g - 0.5) * 0.35;
                // bụi cát mỏng ở rìa
                col = lerp(col, half3(0.55, 0.43, 0.28), smoothstep(0.55, 0.85, mid.b) * smoothstep(5.5, 9, a.x) * 0.08 * _PkCourtA.w);
                PkSurf s; s.albedo = col; s.n = normalize(i.n + half3(fine.r - 0.5, 0, fine.g - 0.5) * 0.10);
                s.smooth = 0.34; s.rim = 0.02; s.skin = 0; s.trans = 0;
                // sân được quét liên tục: tuyết chỉ lấm tấm trong vạch, dày dần ra rìa
                PkCoat(s, i.ws, lerp(-0.12, 0.62, smoothstep(0.4, 4.5, max(a.x - W, a.y - L))));
                if (_PkWet > 0.001) for (int k = 0; k < 2; k++)
                {   // vòng nước loang chỗ giọt mưa rơi
                    float2 g = p * 1.7 + k * 0.37, id = floor(g); float h = frac(sin(dot(id, float2(127.1, 311.7)) + k * 7) * 43758.5), t = frac(_Time.y * 1.4 + h), h2 = frac(h * 57.3 + floor(_Time.y * 1.4 + h) * 0.37);
                    float2 q = frac(g) - 0.5 - (float2(h2, frac(h2 * 13.7)) - 0.5) * 0.5; float r = length(q), ring1 = smoothstep(0.035, 0, abs(r - t * 0.24)) * (1 - t); s.n.xz += q / max(r, 0.01) * ring1 * 0.35; s.albedo += ring1 * 0.05;
                }
                return half4(PkShade(s, i.ws, i.cs), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment df
            half4 df(V i):SV_Target { return i.cs.z; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode"="DepthNormals" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment nf
            half4 nf(V i):SV_Target { return half4(normalize(i.n), 0); }
            ENDHLSL
        }
    }
}
