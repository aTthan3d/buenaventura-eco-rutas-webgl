Shader "Pacifico/Agua del canal"
{
    Properties {
        _BaseColor ("Color del agua", Color) = (0.06,0.30,0.40,1)
        _SurfaceTransmission ("Transmision junto a la superficie", Range(0,1)) = 0.46
        _DeepTransmission ("Transmision en profundidad", Range(0,1)) = 0.23
        _AttenuationDepth ("Distancia de atenuacion en metros", Float) = 16
    }
    SubShader {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _SurfaceTransmission, _DeepTransmission, _AttenuationDepth;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 world : TEXCOORD0; half3 normal : TEXCOORD1; half fog : TEXCOORD2; };
            Varyings Vert(Attributes input) {
                Varyings o;
                o.world=TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS=TransformWorldToHClip(o.world);
                o.normal=TransformObjectToWorldNormal(input.normalOS);
                o.fog=ComputeFogFactor(o.positionCS.z);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target {
                float2 uv=GetNormalizedScreenSpaceUV(i.positionCS);
                float raw=SampleSceneDepth(uv);
                #if !UNITY_REVERSED_Z
                    raw=lerp(UNITY_NEAR_CLIP_VALUE,1.0,raw);
                #endif
                float3 behind=ComputeWorldSpacePosition(uv,raw,UNITY_MATRIX_I_VP);
                float path=min(distance(i.world,behind),150.0);
                half3 N=normalize(i.normal);
                half3 V=GetWorldSpaceNormalizeViewDir(i.world);
                half facing=saturate(dot(N,V));
                half fresnel=pow(1.0-facing,4.0);
                half transmission=lerp(_DeepTransmission,_SurfaceTransmission,exp(-path/max(.1,_AttenuationDepth)))*(1.0-.8*fresnel);
                Light sun=GetMainLight();
                half diffuse=.55+.45*saturate(dot(N,sun.direction));
                half highlight=pow(saturate(dot(N,SafeNormalize(V+sun.direction))),100);
                half3 color=_BaseColor.rgb*diffuse+fresnel*half3(.10,.15,.18)+.38*highlight*sun.color;
                return half4(MixFog(color,i.fog),1.0-transmission);
            }
            ENDHLSL
        }
    }
}
