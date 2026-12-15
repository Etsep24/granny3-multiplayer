Shader "Tzar/AdvancedVerticalFog"
{
    Properties
    {
        [Header(MAIN)]
        _MainTex ("Main Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,0.5)
        [PowerSlider(1.0)] _IntersectionThresholdMax ("Fog Intensity", Range(0, 2)) = 0.5
        _Alpha ("Alpha", Range(-1, 1)) = 1
        [Toggle] _Invert ("Invert Color", Float) = 0
        [Toggle] _UseCookie ("Enable Cookie", Float) = 0
        _Cookie ("Cookie", 2D) = "white" {}
        _CookieStrength ("Cookie Alpha", Range(0, 1)) = 1
        [Toggle] _Rotation ("Rotate", Float) = 0
        _RotationSpeed ("Rotation Speed", Range(-1, 1)) = 0
        _OriginX ("Origin X", Range(-2, 2)) = 0
        _OriginY ("Origin Y", Range(-2, 2)) = 0
        _DistortTex ("Texture", 2D) = "white" {}
        [Toggle] _UseMainDistort ("Override Texture - Use Main Texture", Float) = 0
        _MainDistortAmount ("Main Texture Distortion Amount", Range(0, 1)) = 1
        [Toggle] _DistortCookie ("Override Texture - Use Cookie Texture", Float) = 0
        _DistortCookieAmount ("Cookie Distortion Amount", Range(0, 1)) = 1
        [Toggle] _MainDistort ("Distort Main Texture", Float) = 0
        _Magnitude ("Magnitude", Range(0, 10)) = 0
        [PowerSlider(2.0)] _DistortSpeed ("Speed", Range(0, 2)) = 0
        _Period ("Period", Range(-3, 3)) = 1
        _Offset ("Period Offset", Range(0, 15)) = 0
        [Toggle] _DistortionRotation ("Rotate", Float) = 0
        _DistortRotationSpeed ("Rotation Speed", Range(-2, 2)) = 0
        [Toggle] _Translate ("Move", Float) = 0
        _SpeedX ("X Speed", Range(-0.5, 0.5)) = 0
        _SpeedY ("Y Speed", Range(-0.5, 0.5)) = 0
        [Toggle] _TestDistortion ("Show Distortion Texture", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
        }
        LOD 200

        Pass
        {
            Name "VerticalFog"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_Cookie);
            SAMPLER(sampler_Cookie);
            TEXTURE2D(_DistortTex);
            SAMPLER(sampler_DistortTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _Cookie_ST;
                float4 _DistortTex_ST;
                half4 _Color;
                half _IntersectionThresholdMax;
                half _Alpha;
                half _Invert;
                half _UseCookie;
                half _CookieStrength;
                half _Rotation;
                half _RotationSpeed;
                half _OriginX;
                half _OriginY;
                half _UseMainDistort;
                half _MainDistortAmount;
                half _DistortCookie;
                half _DistortCookieAmount;
                half _MainDistort;
                half _Magnitude;
                half _DistortSpeed;
                half _Period;
                half _Offset;
                half _DistortionRotation;
                half _DistortRotationSpeed;
                half _Translate;
                half _SpeedX;
                half _SpeedY;
                half _TestDistortion;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 screenPos : TEXCOORD1;
                float fogFactor : TEXCOORD2;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionHCS = posInputs.positionCS;
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.screenPos = ComputeScreenPos(posInputs.positionCS);
                output.fogFactor = ComputeFogFactor(posInputs.positionCS.z);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                if (_Translate > 0.5h)
                {
                    uv += float2(_SpeedX, _SpeedY) * _Time.y;
                }

                float2 dUv = uv;
                if (_MainDistort > 0.5h)
                {
                    half2 dist = SAMPLE_TEXTURE2D(_DistortTex, sampler_DistortTex, uv + _Time.y * _DistortSpeed * 0.1).rg * 2.0h - 1.0h;
                    dUv += dist * (_Magnitude * 0.02);
                }

                half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, dUv);
                if (_Invert > 0.5h)
                {
                    tex.rgb = 1.0h - tex.rgb;
                }

                half alpha = saturate(tex.a * _Color.a * saturate(1.0h + _Alpha));

                // Soft depth intersection if depth texture is available
                float2 screenUV = input.screenPos.xy / max(input.screenPos.w, 0.0001);
                float rawDepth = SampleSceneDepth(screenUV);
                float sceneEyeDepth = LinearEyeDepth(rawDepth, _ZBufferParams);
                float fragEyeDepth = input.screenPos.w;
                float diff = abs(sceneEyeDepth - fragEyeDepth);
                float depthFade = saturate(diff / max(_IntersectionThresholdMax, 0.05h));
                alpha *= depthFade;

                half3 col = tex.rgb * _Color.rgb;
                col = MixFog(col, input.fogFactor);
                return half4(col, alpha);
            }
            ENDHLSL
        }
    }
}
