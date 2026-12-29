// Mưa, tuyết, lá bay: mọi hạt chuyển động trong vertex shader nên máy không tốn công tính.
Shader "Pickle/Fall"
{
    Properties { _Kind("Kind", Float) = 0 _Tint("Tint", Color) = (1,1,1,1) }   // 0 mưa, 1 tuyết, 2 lá
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "PickleCommon.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _Tint; float _Kind; CBUFFER_END
            struct A { float4 p:POSITION; float2 uv:TEXCOORD0; float4 c:COLOR; };
            struct V { float4 cs:SV_POSITION; float2 uv:TEXCOORD0; half4 c:COLOR; };
            V vert(A i)
            {
                V o; float t = _Time.y; float4 r = i.c; float3 box = _Kind < 1.5 ? float3(34, 12, 36) : float3(34, 5.5, 30);
                float3 vel = _Kind < 0.5 ? float3(_PkWindX * 2.2, -11 - 3 * r.x, 0) : _Kind < 1.5 ? float3(_PkWindX * 1.6, -0.9 - 0.8 * r.x, 0.15) : float3(_PkWindX * (1.6 + r.x), -0.45 - 0.3 * r.y, 0.3 * (r.z - 0.5));
                float3 p = frac(i.p.xyz + vel * t / box) * box - float3(17, 0, 19), eye = normalize(_WorldSpaceCameraPos - p); float2 q = i.uv - 0.5; float a = 1;
                if (_Kind < 0.5) { float3 ax = normalize(vel); p += normalize(cross(ax, eye)) * q.x * 0.022 + ax * q.y * 0.62; a = 0.36; }
                else if (_Kind < 1.5) { p.xz += float2(sin(t * 1.1 + r.y * 40), cos(t * 0.9 + r.z * 40)) * 0.32; float s = 0.035 + 0.055 * r.z; p += (UNITY_MATRIX_V[0].xyz * q.x + UNITY_MATRIX_V[1].xyz * q.y) * s * 2; a = 0.92; }
                else { p.y += sin(t * 2.1 + r.x * 30) * 0.35; float u = t * (2 + r.y * 3) + r.z * 20, w = t * (1.3 + r.x) + r.y * 9; float3 X = float3(cos(u), sin(u) * 0.6, sin(u) * 0.8), Y = float3(sin(w) * 0.5, cos(w), 0.4); p += X * q.x * 0.20 + Y * q.y * 0.13; }
                a *= smoothstep(1.2, 3.5, distance(p, _WorldSpaceCameraPos)) * smoothstep(0, 0.12, p.y) * smoothstep(box.y, box.y * 0.86, p.y);
                Light l = GetMainLight(); half3 lit = PkAmbient(half3(0, 0.6, 0)) * 1.15 + l.color * (_Kind < 0.5 ? 0.12 : 0.42);
                o.c = half4(_Tint.rgb * lerp(0.75, 1.15, r.x) * lit, a); o.cs = TransformWorldToHClip(p); o.uv = i.uv * 2 - 1; return o;
            }
            half4 frag(V i):SV_Target
            {
                half4 c = i.c; if (_Kind < 0.5) c.a *= 1 - abs(i.uv.x); else if (_Kind < 1.5) c.a *= smoothstep(1, 0.35, length(i.uv)); else c.a *= step(abs(i.uv.y), 1 - i.uv.x * i.uv.x); return c;
            }
            ENDHLSL
        }
    }
}
