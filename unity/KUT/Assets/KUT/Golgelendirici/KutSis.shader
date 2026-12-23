Shader "KUT/Sis"
{
    Properties { _Gun("", Color) = (1,1,1,1) _Gece("", Color) = (1,1,1,1) _Boy("", Vector) = (20,.86,0,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-50" "RenderType"="Transparent" } Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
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
            struct A { float4 p : SV_POSITION; float3 w : TEXCOORD0; };
            A g(float4 p : POSITION) { A o; o.w = TransformObjectToWorld(p.xyz); o.p = TransformWorldToHClip(o.w); return o; }
            half4 f(A i) : SV_Target { float r = length(i.w.xz - float2(0, -12)), n = gur(i.w.xz * .008 + _Time.y * .002).r; return half4(unity_FogColor.rgb, smoothstep(62, 96, r + (n - .5) * 34)); }
            ENDHLSL
        }
    }
}
