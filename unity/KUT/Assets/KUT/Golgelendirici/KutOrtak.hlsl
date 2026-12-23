#ifndef KUT_ORTAK
#define KUT_ORTAK
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
CBUFFER_START(UnityPerMaterial)
float _Metal, _Kenar, _Isima, _Agac;
CBUFFER_END
float _KutUyanis, _KutKes; TEXTURE2D(_KutGurultu); SAMPLER(sampler_KutGurultu); float4 _KutKenarRenk;
struct Girdi { float4 p : POSITION; float3 n : NORMAL; float4 c : COLOR; float2 u : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct Ara { float4 pos : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float4 c : TEXCOORD2; float2 g : TEXCOORD3; UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO };
Ara kose(Girdi i) { Ara o = (Ara)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); o.w = TransformObjectToWorld(i.p.xyz);
    if (_Agac > .5) { float y = max(0, i.u.x - .8), f = dot(o.w.xz, float2(.2, .15)); o.w.x += y * (.022 * sin(_Time.y * 1.25 + f) + .008 * sin(_Time.y * 3.1 + f * 2 + i.u.x)); o.w.z += y * .016 * sin(_Time.y * 1.02 + f * 1.3); }
    o.pos = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.c = i.c * i.c; o.g = float2(i.u.x, ComputeFogFactor(o.pos.z)); return o; }
// kamera ile kahraman arasındakini seyrelt
void kes(float3 w, float4 pos) { float3 v = TransformWorldToView(w); float z = -v.z; if (_KutKes > 0 && z < _KutKes - 1.9 && length(v.xy / z) < (_Agac > .5 ? 9 : .27) && (fmod(pos.x, 3) >= 1 || fmod(pos.y, 3) >= 1)) discard; }
half3 isik(Light l, float3 n, float3 v, float3 a, float s)
{
    float d = saturate(dot(n, l.direction)), k = l.distanceAttenuation * l.shadowAttenuation;
    float h = pow(saturate(dot(n, normalize(l.direction + v))), 38) * s * 1.6;
    return l.color * k * (a * d + h * step(0.001, d));
}
#endif
