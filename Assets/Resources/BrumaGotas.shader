Shader "EcoRutas/Gotas finas" {
SubShader { Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
Pass { Blend SrcAlpha OneMinusSrcAlpha Cull Off ZWrite Off
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
struct A{float4 vertex:POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;};
struct V{float4 pos:SV_POSITION;half4 color:COLOR;float2 uv:TEXCOORD0;};
V vert(A i){V o;o.pos=TransformObjectToHClip(i.vertex.xyz);o.color=i.color;o.uv=i.uv;return o;}
half4 frag(V i):SV_Target{float d=length(2*i.uv-1);return half4(.72,.88,.95,(1-smoothstep(.12,1,d))*.60*i.color.a);}
ENDHLSL
} } }
