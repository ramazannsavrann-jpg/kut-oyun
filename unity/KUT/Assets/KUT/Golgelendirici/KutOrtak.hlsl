#ifndef KUT_ORTAK
#define KUT_ORTAK
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
CBUFFER_START(UnityPerMaterial)
float _Metal, _Kenar, _Isima;
CBUFFER_END
float _KutUyanis; float4 _KutKenarRenk;
struct Girdi { float4 p : POSITION; float3 n : NORMAL; float4 c : COLOR; float2 u : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct Ara { float4 pos : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float4 c : TEXCOORD2; float2 g : TEXCOORD3; UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO };
Ara kose(Girdi i) { Ara o = (Ara)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); o.w = TransformObjectToWorld(i.p.xyz); o.pos = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.c = i.c * i.c; o.g = float2(i.u.x, ComputeFogFactor(o.pos.z)); return o; }
#endif
