Shader "KUT/Gok"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" } Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex g
            #pragma fragment f
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float _KutUyanis;
            struct A { float4 p : SV_POSITION; float3 d : TEXCOORD0; };
            A g(float4 p : POSITION) { A o; o.p = TransformObjectToHClip(p.xyz); o.d = p.xyz; return o; }
            float h(float2 q) { return frac(sin(dot(q, float2(127.1, 311.7))) * 43758.5453); }
            half4 f(A i) : SV_Target
            {
                float3 n = normalize(i.d); n.x = -n.x; float y = saturate(n.y);
                float3 d = lerp(float3(1,.78,.5), float3(.98,.62,.42), smoothstep(0,.1,y)); d = lerp(d, float3(.42,.7,.72), smoothstep(.06,.3,y)); d = lerp(d, float3(.1,.4,.52), smoothstep(.28,.9,y));
                float s = dot(n, normalize(float3(-.62,.34,-.75))); d += float3(1,.75,.4) * (smoothstep(.9975,.9985,s) * 5 + pow(max(s,0),24) * .4);
                float3 k = lerp(float3(.62,.13,.07), float3(.2,.05,.13), smoothstep(0,.22,y)); k = lerp(k, float3(.035,.03,.1), smoothstep(.15,.62,y));
                float2 q = float2(atan2(n.x,-n.z) * 60, n.y * 70), c = floor(q); float r = h(c); k += step(.965,r) * smoothstep(.22,0,length(frac(q)-.5)) * (.5 + .5 * sin(_Time.y * 2 + r * 90)) * smoothstep(.12,.4,y) * 2;
                float m = dot(n, normalize(float3(.42,.5,-.76))); float cr = smoothstep(.9968,.9974,m) * (1 - smoothstep(.9966,.9974,dot(n,normalize(float3(.455,.515,-.74))))); k += float3(1,.72,.5) * cr * 3 + float3(.5,.14,.06) * pow(max(m,0),50) * .5;
                return half4(lerp(d, k, _KutUyanis), 1);
            }
            ENDHLSL
        }
    }
}
