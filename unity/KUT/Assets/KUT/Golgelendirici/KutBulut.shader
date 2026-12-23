Shader "KUT/Bulut"
{
    Properties { _Gun("", Color) = (1,1,1,1) _Gece("", Color) = (1,1,1,1) _Boy("", Vector) = (20,.86,0,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-60" "RenderType"="Transparent" } ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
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
            struct A { float4 p : SV_POSITION; float3 n : TEXCOORD0; float3 v : TEXCOORD1; };
            A g(float4 p : POSITION, float3 n : NORMAL) { A o; float3 w = TransformObjectToWorld(p.xyz); w.x += sin(_Time.y * .02) * 16; o.n = normalize(TransformObjectToWorldNormal(n)); o.v = normalize(_WorldSpaceCameraPos - w); o.p = TransformWorldToHClip(w); return o; }
            half4 f(A i) : SV_Target { float3 q = normalize(i.n); float k = abs(dot(q, normalize(i.v))), l = smoothstep(-.55, .85, q.y * .7 + dot(q, normalize(float3(.6,.55,.5))) * .6); float3 c = lerp(_Gun.rgb, _Gece.rgb, _KutUyanis); return half4(lerp(c * lerp(float3(.74,.6,.68), float3(.5,.35,.5), _KutUyanis), c * 1.12, l), smoothstep(.08, .72, k) * .82); }
            ENDHLSL
        }
    }
}
