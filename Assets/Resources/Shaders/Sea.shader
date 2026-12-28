Shader "Pickle/Sea"
{
    Properties { _Waves("Waves", 2D) = "bump" {} _ShoreZ("Shore z", Float) = 42 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "PickleCommon.hlsl"
            TEXTURE2D(_Waves); SAMPLER(sampler_Waves);
            CBUFFER_START(UnityPerMaterial) float4 _Waves_ST; float _ShoreZ; CBUFFER_END
            struct V { float4 cs:SV_POSITION; float3 ws:TEXCOORD0; };
            V vert(float4 p:POSITION) { V o; o.ws = TransformObjectToWorld(p.xyz); o.cs = TransformWorldToHClip(o.ws); return o; }
            half3 W(float2 uv) { return SAMPLE_TEXTURE2D(_Waves, sampler_Waves, uv).xyz * 2 - 1; }
            half4 frag(V i):SV_Target
            {
                float t = _Time.y; float2 p = i.ws.xz;
                float dist = distance(i.ws, _WorldSpaceCameraPos), far = saturate(dist / 260);
                half3 w = W(p * float2(0.035, 0.075) + t * float2(0.012, 0.022)) + W(p * float2(0.011, 0.026) - t * float2(0.006, 0.010));
                w += W(p * float2(0.14, 0.30) + t * float2(0.03, 0.05)) * (1 - far);
                half3 n = normalize(half3(w.x * 0.5, 2.2 + far * 1.5, w.y * 0.9));
                half3 v = normalize(_WorldSpaceCameraPos - i.ws), l = _MainLightPosition.xyz;
                half fr = 0.05 + 0.95 * pow(1 - saturate(dot(n, v)), 4.0);
                float shore = p.y - _ShoreZ + sin(p.x * 0.17) * 1.6 + sin(p.x * 0.06 + 1) * 2.0;
                half3 deep = lerp(half3(0.16, 0.36, 0.38), half3(0.025, 0.115, 0.19), saturate(shore / 38));
                half3 sky = lerp(half3(0.62, 0.70, 0.76), half3(0.32, 0.46, 0.62), saturate(reflect(-v, n).y * 2.2));
                half3 c = lerp(deep, sky, fr * 0.82) * _PkSea.rgb;
                half3 h = normalize(l + v);
                c += _MainLightColor.rgb * pow(saturate(dot(n, h)), 90) * 0.9 * (1 - _PkNight * 0.85);
                half sparkle = PkNoise(p * float2(0.09, 0.35) + t * 0.03).r * PkNoise(p * float2(0.13, 0.41) - t * 0.04).r;
                c += smoothstep(0.42, 0.62, sparkle) * 0.35 * (1 - far) * _PkSea.rgb;
                // sóng bạc vào bờ
                float fo = 0; float nz = PkNoise(p * float2(0.05, 0.12)).g;
                [unroll] for (int k = 0; k < 3; k++)
                {
                    float c0 = frac(t * 0.045 + k / 3.0), at = (1 - c0) * 17 - 0.6;
                    fo += smoothstep(1.1 + at * 0.05, 0, abs(shore - at + (nz - 0.5) * 5)) * smoothstep(0, 0.25, c0) * smoothstep(0.36, 0.55, nz + c0 * 0.25);
                }
                fo += smoothstep(1.4, 0, shore + (nz - .5) * 3) * 0.8;
                c = lerp(c, half3(0.88, 0.92, 0.92) * min(_PkSea.rgb * 1.3, 1), saturate(fo) * 0.85);
                return half4(PkHaze(c, i.ws), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment df
            #include "PickleCommon.hlsl"
            float4 vert(float4 p:POSITION):SV_POSITION { return TransformObjectToHClip(p.xyz); }
            half4 df(float4 p:SV_POSITION):SV_Target { return p.z; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode"="DepthNormals" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment nf
            #include "PickleCommon.hlsl"
            float4 vert(float4 p:POSITION):SV_POSITION { return TransformObjectToHClip(p.xyz); }
            half4 nf():SV_Target { return half4(0, 1, 0, 0); }
            ENDHLSL
        }
    }
}
