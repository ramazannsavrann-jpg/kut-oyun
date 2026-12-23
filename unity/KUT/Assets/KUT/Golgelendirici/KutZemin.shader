Shader "KUT/Zemin"
{
    Properties { _Renk("Renk", 2D) = "white" {} _A("Çimen", 2D) = "white" {} [Normal] _AN("Çimen N", 2D) = "bump" {} _B("Toprak", 2D) = "white" {} [Normal] _BN("Toprak N", 2D) = "bump" {} _D("Kaya", 2D) = "white" {} [Normal] _DN("Kaya N", 2D) = "bump" {} _Metal("Metal parlaklığı", Range(0,1)) = 0 _Kenar("Kenar ışığı", Range(0,2)) = 0.5 _Isima("Çatlak ışıması", Range(0,1)) = 0 _Agac("Ağaç", Float) = 0 }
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
            TEXTURE2D(_Renk); SAMPLER(sampler_Renk); TEXTURE2D(_A); SAMPLER(sampler_A); TEXTURE2D(_AN); TEXTURE2D(_B); TEXTURE2D(_BN); TEXTURE2D(_D); TEXTURE2D(_DN); float4 _KutAlan; float _KutKar;
            half4 yuz(Ara i, bool on : SV_IsFrontFace) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i); kes(i.w, i.pos);
                float3 n = normalize(i.n) * (on ? 1 : -1), v = normalize(GetWorldSpaceViewDir(i.w)); float2 u = i.w.xz;
                // eski boyama yalnız nerenin çimen nerenin toprak olduğunu söyler
                half3 e = SAMPLE_TEXTURE2D(_Renk, sampler_Renk, (float2(-i.w.x, i.w.z) - _KutAlan.xy) * _KutAlan.zw).rgb; half yes = saturate((e.g - e.r * .86) * 9), sr = SAMPLE_TEXTURE2D(_KutGurultu, sampler_KutGurultu, u * .037).r;
                half3 a0 = lerp(SAMPLE_TEXTURE2D(_A, sampler_A, u * .3).rgb, SAMPLE_TEXTURE2D(_A, sampler_A, u.yx * .083 + .37).rgb, .45) * lerp(half3(.62, .74, .5), half3(1.02, 1.07, 1.14), _KutKar), b0 = SAMPLE_TEXTURE2D(_B, sampler_A, u * .34).rgb * half3(1.12, 1.08, 1.02), d0 = SAMPLE_TEXTURE2D(_D, sampler_A, u * .2).rgb * .8;
                half yg = SAMPLE_TEXTURE2D(_KutGurultu, sampler_KutGurultu, u * .013 + .3).g; a0 = lerp(a0, half3(.55, .61, .71) * (.66 + .5 * dot(a0, .33) + .5 * (yg - .5) + .35 * (sr - .5)), _KutKar * .88); half3 buz = half3(.3, .52, .62); half gol = _KutKar * saturate((.48 - e.r / max(e.b, .01)) * 14); b0 = lerp(b0, lerp((dot(b0, .33) * .6 + .055) * half3(1.4, 1.14, .93), a0, .5 * saturate((sr - .42) * 5)), _KutKar);
                half tb = saturate((.5 - yes + (dot(b0, .33) - dot(a0, .33) * (1 - _KutKar) - .12 * _KutKar) * 1.2 + (sr - .5) * .35) * 3 + .5), td = saturate((lerp(.8, .74, _KutKar) - n.y + (dot(d0, .33) - .3) * .4) * 5);
                half3 nt = lerp(lerp(UnpackNormal(SAMPLE_TEXTURE2D(_AN, sampler_A, u * .3)), UnpackNormal(SAMPLE_TEXTURE2D(_BN, sampler_A, u * .34)), tb), UnpackNormal(SAMPLE_TEXTURE2D(_DN, sampler_A, u * .2)), td); n = normalize(float3(n.x + nt.x, n.y, n.z + nt.y));
                float3 a = lerp(lerp(a0, b0, tb), d0, td) * (.84 + .36 * sr); half ct = SAMPLE_TEXTURE2D(_KutGurultu, sampler_KutGurultu, u * .11).g; a = lerp(a, buz * (.8 + .5 * sr) + .5 * smoothstep(.035, .0, abs(ct - .5)), gol); n = normalize(lerp(n, float3(nt.x * .12, 1, nt.y * .12), gol)); half parla = max(_Metal, gol);
                float2 ekran = GetNormalizedScreenSpaceUV(i.pos); AmbientOcclusionFactor ao = GetScreenSpaceAmbientOcclusion(ekran);
                Light m = GetMainLight(TransformWorldToShadowCoord(i.w), i.w, half4(1,1,1,1));
                half3 r = isik(m, n, v, a, parla) * ao.directAmbientOcclusion + SampleSH(n) * a * ao.indirectAmbientOcclusion;
                InputData inputData = (InputData)0; inputData.positionWS = i.w; inputData.normalizedScreenSpaceUV = ekran;
                #if defined(_ADDITIONAL_LIGHTS)
                uint pixelLightCount = GetAdditionalLightsCount();
                #if USE_CLUSTER_LIGHT_LOOP
                [loop] for (uint q = 0; q < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); q++) r += isik(GetAdditionalLight(q, i.w, half4(1,1,1,1)), n, v, a, parla);
                #endif
                LIGHT_LOOP_BEGIN(pixelLightCount)
                    r += isik(GetAdditionalLight(lightIndex, i.w, half4(1,1,1,1)), n, v, a, parla);
                LIGHT_LOOP_END
                #endif
                float k = 0; r += gol * unity_FogColor.rgb * pow(1 - saturate(dot(n, v)), 3) * .8;
                r += _KutKenarRenk.rgb * k + half3(5.2, 1.1, .16) * i.g.x * _Isima * _KutUyanis * (.75 + .25 * sin(_Time.y * 2));
                return half4(MixFog(r, i.g.y), 1);
            }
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
