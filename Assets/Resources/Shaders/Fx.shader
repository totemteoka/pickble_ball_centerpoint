// Hiệu ứng trong suốt: 0 vòng báo điểm rơi, 1 lưới, 2 vệt bóng
Shader "Pickle/Fx"
{
    Properties { _Color("Color", Color) = (1,1,1,1) _Mode("Mode", Float) = 0 _Pulse("Pulse", Float) = 0 [Enum(UnityEngine.Rendering.BlendMode)] _Dst("Dst", Float) = 10 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha [_Dst] ZWrite Off Cull Off
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "PickleCommon.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _Color; float _Mode, _Pulse; CBUFFER_END
            struct A { float4 p:POSITION; float2 uv:TEXCOORD0; half4 c:COLOR; };
            struct V { float4 cs:SV_POSITION; float2 uv:TEXCOORD0; half4 c:COLOR; float3 ws:TEXCOORD1; };
            V vert(A i) { V o; o.ws = TransformObjectToWorld(i.p.xyz); o.cs = TransformWorldToHClip(o.ws); o.uv = i.uv; o.c = i.c; return o; }
            float Soft(float d, float w) { float a = max(fwidth(d), 0.004); return saturate((w - abs(d)) / a + 0.5); }
            half4 frag(V i):SV_Target
            {
                half4 c = _Color;
                if (_Mode < 0.5)
                {
                    float r = length(i.uv * 2 - 1);
                    float a = Soft(r - 0.90, 0.055) + 0.20 * step(r, 0.88) + Soft(r - 0.25, 0.035) * 0.55 + saturate((0.16 - r) / 0.03) * 0.85;
                    a += Soft(r - (0.25 + _Pulse * 0.62), 0.02) * 0.35;
                    c.a *= saturate(a);
                }
                else if (_Mode < 1.5)
                {
                    float2 g = i.uv; float2 f = abs(frac(g) - 0.5), w = fwidth(g);
                    float2 ln = saturate((f - (0.5 - 0.085)) / max(w, 0.02) + 0.5);
                    float grid = max(ln.x, ln.y); float fade = saturate(max(w.x, w.y) * 1.3 - 0.25);
                    c.a *= lerp(grid, 0.42, fade);
                }
                else if (_Mode < 2.5) { float e = 1 - abs(i.uv.y * 2 - 1); c *= i.c; c.a *= e * e; }
                return c;
            }
            ENDHLSL
        }
    }
}
