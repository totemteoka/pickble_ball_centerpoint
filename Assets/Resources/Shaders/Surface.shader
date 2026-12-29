// Vật liệu chung: màu đỉnh x texture, nhiễu bề mặt, gió, bóng đổ, AO.
Shader "Pickle/Surface"
{
    Properties
    {
        _BaseMap("Map", 2D) = "white" {}
        _BaseColor("Color", Color) = (1,1,1,1)
        _Smooth("Smooth", Range(0,1)) = 0.15
        _Rim("Rim", Range(0,1)) = 0.05
        _Skin("Wrap", Range(0,1)) = 0
        _Trans("Translucent", Range(0,1)) = 0
        _Detail("Detail", Range(0,1)) = 0.15
        _DetailScale("Detail scale", Float) = 0.6
        _Wind("Wind", Float) = 0
        _Bare("No snow", Float) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull", Float) = 2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Cull [_Cull]
        HLSLINCLUDE
        #include "PickleCommon.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST; half4 _BaseColor;
            half _Smooth, _Rim, _Skin, _Trans, _Detail; float _DetailScale, _Wind, _Bare;
        CBUFFER_END
        struct A { float4 p:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; half4 c:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
        struct V { float4 cs:SV_POSITION; float3 ws:TEXCOORD0; half3 n:TEXCOORD1; float2 uv:TEXCOORD2; half4 c:COLOR; };
        float3 Sway(float3 ws, half w)
        {
            float t = _Time.y;
            float a = _Wind * (1 - w) * (1 + _PkGust);     // alpha đỉnh = 1 là đứng yên
            ws.x += (sin(t * 1.3 + ws.z * 0.35 + ws.x * 0.2) + 0.35 * sin(t * 4.1 + ws.x * 2.3 + ws.y)) * a;
            ws.x += a * _PkWindX * 0.9;
            ws.y += 0.5 * sin(t * 1.7 + ws.x * 0.9 + ws.z * 1.1) * a;
            return ws;
        }
        V vert(A i)
        {
            UNITY_SETUP_INSTANCE_ID(i);
            V o; o.ws = Sway(TransformObjectToWorld(i.p.xyz), i.c.a);
            o.cs = TransformWorldToHClip(o.ws); o.n = TransformObjectToWorldNormal(i.n);
            o.uv = TRANSFORM_TEX(i.uv, _BaseMap); o.c = i.c; return o;
        }
        ENDHLSL
        Pass
        {
            Name "Forward" Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            half4 frag(V i, bool face:SV_IsFrontFace):SV_Target
            {
                PkSurf s;
                s.n = normalize(i.n) * (face ? 1 : -1);
                half3 col = SRGBToLinear(i.c.rgb) * _BaseColor.rgb * SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb;
                float2 duv = (abs(s.n.y) > 0.6 ? i.ws.xz : abs(s.n.x) > 0.6 ? i.ws.zy : i.ws.xy) * _DetailScale;
                half2 nz = PkNoise(duv).rg - 0.5; half big = PkNoise(duv * 0.13).g - 0.5;
                s.albedo = col * (1 + (nz.x * 0.7 + nz.y + big * 1.2) * 2 * _Detail);
                s.smooth = _Smooth; s.rim = _Rim; s.skin = _Skin; s.trans = _Trans;
                if (_Bare < 0.5) PkCoat(s, i.ws, 1);
                return half4(PkShade(s, i.ws, i.cs), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster" Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0 Cull Off
            HLSLPROGRAM
            #pragma vertex sv
            #pragma fragment sf
            #pragma multi_compile_instancing
            float3 _LightDirection;
            float4 sv(A i):SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(i);
                float3 ws = Sway(TransformObjectToWorld(i.p.xyz), i.c.a);
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(ws, TransformObjectToWorldNormal(i.n), _LightDirection)));
            }
            half4 sf():SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment df
            #pragma multi_compile_instancing
            half4 df(V i):SV_Target { return i.cs.z; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode"="DepthNormals" }
            ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment nf
            #pragma multi_compile_instancing
            half4 nf(V i, bool face:SV_IsFrontFace):SV_Target { return half4(normalize(i.n) * (face ? 1 : -1), 0); }
            ENDHLSL
        }
    }
}
