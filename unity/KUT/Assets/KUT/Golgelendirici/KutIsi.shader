Shader "KUT/Isi"
{
    Properties { _Guc("Parlaklık", Float) = 2.6 _Metal("", Float) = 0 _Kenar("", Float) = 0 _Isima("Bulut (gece söner)", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" } Cull Off
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex g
            #pragma fragment f
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Guc, _Metal, _Kenar, _Isima;
            CBUFFER_END
            float _KutUyanis;
            struct A { float4 p : SV_POSITION; float4 c : TEXCOORD0; float s : TEXCOORD1; };
            A g(float4 p : POSITION, float4 c : COLOR) { A o; o.p = TransformObjectToHClip(p.xyz); o.c = c * c; o.s = ComputeFogFactor(o.p.z); return o; }
            half4 f(A i) : SV_Target { return half4(lerp(MixFog(i.c.rgb * _Guc, i.s), i.c.rgb * lerp(float3(1,.86,.72), float3(.13,.035,.06), _KutUyanis), _Isima), 1); }
            ENDHLSL
        }
    }
}
