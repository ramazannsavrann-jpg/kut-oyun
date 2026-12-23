Shader "KUT/Parilti"
{
    Properties { _Gun("", Color) = (1,1,1,1) _Gece("", Color) = (1,1,1,1) _Boy("", Vector) = (20,.86,0,0) [HideInInspector] _Son("", Float) = 1 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+50" "RenderType"="Transparent" } Cull Off ZWrite Off Blend SrcAlpha [_Son]
        Pass
        {
            HLSLPROGRAM
            #pragma vertex g
            #pragma fragment f
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Gun, _Gece, _Boy;
            CBUFFER_END
            float _KutUyanis; float4 _KutBen; TEXTURE2D(_KutGurultu); SAMPLER(sampler_KutGurultu);
            #define gur(p) SAMPLE_TEXTURE2D(_KutGurultu, sampler_KutGurultu, p)
            struct A { float4 p : SV_POSITION; float4 c : TEXCOORD0; float2 u : TEXCOORD1; };
            A g(float4 p : POSITION, float4 c : COLOR, float2 u : TEXCOORD0) { A o; o.p = TransformObjectToHClip(p.xyz); o.c = c; o.u = u; return o; }
            half4 f(A i) : SV_Target { float d = saturate(1 - length(i.u)); return half4(i.c.rgb * _Gun.rgb * 1.6, i.c.a * _Gun.a * lerp(1, d * d * (1 + 2 * d) , step(.001, dot(i.u, i.u)) )); }
            ENDHLSL
        }
    }
}
