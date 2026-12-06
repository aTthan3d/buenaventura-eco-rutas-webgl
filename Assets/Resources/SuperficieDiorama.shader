Shader "EcoRutas/Superficie del diorama" {
Properties {
    _BaseColor("Tono", Color)=(1,1,1,1)
    _BaseMap("Textura",2D)="white"{}
    _LimitarAlCanal("Recortar al canal",Float)=0
    _Bordes("Bordes XZ",Vector)=(0,0,0,0)
    _Nivel("Altura del agua",Float)=0
}
SubShader {
Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
Pass {
Tags{"LightMode"="UniversalForward"}
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
#pragma multi_compile_fog
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
CBUFFER_START(UnityPerMaterial)
half4 _BaseColor;float4 _BaseMap_ST,_Bordes;float _Nivel,_LimitarAlCanal;
CBUFFER_END
struct A{float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;};
struct V{float4 p:SV_POSITION;float3 w:TEXCOORD0;half3 n:TEXCOORD1;float2 uv:TEXCOORD2;half f:TEXCOORD3;};
V vert(A i){V o;o.w=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(i.n);o.uv=TRANSFORM_TEX(i.uv,_BaseMap);o.f=ComputeFogFactor(o.p.z);return o;}
half4 frag(V i):SV_Target{
if(_LimitarAlCanal>.5){
float3 d=GetWorldSpaceNormalizeViewDir(i.w);
if(d.y>.0001){
float2 salida=i.w.xz+d.xz*max(0,(_Nivel-i.w.y)/d.y);
clip(min(min(salida.x-_Bordes.x,_Bordes.z-salida.x),min(salida.y-_Bordes.y,_Bordes.w-salida.y)));
}}
Light sol=GetMainLight(TransformWorldToShadowCoord(i.w));
half luz=.57+.50*saturate(dot(normalize(i.n),sol.direction))*sol.shadowAttenuation;
half3 c=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb*_BaseColor.rgb*luz;
return half4(MixFog(c,i.f),1);
}
ENDHLSL
}
UsePass "Universal Render Pipeline/Lit/ShadowCaster"
}
}
