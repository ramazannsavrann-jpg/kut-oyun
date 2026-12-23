Shader "KUT/KarYagis"
{
    // kameranın çevresinde dönüp duran kar taneleri: tek ağ, hareket gölgelendiricide
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "RenderType" = "Transparent" } Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex g
            #pragma fragment f
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A { float4 p : SV_POSITION; float3 u : TEXCOORD0; };
            float4 _KutOrta;
            A g(float4 p : POSITION, float2 u : TEXCOORD0, float2 r : TEXCOORD1)
            {
                A o; const float S = 24; float t = _Time.y; float3 w = p.xyz + float3(t * 1.1 + sin(t * .8 + r.x * 6.28) * .5, -t * (1.3 + r.y), t * .5 + cos(t * .7 + r.y * 6.28) * .5); float3 c = _WorldSpaceCameraPos + UNITY_MATRIX_V[2].xyz * -9;
                w = c + (frac((w - c) / S + .5) - .5) * S; float3 v = mul(UNITY_MATRIX_V, float4(w, 1)).xyz; float b = .022 + .03 * r.x; o.u = float3(u, smoothstep(.8, 2.5, -v.z) * smoothstep(20, 9, -v.z)); v.xy += u * b; o.p = mul(UNITY_MATRIX_P, float4(v, 1)); return o;
            }
            half4 f(A i) : SV_Target { return half4(1, 1, 1, saturate(1 - dot(i.u.xy, i.u.xy)) * .8 * i.u.z); }
            ENDHLSL
        }
    }
}
