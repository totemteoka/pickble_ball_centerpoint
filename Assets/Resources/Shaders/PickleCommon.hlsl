#ifndef PICKLE_COMMON
#define PICKLE_COMMON
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

float4 _PkSky, _PkEquator, _PkGround;   // ánh sáng môi trường 3 tầng
float4 _PkZenith, _PkCloudA, _PkCloudB, _PkSea; float4 _PkFallAt; float _PkNight, _PkFall, _PkGlow;   // trời, biển theo buổi
float4 _PkHaze;                         // rgb màu sương biển, a mật độ
TEXTURE2D(_PkNoise); SAMPLER(sampler_PkNoise);

half3 PkAmbient(half3 n)
{
    return n.y > 0 ? lerp(_PkEquator.rgb, _PkSky.rgb, n.y) : lerp(_PkEquator.rgb, _PkGround.rgb, -n.y);
}
half3 PkHaze(half3 c, float3 ws)
{
    float d = max(0, distance(ws, _WorldSpaceCameraPos) - 18);
    return lerp(c, _PkHaze.rgb, 1 - exp(-d * _PkHaze.a));
}
half3 PkNoise(float2 uv) { return SAMPLE_TEXTURE2D(_PkNoise, sampler_PkNoise, uv).rgb; }

struct PkSurf { half3 albedo; half3 n; half smooth; half rim; half skin; half trans; };

half3 PkShade(PkSurf s, float3 ws, float4 cs)
{
    Light l = GetMainLight(TransformWorldToShadowCoord(ws));
    // ban đêm: đèn sân chỉ sáng quanh sân
    l.color *= lerp(1, lerp(0.07, 1, smoothstep(25, 9, length((ws.xz - _PkFallAt.xy) * float2(0.95, 0.80) * _PkFallAt.z))), _PkFall);
    half3 v = normalize(_WorldSpaceCameraPos - ws);
    half sh = l.shadowAttenuation;
    half nl = dot(s.n, l.direction);
    half dif = lerp(saturate(nl), saturate(nl * 0.72 + 0.28) , s.skin);
    half ao = 1, aoD = 1;
    #if defined(_SCREEN_SPACE_OCCLUSION)
        AmbientOcclusionFactor f = GetScreenSpaceAmbientOcclusion(GetNormalizedScreenSpaceUV(cs));
        ao = f.indirectAmbientOcclusion; aoD = f.directAmbientOcclusion;
    #endif
    half3 lit = l.color * dif * sh * aoD;
    // rìa bóng trên da ửng ấm
    lit += l.color * half3(0.20, 0.05, 0.02) * s.skin * saturate(1 - abs(nl) * 2.2) * sh;
    lit += l.color * s.trans * saturate(-nl) * sh * half3(0.75, 0.9, 0.35);
    // nắng hắt từ mặt sân lên
    half3 bounce = l.color * _PkGround.rgb * 0.35 * saturate(0.4 - s.n.y * 0.6);
    half3 c = s.albedo * (lit + (PkAmbient(s.n) + bounce) * ao);
    half3 h = normalize(l.direction + v);
    half p = exp2(2 + s.smooth * 8);
    half fr = pow(1 - saturate(dot(s.n, v)), 4);
    c += l.color * pow(saturate(dot(s.n, h)), p) * (p + 8) * 0.012 * s.smooth * saturate(nl * 4) * sh;
    c += (PkAmbient(reflect(-v, s.n)) * fr * (s.smooth * 0.5 + s.rim)) * ao;
    return PkHaze(c, ws);
}
#endif
