Shader "KUT/Cam"
{
    // çam: gövde ve dal kartları, hafif rüzgâr; kahramanın önüne gelince seyrelir
    Properties { _Res ("Resim", 2D) = "white" {} _Gun ("Renk", Color) = (1,1,1,1) _Kes ("Kesme", Float) = .4 _Kar ("Kar", Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "AlphaTest" "RenderType" = "TransparentCutout" } Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        CBUFFER_START(UnityPerMaterial) half4 _Gun; float _Kes, _Kar; CBUFFER_END
        TEXTURE2D(_Res); SAMPLER(sampler_Res); float _KutKes, _KutUyanis;
        struct G { float4 p : POSITION; float3 n : NORMAL; float2 u : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID }; struct V { float4 pos : SV_POSITION; float3 w : TEXCOORD0; half3 n : TEXCOORD1; float2 u : TEXCOORD2; half f : TEXCOORD3; };
        float3 yel(float3 w, float y) { float f = dot(w.xz, float2(.2, .15)), k = max(0, y) * .012; w.x += k * sin(_Time.y * 1.3 + f + y * .5); w.z += k * .7 * sin(_Time.y * 1.05 + f * 1.3); return w; }
        V kose(G i) { V o; UNITY_SETUP_INSTANCE_ID(i); o.w = TransformObjectToWorld(i.p.xyz); o.w = yel(o.w, o.w.y - UNITY_MATRIX_M._m13); o.pos = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.u = i.u; o.f = ComputeFogFactor(o.pos.z); return o; }
        void sey(float3 w, float4 p) { float3 v = TransformWorldToView(w); float z = -v.z; if (_KutKes > 0 && z < _KutKes - 1.2 && length(v.xy / z) < .5 && (fmod(p.x, 4) >= 1 || fmod(p.y, 4) >= 1)) discard; }
        ENDHLSL
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex kose
            #pragma fragment f
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            half4 f(V i) : SV_Target { half4 a = SAMPLE_TEXTURE2D(_Res, sampler_Res, i.u); clip(a.a - _Kes); sey(i.w, i.pos); half3 n = normalize(i.n); Light l = GetMainLight(TransformWorldToShadowCoord(i.w)); half d = saturate(dot(n, l.direction) * .7 + .3); half kr = _Kar * saturate((n.y - .12) * 1.7 + (a.g - .3) * 1.6 + (i.u.y - .5) * .5); a.rgb = lerp(a.rgb, half3(.66, .72, .82), saturate(kr)); half3 c = a.rgb * lerp(_Gun.rgb, 1, saturate(kr)) * (l.color * d * l.shadowAttenuation + SampleSH(n)); return half4(MixFog(c, i.f), 1); }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode" = "ShadowCaster" } ColorMask 0
            HLSLPROGRAM
            #pragma vertex g
            #pragma fragment f
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection; struct S { float4 pos : SV_POSITION; float2 u : TEXCOORD0; };
            S g(G i) { S o; UNITY_SETUP_INSTANCE_ID(i); float3 w = TransformObjectToWorld(i.p.xyz); w = yel(w, w.y - UNITY_MATRIX_M._m13); o.pos = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(w, TransformObjectToWorldNormal(i.n), _LightDirection))); o.u = i.u; return o; }
            half4 f(S i) : SV_Target { clip(SAMPLE_TEXTURE2D(_Res, sampler_Res, i.u).a - _Kes); return 0; }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode" = "DepthOnly" } ColorMask R
            HLSLPROGRAM
            #pragma vertex kose
            #pragma fragment f
            #pragma multi_compile_instancing
            half f(V i) : SV_Target { clip(SAMPLE_TEXTURE2D(_Res, sampler_Res, i.u).a - _Kes); sey(i.w, i.pos); return i.pos.z; }
            ENDHLSL
        }
    }
}
