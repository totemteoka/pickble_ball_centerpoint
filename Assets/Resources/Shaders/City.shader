// Nhà cao tầng: ô cửa sổ tính theo mét (uv), đêm sáng đèn ngẫu nhiên. Màu đỉnh = tường, alpha = hạt giống.
Shader "Pickle/City"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+5" }
        HLSLINCLUDE
        #include "PickleCommon.hlsl"
        struct A { float4 p:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; half4 c:COLOR; };
        struct V { float4 cs:SV_POSITION; float3 ws:TEXCOORD0; half3 n:TEXCOORD1; float2 uv:TEXCOORD2; half4 c:COLOR; };
        V vert(A i) { V o; o.ws = TransformObjectToWorld(i.p.xyz); o.cs = TransformWorldToHClip(o.ws); o.n = TransformObjectToWorldNormal(i.n); o.uv = i.uv; o.c = i.c; return o; }
        float Hash(float2 p) { return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.547); }
        ENDHLSL
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            half4 frag(V i):SV_Target
            {
                float seed = floor(i.c.a * 255 + 0.5); float2 cell = float2(2.2 + frac(seed * 0.37) * 1.8, 3.3), q = i.uv / cell, id = floor(q), f = frac(q), w = fwidth(q);
                float2 m = lerp(float2(0.10, 0.18), float2(0.24, 0.30), frac(seed * 0.71));
                float2 e = saturate((0.5 - m - abs(f - 0.5)) / max(w, 0.02) + 0.5); float fade = saturate(max(w.x, w.y) * 1.6 - 0.35);
                float area = (1 - 2 * m.x) * (1 - 2 * m.y), win = lerp(e.x * e.y, area, fade) * step(i.n.y, 0.5);
                float h = Hash(id + seed * 7.3), on = step(0.60 - 0.12 * frac(seed * 0.13), h); on = lerp(on, 0.42, fade);
                half3 warm = lerp(half3(1.5, 0.95, 0.42), half3(0.85, 1.05, 1.35), step(0.82, Hash(id.yx + seed)));
                half3 wall = SRGBToLinear(i.c.rgb) * (0.85 + 0.3 * PkNoise(i.uv * 0.02).g);
                PkSurf s; s.n = normalize(i.n); s.albedo = lerp(wall, half3(0.045, 0.075, 0.11), win); s.smooth = lerp(0.08, 0.7, win); s.rim = win * 0.8; s.skin = 0; s.trans = 0; PkCoat(s, i.ws, 1);
                half3 c = PkShade(s, i.ws, i.cs); float d = max(0, distance(i.ws, _WorldSpaceCameraPos) - 18);
                c += warm * win * on * _PkGlow * (0.35 + 0.65 * h) * exp(-d * _PkHaze.a * 0.7);
                return half4(c, 1);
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
