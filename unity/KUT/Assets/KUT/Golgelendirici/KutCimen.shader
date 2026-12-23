Shader "KUT/Cimen"
{
    Properties { _Res("Resim", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+10" "RenderType"="Opaque" } Cull Off
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex g
            #pragma fragment f
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_KutYer); SAMPLER(sampler_KutYer); TEXTURE2D(_KutCayir); SAMPLER(sampler_KutCayir); TEXTURE2D(_KutGurultu); SAMPLER(sampler_KutGurultu); TEXTURE2D(_Res); SAMPLER(sampler_Res);
            float4 _KutAlan, _KutBen, _KutOrta; float _KutUyanis, _KutKar;
            // p: yaprak, c: lale rengi (a=1) ya da çimen (a=0), o: tutamın yeri, rastgele, açı
            struct G { float4 p : POSITION; float4 c : COLOR; float4 o : TEXCOORD0; float2 u : TEXCOORD1; };
            struct A { float4 p : SV_POSITION; float3 c : TEXCOORD0; float s : TEXCOORD1; float3 w : TEXCOORD2; float3 h : TEXCOORD3; float2 u : TEXCOORD4; };
            #define S 22.
            A g(G i)
            {
                A r = (A)0; float2 o = i.o.xy + S * floor((_KutOrta.xy - i.o.xy) / S + .5); float2 uv = (float2(-o.x, o.y) - _KutAlan.xy) * _KutAlan.zw; float4 yer = SAMPLE_TEXTURE2D_LOD(_KutYer, sampler_KutYer, uv, 0), cy = SAMPLE_TEXTURE2D_LOD(_KutCayir, sampler_KutCayir, uv, 0); float pt = SAMPLE_TEXTURE2D_LOD(_KutGurultu, sampler_KutGurultu, o * .021 + .13, 0).g;
                float lale = i.c.a > .5 ? smoothstep(.5, .6, SAMPLE_TEXTURE2D_LOD(_KutGurultu, sampler_KutGurultu, o * .045 + i.c.r * .7, 0).r) * .86 : 1.25;
                float k = (1 - smoothstep(S * .32, S * .49, distance(o, _KutOrta.xy))) * lale; k *= (.62 + .75 * pt) * (.72 + .56 * i.o.z) * smoothstep(.02, .1, cy.g - cy.r * .86) * smoothstep(0, .5, cy.a) * smoothstep(1.2, 3.6, distance(_WorldSpaceCameraPos, float3(o.x, yer.x, o.y)));
                if (_KutKar > .5) k = i.o.z > .84 && pt > .5 && cy.r / max(cy.b, .01) > .48 ? k * 1.25 : 0;
                if (k < .04 || any(uv < 0) || any(uv > 1)) { r.p = float4(2, 2, 2, 1); return r; }
                float3 n = normalize(float3(yer.y, 1, yer.z)), q = i.p.xyz; float cs = cos(i.o.w), sn = sin(i.o.w); q.xz = float2(cs * q.x - sn * q.z, sn * q.x + cs * q.z); q.xz *= min(1, k * 1.6); float up = q.y; q.y *= k;
                float2 wv = SAMPLE_TEXTURE2D_LOD(_KutGurultu, sampler_KutGurultu, o * .02 - float2(_Time.y * .05, _Time.y * .022), 0).rg - .48; q.xz += (float2(.24, .1) + wv * 1.5 + .05 * sin(_Time.y * 4 + i.o.w * 3 + o.x)) * up * up * k * .52;
                float2 d = o - _KutBen.xz; float l = max(length(d), .05), pr = smoothstep(1.05, .15, l) * step(abs(yer.x - _KutBen.y), .8); q.xz += d / l * pr * .5 * up; q.y *= 1 - .6 * pr;
                float3 w = float3(o.x, yer.x - .02, o.y) + q, c = lerp(float3(1.55, 1.6, .95), float3(1.25, 1.5, .9), pt) * lerp(.8, 1.25, saturate(up / .3)); c = lerp(c, lerp(float3(2.3, 1.35, 1.1), float3(2.7, 2.2, 2.6), saturate(up / .26 - .35)), _KutKar); r.u = i.u;
                r.w = float3(o.x, yer.x + .12, o.y); r.c = c * max(0, dot(n, _MainLightPosition.xyz)) * _MainLightColor.rgb; r.h = c * SampleSH(n) * (1 + .7 * _KutKar); r.p = TransformWorldToHClip(w); r.s = ComputeFogFactor(r.p.z); return r;
            }
            half4 f(A i) : SV_Target { half4 q = SAMPLE_TEXTURE2D(_Res, sampler_Res, i.u); clip(q.a - .38); float s = MainLightRealtimeShadow(TransformWorldToShadowCoord(i.w)); return half4(MixFog(q.rgb * (i.c * s + i.h), i.s), 1); }
            ENDHLSL
        }
    }
}
