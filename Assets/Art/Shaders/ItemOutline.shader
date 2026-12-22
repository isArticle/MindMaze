Shader "MindMaze/ItemOutline"
{
    Properties
    {
        _Color ("Color", Color) = (1, 0.72, 0.3, 1)
        _Width ("Width (pixels)", Float) = 3
        _Fill ("Fill glow", Float) = 0.15
        _Rim ("Rim glow", Float) = 1
        _RimPower ("Rim power", Float) = 2.5
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry+1" }

        Pass
        {
            Name "Mask"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Cull Back
            ZWrite Off
            ZTest LEqual
            Offset -2, -2
            ColorMask 0
            Stencil
            {
                Ref 32
                WriteMask 32
                Comp Always
                Pass Replace
            }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Width;
                float _Fill;
                float _Rim;
                float _RimPower;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                return half4(0, 0, 0, 0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Outline"
            Tags { "LightMode" = "UniversalForward" }
            Cull Front
            ZWrite On
            Stencil
            {
                Ref 32
                ReadMask 32
                Comp NotEqual
            }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Width;
                float _Fill;
                float _Rim;
                float _RimPower;
            CBUFFER_END

            #define DEPTH_PUSH 0.02
            #define DEPTH_PUSH_PER_METER 0.002

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 direction = normalize(input.normalOS + float3(0.00001, 0.00001, 0.00001));
                float3 worldPosition = TransformObjectToWorld(input.positionOS.xyz);
                float3 toCamera = _WorldSpaceCameraPos - worldPosition;
                float cameraDistance = length(toCamera);
                float3 towardCamera = toCamera / max(cameraDistance, 0.0001);
                float depthPush = DEPTH_PUSH + cameraDistance * DEPTH_PUSH_PER_METER;
                float4 baseClip = TransformObjectToHClip(input.positionOS.xyz);
                float4 clip = TransformWorldToHClip(worldPosition + towardCamera * depthPush);
                float4 pushed = TransformObjectToHClip(input.positionOS.xyz + direction * 0.01);
                float2 screenDirection = pushed.xy / pushed.w - baseClip.xy / baseClip.w;
                screenDirection = normalize(screenDirection + float2(0.00001, 0.00001));
                clip.xy += screenDirection * _Width * clip.w * 2.0 / _ScreenParams.xy;
                output.positionCS = clip;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                return half4(_Color.rgb, 1.0);
            }
            ENDHLSL
        }
    }
}
