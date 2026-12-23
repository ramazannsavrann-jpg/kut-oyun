Shader "KUT/GercekZemin"
{
    // çimen + toprak + kaya, köşe rengine göre (r toprak, g kaya); geçiş dokunun kendi parlaklığıyla dişlenir
    Properties { _A ("Cimen", 2D) = "white" {} [Normal] _AN ("Cimen N", 2D) = "bump" {} _B ("Toprak", 2D) = "white" {} [Normal] _BN ("Toprak N", 2D) = "bump" {} _D ("Kaya", 2D) = "white" {} [Normal] _DN ("Kaya N", 2D) = "bump" {} _RA ("RA", Color) = (1,1,1,1) _RB ("RB", Color) = (1,1,1,1) _RD ("RD", Color) = (1,1,1,1) _Olc ("Olcek", Vector) = (.3,.34,.2,0) }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Pass
        {
            Name "Isik" Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex kose
            #pragma fragment renk
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _RA, _RB, _RD; float4 _Olc; CBUFFER_END
            TEXTURE2D(_A); SAMPLER(sampler_A); TEXTURE2D(_AN); TEXTURE2D(_B); TEXTURE2D(_BN); TEXTURE2D(_D); TEXTURE2D(_DN);
            struct G { float4 p : POSITION; float3 n : NORMAL; half4 c : COLOR; };
            struct V { float4 pos : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; half4 c : COLOR; float f : TEXCOORD2; };
            V kose(G i) { V o; o.w = TransformObjectToWorld(i.p.xyz); o.pos = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.c = i.c; o.f = ComputeFogFactor(o.pos.z); return o; }
            half4 renk(V i) : SV_Target
            {
                float2 u = i.w.xz; half3 a = SAMPLE_TEXTURE2D(_A, sampler_A, u * _Olc.x).rgb; half3 a2 = SAMPLE_TEXTURE2D(_A, sampler_A, u.yx * _Olc.x * .27 + .37).rgb; a = lerp(a, a2, .45) * _RA.rgb; half3 b = SAMPLE_TEXTURE2D(_B, sampler_A, u * _Olc.y).rgb * _RB.rgb, d = SAMPLE_TEXTURE2D(_D, sampler_A, u * _Olc.z).rgb * _RD.rgb;
                half tb = saturate((i.c.r - .5 + (dot(b, .33) - dot(a, .33)) * 1.1) * 3.2 + .5), td = saturate((i.c.g - .5 + (dot(d, .33) - .3) * .8) * 3 + .5);
                half3 na = UnpackNormal(SAMPLE_TEXTURE2D(_AN, sampler_A, u * _Olc.x)), nb = UnpackNormal(SAMPLE_TEXTURE2D(_BN, sampler_A, u * _Olc.y)), nd = UnpackNormal(SAMPLE_TEXTURE2D(_DN, sampler_A, u * _Olc.z));
                half3 al = lerp(lerp(a, b, tb), d, td), nt = lerp(lerp(na, nb, tb), nd, td); al *= lerp(.82, 1.12, SAMPLE_TEXTURE2D(_A, sampler_A, u * .021).g * 1.6);
                half3 n = normalize(i.n); n = normalize(half3(n.x + nt.x, n.y, n.z + nt.y));
                Light l = GetMainLight(TransformWorldToShadowCoord(i.w)); half3 c = al * (l.color * (saturate(dot(n, l.direction)) * l.shadowAttenuation) + SampleSH(n));
                return half4(MixFog(c, i.f), 1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }
}
