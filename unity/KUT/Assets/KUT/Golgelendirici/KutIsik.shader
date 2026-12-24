// Silah ışığı: silahın çevresinde akan ışık kabuğu ve yumuşak parıltı
Shader "Kut/Isik"
{
    Properties { _Renk1("Dis", Color) = (1,.4,.1,1) _Renk2("Ic", Color) = (1,.9,.5,1) _Kalin("Kalinlik", Float) = .02 _Olcek("Desen", Float) = 9 _Hiz("Hiz", Float) = 1 _Guc("Guc", Float) = 1 _Tur("0 kabuk 1 parilti", Float) = 0 _Keskin("Keskinlik", Float) = .3 _Zaman("Zaman", Float) = 0 }
    SubShader { Tags { "RenderType"="Transparent" "Queue"="Transparent+10" "RenderPipeline"="UniversalPipeline" } Pass { Blend One One ZWrite Off Cull Back
        HLSLPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial) half4 _Renk1, _Renk2; float _Kalin, _Olcek, _Hiz, _Guc, _Tur, _Keskin, _Zaman; CBUFFER_END
        struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; half4 c : COLOR; }; struct V { float4 p : SV_POSITION; float3 o : TEXCOORD0; float3 w : TEXCOORD1; float3 n : TEXCOORD2; float2 uv : TEXCOORD3; float b : TEXCOORD4; };
        float h(float3 p) { p = frac(p * .3183 + .1); p *= 17; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
        float g(float3 x) { float3 i = floor(x), f = frac(x); f = f * f * (3 - 2 * f); return lerp(lerp(lerp(h(i), h(i + float3(1,0,0)), f.x), lerp(h(i + float3(0,1,0)), h(i + float3(1,1,0)), f.x), f.y), lerp(lerp(h(i + float3(0,0,1)), h(i + float3(1,0,1)), f.x), lerp(h(i + float3(0,1,1)), h(i + float3(1,1,1)), f.x), f.y), f.z); }
        V vert(A a) { V o; float3 n = TransformObjectToWorldNormal(a.n), w = TransformObjectToWorld(a.p.xyz) + n * _Kalin; o.p = TransformWorldToHClip(w); o.w = w; o.n = n; o.o = a.p.xyz; o.uv = a.uv; o.b = a.c.r; return o; }
        half4 frag(V i) : SV_Target
        {
            if (_Tur > .5) { float r = length(i.uv * 2 - 1); float s = pow(saturate(1 - r), 2.2); return half4(lerp(_Renk1.rgb, _Renk2.rgb, s) * s * _Guc, 1); }
            float b = i.b, t = (_Time.y + _Zaman) * _Hiz; float3 q = i.o * _Olcek + 37.37; float d = g(q + float3(0, -t * 3, 0)) * .6 + g(q * 2.3 + float3(t, -t * 5, 0)) * .4; float k = 1 - abs(dot(normalize(i.n), normalize(GetWorldSpaceViewDir(i.w))));
            float a = (.2 + .8 * smoothstep(_Keskin, _Keskin + .4, d)) * (.3 + .9 * k) * smoothstep(0, .2, b); return half4(lerp(_Renk1.rgb, _Renk2.rgb, saturate(d * 1.6 - .6)) * a * _Guc, 1);
        }
        ENDHLSL } }
}
