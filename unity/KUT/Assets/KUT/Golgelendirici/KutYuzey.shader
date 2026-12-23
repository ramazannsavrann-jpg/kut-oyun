Shader "KUT/Yuzey"
{
    Properties { _Metal("Metal parlaklığı", Range(0,1)) = 0 _Kenar("Kenar ışığı", Range(0,2)) = 0.5 _Isima("Çatlak ışıması", Range(0,1)) = 0 }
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
            half3 isik(Light l, float3 n, float3 v, float3 a, float s)
            {
                float d = saturate(dot(n, l.direction)), k = l.distanceAttenuation * l.shadowAttenuation;
                float h = pow(saturate(dot(n, normalize(l.direction + v))), 38) * s * 1.6;
                return l.color * k * (a * d + h * step(0.001, d));
            }
            half4 yuz(Ara i, bool on : SV_IsFrontFace) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                float3 n = normalize(i.n) * (on ? 1 : -1), v = normalize(GetWorldSpaceViewDir(i.w)), a = i.c.rgb;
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
                float k = pow(1 - saturate(dot(n, v)), 3) * _Kenar * (.35 + .65 * saturate(n.y + .35));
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
            half f(Ara i) : SV_Target { return i.pos.z; }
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
            half4 f(Ara i, bool on : SV_IsFrontFace) : SV_Target { return half4(normalize(i.n) * (on ? 1 : -1), 0); }
            ENDHLSL
        }
    }
}
