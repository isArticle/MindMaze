Shader "MindMaze/ItemOutline"
{
    Properties
    {
        _Color ("Color", Color) = (1, 1, 1, 1)
        _Width ("Width (pixels)", Float) = 1.5
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry+1" }

        Pass
        {
            Name "Outline"
            Cull Front
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Width;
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
                float3 direction = normalize(input.positionOS.xyz + float3(0.0001, 0.0001, 0.0001));
                float4 clip = TransformObjectToHClip(input.positionOS.xyz);
                float4 pushed = TransformObjectToHClip(input.positionOS.xyz + direction * 0.01);
                float2 screenDirection = pushed.xy / pushed.w - clip.xy / clip.w;
                screenDirection = normalize(screenDirection + float2(0.00001, 0.00001));
                clip.xy += screenDirection * _Width * clip.w * 2.0 / _ScreenParams.xy;
                output.positionCS = clip;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                return _Color;
            }
            ENDHLSL
        }
    }
}
