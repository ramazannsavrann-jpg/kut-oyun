Shader "KUT/Su"
{
    Properties { _Gun("", Color) = (1,1,1,1) _Gece("", Color) = (1,1,1,1) _Boy("", Vector) = (20,.86,0,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" } Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex g
            #pragma fragment f
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Gun, _Gece, _Boy;
            CBUFFER_END
            float _KutUyanis; float4 _KutBen; TEXTURE2D(_KutGurultu); SAMPLER(sampler_KutGurultu);
            #define gur(p) SAMPLE_TEXTURE2D(_KutGurultu, sampler_KutGurultu, p)
            struct A { float4 p : SV_POSITION; float3 w : TEXCOORD0; float2 e : TEXCOORD1; };
            A g(float4 p : POSITION, float2 u : TEXCOORD0) { A o; o.w = TransformObjectToWorld(p.xyz); o.p = TransformWorldToHClip(o.w); o.e = float2(u.x, ComputeFogFactor(o.p.z)); return o; }
            half4 f(A i) : SV_Target
            {
                float2 p = float2(-i.w.x, i.w.z); float t = _Time.y; float4 a = gur(float2(p.x * .09 - t * .055, p.y * .16)), b = gur(float2(p.x * .21 - t * .09, p.y * .33 + .4)); float r = a.g * .6 + b.g * .4, d = abs(i.e.x);
                float3 v = normalize(_WorldSpaceCameraPos - i.w); float fr = pow(1 - saturate(v.y + (r - .5) * .5), 2.2);
                float3 c = lerp(float3(.012,.07,.09), float3(.05,.17,.16), smoothstep(.15, .85, d + (r - .5) * .5)); c = lerp(c, float3(.3,.4,.46), clamp(.18 + fr * .85, 0, .9)); c += float3(.8,.85,.9) * smoothstep(.7, .8, r) * .16;
                float w = distance(i.w.xz, _KutBen.xz), wade = smoothstep(.3, 0, abs(frac(w * 1.1 - t * 1.4) - .5) - .12) * smoothstep(1.9, .5, w) * step(_KutBen.y, -.3);
                float k = smoothstep(.74, .86, d + (b.b - .5) * .3 + (a.g - .5) * .22); c = lerp(c, float3(.95,.93,.86) * (1 - _KutUyanis * .55), max(k * .38, wade * .45)); c = lerp(c, c * float3(.75,.4,.42), _KutUyanis * .7);
                return half4(MixFog(c, i.e.y), lerp(.86, .97, fr) * smoothstep(1, .9, d));
            }
            ENDHLSL
        }
    }
}
