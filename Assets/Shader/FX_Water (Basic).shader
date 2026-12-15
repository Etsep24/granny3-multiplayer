Shader "FX/Water (Basic)"
{
    Properties
    {
        _HorizonColor ("Horizon color", Color) = (0.172,0.463,0.435,0)
        _WaveScale ("Wave scale", Range(0.02, 0.15)) = 0.07
        [NoScaleOffset] _ColorControl ("Reflective color (RGB) fresnel (A) ", 2D) = "" {}
        [NoScaleOffset] _BumpMap ("Waves Normalmap ", 2D) = "" {}
        WaveSpeed ("Wave speed (map1 x,y; map2 x,y)", Vector) = (19,9,-16,-7)
        _MainTex ("Fallback texture", 2D) = "" {}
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
            Name "WaterBasicURP"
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
            TEXTURE2D(_ColorControl);
            SAMPLER(sampler_ColorControl);

            CBUFFER_START(UnityPerMaterial)
                half4 _HorizonColor;
                float _WaveScale;
                float4 WaveSpeed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float4 bumpuv : TEXCOORD0;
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
                output.bumpuv = wpos.xzxz * _WaveScale + WaveSpeed * (_Time.x * 0.15);
                output.viewDirWS = GetWorldSpaceNormalizeViewDir(posInputs.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.fogFactor = ComputeFogFactor(posInputs.positionCS.z);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half3 bump1 = UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, input.bumpuv.xy));
                half3 bump2 = UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, input.bumpuv.zw));
                half3 bump = normalize(half3((bump1.xy + bump2.xy) * 0.5h, 1.0h));
                half3 worldN = normalize(input.normalWS + half3(bump.x, 0, bump.y) * 0.35h);

                half fresnel = saturate(dot(normalize(input.viewDirWS), worldN));
                half4 water = SAMPLE_TEXTURE2D(_ColorControl, sampler_ColorControl, float2(fresnel, fresnel));

                half4 col;
                col.rgb = lerp(water.rgb, _HorizonColor.rgb, water.a);
                Light mainLight = GetMainLight();
                half3 halfVec = normalize(mainLight.direction + normalize(input.viewDirWS));
                col.rgb += mainLight.color * pow(saturate(dot(worldN, halfVec)), 40.0h) * 0.45h;
                col.rgb = MixFog(col.rgb, input.fogFactor);
                col.a = 0.85h;
                return col;
            }
            ENDHLSL
        }
    }
}
