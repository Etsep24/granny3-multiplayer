Shader "FX/Water"
{
    Properties
    {
        _WaveScale ("Wave scale", Range(0.02, 0.15)) = 0.063
        _ReflDistort ("Reflection distort", Range(0, 1.5)) = 0.44
        _RefrDistort ("Refraction distort", Range(0, 1.5)) = 0.4
        _RefrColor ("Refraction color", Color) = (0.34,0.85,0.92,1)
        [NoScaleOffset] _Fresnel ("Fresnel (A) ", 2D) = "gray" {}
        [NoScaleOffset] _BumpMap ("Normalmap ", 2D) = "bump" {}
        WaveSpeed ("Wave speed (map1 x,y; map2 x,y)", Vector) = (19,9,-16,-7)
        [NoScaleOffset] _ReflectiveColor ("Reflective color (RGB) fresnel (A) ", 2D) = "" {}
        _HorizonColor ("Simple water horizon color", Color) = (0.172,0.463,0.435,1)
        [HideInInspector] _ReflectionTex ("Internal Reflection", 2D) = "" {}
        [HideInInspector] _RefractionTex ("Internal Refraction", 2D) = "" {}
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
        }
        LOD 200

        Pass
        {
            Name "WaterURP"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BumpMap);
            SAMPLER(sampler_BumpMap);
            TEXTURE2D(_Fresnel);
            SAMPLER(sampler_Fresnel);
            TEXTURE2D(_ReflectiveColor);
            SAMPLER(sampler_ReflectiveColor);

            CBUFFER_START(UnityPerMaterial)
                float _WaveScale;
                float _ReflDistort;
                float _RefrDistort;
                half4 _RefrColor;
                float4 WaveSpeed;
                half4 _HorizonColor;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float4 bumpuv01 : TEXCOORD0;
                float3 viewDirWS : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
                float fogFactor : TEXCOORD3;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionHCS = posInputs.positionCS;
                float4 wpos = float4(posInputs.positionWS, 1.0);
                float4 temp;
                temp.xyzw = wpos.xzxz * _WaveScale + WaveSpeed * (_Time.x * 0.15);
                output.bumpuv01 = temp;
                output.viewDirWS = GetWorldSpaceNormalizeViewDir(posInputs.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.fogFactor = ComputeFogFactor(posInputs.positionCS.z);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half3 bump1 = UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, input.bumpuv01.xy));
                half3 bump2 = UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, input.bumpuv01.zw));
                half3 bump = normalize(half3((bump1.xy + bump2.xy) * 0.5h, 1.0h));
                half3 worldN = normalize(input.normalWS + half3(bump.x, 0, bump.y) * 0.35h);

                half fresnelFac = saturate(dot(normalize(input.viewDirWS), worldN));
                half4 waterCol = lerp(_HorizonColor, _RefrColor, fresnelFac);

                Light mainLight = GetMainLight();
                half3 halfVec = normalize(mainLight.direction + normalize(input.viewDirWS));
                half spec = pow(saturate(dot(worldN, halfVec)), 48.0h) * 0.6h;
                waterCol.rgb += mainLight.color * spec;
                waterCol.rgb = MixFog(waterCol.rgb, input.fogFactor);
                waterCol.a = lerp(0.88h, 0.62h, fresnelFac);
                return waterCol;
            }
            ENDHLSL
        }
    }
}
