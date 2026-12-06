Shader "EcoRutas/Papel de carta" {
SubShader {Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"} Pass {
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
struct I{float4 vertex:POSITION;};struct V{float4 vertex:SV_POSITION;float2 p:TEXCOORD0;};
V vert(I i){V o;float3 w=TransformObjectToWorld(i.vertex.xyz);o.vertex=TransformWorldToHClip(w);o.p=w.xz;return o;}
half4 frag(V i):SV_Target{
float2 p=i.p;
float2 f=abs(frac(p/8+.5)-.5)*8;
float grid=1-smoothstep(.024,.105,min(f.x,f.y));
float v=.56*sin(p.y*.17+p.x*.04)+.25*sin(p.x*.33-p.y*.11)+.20*sin(p.x*.21+p.y*.28);
float curva=1-smoothstep(.012,.047,abs(frac(v*3+.5)-.5));
float fibre=.022*sin(p.y*5.7+sin(p.x*1.5));
half3 paper=lerp(half3(.40,.245,.114),half3(.62,.427,.224),.53+.17*v+fibre);
return half4(paper*(1-.13*grid-.08*curva),1);
}
ENDHLSL
}}}
