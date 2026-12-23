Shader "KUT/Kapi"
{
    // yol taşının arasındaki dönen ışık
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-10" "RenderType" = "Transparent" } Cull Off ZWrite Off Blend One OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex g
            #pragma fragment f
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_KutGurultu); SAMPLER(sampler_KutGurultu);
            struct A { float4 p : SV_POSITION; float2 u : TEXCOORD0; };
            A g(float4 p : POSITION, float2 u : TEXCOORD0) { A o; o.p = TransformObjectToHClip(p.xyz); o.u = u * 2 - 1; return o; }
            half4 f(A i) : SV_Target
            {
                float r = length(i.u), a = atan2(i.u.y, i.u.x) / 6.2832; float2 q = float2(a * 2 + r * .9 - _Time.y * .12, r * .55 - _Time.y * .16); half n = SAMPLE_TEXTURE2D(_KutGurultu, sampler_KutGurultu, q).r * .6 + SAMPLE_TEXTURE2D(_KutGurultu, sampler_KutGurultu, float2(a * 5 - r + _Time.y * .1, r * 1.3 - _Time.y * .3)).g * .4;
                half k = smoothstep(1, .72, r + (n - .5) * .35), kn = smoothstep(.5, .9, r) * k; half3 c = lerp(half3(.1, .03, .3), half3(.5, .22, 1.5), saturate(n * 1.9 - .5)) + half3(.9, .5, 2.2) * kn * n; return half4(c * k, k * .75);
            }
            ENDHLSL
        }
    }
}
