Shader "Pickle/Sky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "PickleCommon.hlsl"
            struct V { float4 cs:SV_POSITION; float3 d:TEXCOORD0; };
            V vert(float4 p:POSITION) { V o; o.cs = TransformObjectToHClip(p.xyz); o.d = p.xyz; return o; }
            half4 frag(V i):SV_Target
            {
                float3 d = normalize(i.d); float y = saturate(d.y);
                half3 c = lerp(_PkHaze.rgb * 1.08, _PkZenith.rgb, smoothstep(0, 0.45, y));
                float2 uv = d.xz / (y + 0.13) * 0.09;
                float t = _Time.y * 0.0012;
                float n = PkNoise(uv + t).b * 0.62 + PkNoise(uv * 2.7 + t * 2).b * 0.26 + PkNoise(uv * 7 - t).g * 0.12 + _PkCover * 0.26;
                float m = smoothstep(0.42, 0.60, n);
                half3 cl = lerp(_PkCloudA.rgb, _PkCloudB.rgb, smoothstep(0.5, 0.72, n + 0.03 * smoothstep(0.2, -0.2, d.x)));
                c = lerp(c, cl, m * 0.9 * smoothstep(0.0, 0.10, y));
                if (_PkNight > 0.5)
                {   // sao và trăng
                    float2 g = d.xz / (y + 0.25) * 46, id = floor(g); float h = frac(sin(dot(id, float2(127.1, 311.7))) * 43758.5), h2 = frac(h * 57.3);
                    c += smoothstep(0.13, 0.0, length(frac(g) - 0.5 - (float2(h2, frac(h2 * 13.7)) - 0.5) * 0.6)) * step(0.90, h) * (0.3 + h2) * smoothstep(0.03, 0.2, y) * (1 - m * 0.8);
                    float mo = dot(d, normalize(float3(-0.20, 0.27, 0.95))); c = lerp(c, half3(1.5, 1.45, 1.25), smoothstep(0.99955, 0.99970, mo)); c += half3(0.10, 0.12, 0.17) * pow(saturate(mo), 240);
                }
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
