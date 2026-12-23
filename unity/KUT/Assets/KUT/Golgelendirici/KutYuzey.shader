Shader "KUT/Yuzey"
{
    Properties { _Metal("Metal parlaklığı", Range(0,1)) = 0 _Kenar("Kenar ışığı", Range(0,2)) = 0.5 _Isima("Çatlak ışıması", Range(0,1)) = 0 _Agac("Ağaç", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Cull Off
        Pass
        {
            Name "ForwardLit" Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex kose
            #pragma fragment yuz
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "KutOrtak.hlsl"
            TEXTURE2D(_KutTas); SAMPLER(sampler_KutTas); TEXTURE2D(_KutAhsap); TEXTURE2D(_KutKumas);
            half3 uc(TEXTURE2D_PARAM(t, sm), float3 p, float3 k) { return SAMPLE_TEXTURE2D(t, sm, p.zy).rgb * k.x + SAMPLE_TEXTURE2D(t, sm, p.xz).rgb * k.y + SAMPLE_TEXTURE2D(t, sm, p.xy).rgb * k.z; }
            // düz renkli modele fotoğraf dokusu giydirir: renksiz yer taş, kahverengi ahşap, canlı renk kumaş
            float3 giydir(float3 a, float3 w, inout float3 n)
            {
                float3 k = pow(abs(n), 4); k /= k.x + k.y + k.z; half mx = max(a.r, max(a.g, a.b)), mn = min(a.r, min(a.g, a.b)), s = (mx - mn) / max(mx, .02), kah = saturate((a.r - a.g) * 14) * saturate((a.g - a.b) * 18) * saturate((.34 - a.r) * 9); half tas = saturate((.42 - s) * 5), ahs = (1 - tas) * kah, kum = 1 - tas - ahs;
                half3 T = uc(TEXTURE2D_ARGS(_KutTas, sampler_KutTas), w * lerp(.5, .16, _Isima), k) * 4.6, A = uc(TEXTURE2D_ARGS(_KutAhsap, sampler_KutTas), w * .8, k) * 4.6, K = uc(TEXTURE2D_ARGS(_KutKumas, sampler_KutTas), w * 1.3, k) * 4.6; half3 d = T * tas + A * ahs + K * kum; half l = dot(d, .333);
                n = normalize(n + (ddx(l) * normalize(ddx(w) + 1e-5) + ddy(l) * normalize(ddy(w) + 1e-5)) * -.8 * (1 - kum * .7)); half g = dot(a, half3(.3, .55, .15)); return lerp(g.xxx, a, lerp(.6, .82, kum)) * lerp(1, lerp(l.xxx, d, .5), .92) * .92;
            }
            half4 yuz(Ara i, bool on : SV_IsFrontFace) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i); kes(i.w, i.pos);
                float3 n = normalize(i.n) * (on || _Agac > .5 ? 1 : -1), v = normalize(GetWorldSpaceViewDir(i.w)), a = i.c.rgb; if (_Metal < .1) a = giydir(a, i.w, n);
                float2 ekran = GetNormalizedScreenSpaceUV(i.pos); AmbientOcclusionFactor ao = GetScreenSpaceAmbientOcclusion(ekran);
                Light m = GetMainLight(TransformWorldToShadowCoord(i.w), i.w, half4(1,1,1,1));
                half3 r = isik(m, n, v, a, _Metal) * ao.directAmbientOcclusion + SampleSH(n) * a * ao.indirectAmbientOcclusion;
                InputData inputData = (InputData)0; inputData.positionWS = i.w; inputData.normalizedScreenSpaceUV = ekran;
                #if defined(_ADDITIONAL_LIGHTS)
                uint pixelLightCount = GetAdditionalLightsCount();
                #if USE_CLUSTER_LIGHT_LOOP
                [loop] for (uint q = 0; q < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); q++) r += isik(GetAdditionalLight(q, i.w, half4(1,1,1,1)), n, v, a, _Metal);
                #endif
                LIGHT_LOOP_BEGIN(pixelLightCount)
                    r += isik(GetAdditionalLight(lightIndex, i.w, half4(1,1,1,1)), n, v, a, _Metal);
                LIGHT_LOOP_END
                #endif
                float k = pow(1 - saturate(dot(n, v)), 3) * _Kenar * .25 * (.35 + .65 * saturate(n.y + .35));
                r += _KutKenarRenk.rgb * k + half3(5.2, 1.1, .16) * i.g.x * _Isima * _KutUyanis * (.75 + .25 * sin(_Time.y * 2));
                return half4(MixFog(r, i.g.y), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster" Tags { "LightMode"="ShadowCaster" } ZWrite On ColorMask 0
            HLSLPROGRAM
            #pragma vertex g
            #pragma fragment f
            #pragma multi_compile_instancing
            #include "KutOrtak.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 g(Girdi i) : SV_POSITION { UNITY_SETUP_INSTANCE_ID(i); float4 p = TransformWorldToHClip(ApplyShadowBias(TransformObjectToWorld(i.p.xyz), TransformObjectToWorldNormal(i.n), _LightDirection)); return ApplyShadowClamping(p); }
            half4 f() : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex kose
            #pragma fragment f
            #pragma multi_compile_instancing
            #include "KutOrtak.hlsl"
            half f(Ara i) : SV_Target { kes(i.w, i.pos); return i.pos.z; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode"="DepthNormals" } ZWrite On
            HLSLPROGRAM
            #pragma vertex kose
            #pragma fragment f
            #pragma multi_compile_instancing
            #include "KutOrtak.hlsl"
            half4 f(Ara i, bool on : SV_IsFrontFace) : SV_Target { kes(i.w, i.pos); return half4(normalize(i.n) * (on ? 1 : -1), 0); }
            ENDHLSL
        }
    }
}
