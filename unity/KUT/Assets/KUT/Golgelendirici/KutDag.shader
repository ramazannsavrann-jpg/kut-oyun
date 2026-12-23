Shader "KUT/Dag"
{
    Properties { _Gun("", Color) = (1,1,1,1) _Gece("", Color) = (1,1,1,1) _Boy("", Vector) = (20,.86,0,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+400" "RenderType"="Opaque" } Cull Off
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
            A g(float4 p : POSITION) { A o; o.w = p.xyz; o.p = TransformObjectToHClip(p.xyz); return o; }
            half4 f(A i) : SV_Target { float t = atan2(i.w.z, -i.w.x), n = gur(float2(t * 2.2, i.w.y * .013)).g; float3 c = lerp(_Gun.rgb, _Gece.rgb, _KutUyanis) * (.82 + .36 * smoothstep(.42, .58, n + .1 * sin(t * 3))); return half4(lerp(unity_FogColor.rgb, c, smoothstep(-4, _Boy.x, i.w.y) * _Boy.y), 1); }
            ENDHLSL
        }
    }
}
