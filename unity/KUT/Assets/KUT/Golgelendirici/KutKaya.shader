Shader "KUT/Kaya"
{
    // karlı kaya: üstte kalan yüzler kar tutar; kahramanın önüne gelince seyrelir
    Properties { _Res ("Resim", 2D) = "white" {} [Normal] _Nor ("Normal", 2D) = "bump" {} _Gun ("Renk", Color) = (1,1,1,1) _Kar ("Kar", Float) = 1 }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" "RenderType" = "Opaque" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        CBUFFER_START(UnityPerMaterial) half4 _Gun; float _Kar; CBUFFER_END
        TEXTURE2D(_Res); SAMPLER(sampler_Res); TEXTURE2D(_Nor); float _KutKes;
        struct G { float4 p : POSITION; float3 n : NORMAL; float4 t : TANGENT; float2 u : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID }; struct V { float4 pos : SV_POSITION; float3 w : TEXCOORD0; half3 n : TEXCOORD1; float2 u : TEXCOORD2; half f : TEXCOORD3; half4 t : TEXCOORD4; };
        V kose(G i) { V o; UNITY_SETUP_INSTANCE_ID(i); o.w = TransformObjectToWorld(i.p.xyz); o.pos = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.t = half4(TransformObjectToWorldDir(i.t.xyz), i.t.w); o.u = i.u; o.f = ComputeFogFactor(o.pos.z); return o; }
        void sey(float3 w, float4 p) { float3 v = TransformWorldToView(w); float z = -v.z; if (_KutKes > 0 && (z < _KutKes * .55 || z < _KutKes - 1.2 && length(v.xy / z) < .2) && (fmod(p.x, 3) >= 1 || fmod(p.y, 3) >= 1)) discard; }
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
            half4 f(V i) : SV_Target { sey(i.w, i.pos); half3 a = SAMPLE_TEXTURE2D(_Res, sampler_Res, i.u).rgb * _Gun.rgb, m = UnpackNormal(SAMPLE_TEXTURE2D(_Nor, sampler_Res, i.u)), n0 = normalize(i.n), b = cross(n0, i.t.xyz) * i.t.w, n = normalize(m.x * i.t.xyz + m.y * b + m.z * n0); half k = _Kar * smoothstep(.62, .84, n.y * .65 + n0.y * .35 + (dot(a, .33) - .3) * .35); a = lerp(a, half3(.58, .64, .74), k); n = normalize(lerp(n, n0, k * .7)); Light l = GetMainLight(TransformWorldToShadowCoord(i.w)); half3 c = a * (l.color * saturate(dot(n, l.direction)) * l.shadowAttenuation + SampleSH(n)); return half4(MixFog(c, i.f), 1); }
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
            float3 _LightDirection;
            float4 g(G i) : SV_POSITION { UNITY_SETUP_INSTANCE_ID(i); return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(TransformObjectToWorld(i.p.xyz), TransformObjectToWorldNormal(i.n), _LightDirection))); }
            half4 f() : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode" = "DepthOnly" } ColorMask R
            HLSLPROGRAM
            #pragma vertex kose
            #pragma fragment f
            #pragma multi_compile_instancing
            half f(V i) : SV_Target { sey(i.w, i.pos); return i.pos.z; }
            ENDHLSL
        }
    }
}
