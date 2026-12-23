Shader "KUT/Golge"
{
    Properties { _Gun("", Color) = (1,1,1,1) _Gece("", Color) = (1,1,1,1) _Boy("", Vector) = (20,.86,0,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-40" "RenderType"="Transparent" } ZWrite Off Blend SrcAlpha OneMinusSrcAlpha Offset -1,-1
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
            struct A { float4 p : SV_POSITION; float2 u : TEXCOORD0; };
            A g(float4 p : POSITION) { A o; o.p = TransformObjectToHClip(p.xyz); o.u = p.xz; return o; }
            half4 f(A i) : SV_Target { return half4(_Gun.rgb, _Gun.a * smoothstep(1, .35, length(i.u))); }
            ENDHLSL
        }
    }
}
