Shader "Custom/NightSky"
{
    Properties
    {
        [Header(Sky)]
        _TopColor ("Top", Color) = (0.005, 0.01, 0.03, 1)
        _HorizonColor ("Horizon", Color) = (0.03, 0.04, 0.08, 1)

        [Header(Stars)]
        _StarDensity ("Star Density", Float) = 120
        _StarAmount ("Star Amount", Range(0, 0.2)) = 0.04
        _StarBrightness ("Star Brightness", Float) = 1.5
        _TwinkleSpeed ("Twinkle Speed", Float) = 3
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _TopColor;
                float4 _HorizonColor;
                float _StarDensity;
                float _StarAmount;
                float _StarBrightness;
                float _TwinkleSpeed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 viewDir : TEXCOORD0;
            };

            Varyings vert(Attributes input) // gökyüzü küresinin köşe konumlarını hesaplar
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.viewDir = input.positionOS.xyz;
                return output;
            }

            float Hash3(float3 p) // 3D nokta için rastgele sayı üretir
            {
                p = frac(p * 0.3183099 + 0.1);
                p *= 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            float3 SkyGradient(float3 dir) // ufuktan tepeye gece rengi buradan değişiyor
            {
                float height = sqrt(saturate(dir.y));
                return lerp(_HorizonColor.rgb, _TopColor.rgb, height);
            }

            float Stars(float3 dir) // yıldızları çizer, parıldatır
            {
                float3 p = dir * _StarDensity;
                float3 cell = floor(p);
                float3 local = frac(p) - 0.5;

                float random = Hash3(cell);
                float isStar = step(1.0 - _StarAmount, random);
                float shape = saturate(1.0 - length(local) * 4.0);
                float twinkle = 0.7 + 0.3 * sin(_Time.y * _TwinkleSpeed + random * 100.0);

                return isStar * shape * shape * twinkle;
            }

            half4 frag(Varyings input) : SV_Target // gökyüzü rengi ile yıldızları birleştirir
            {
                float3 dir = normalize(input.viewDir);
                float aboveHorizon = saturate(dir.y * 3.0);

                float3 color = SkyGradient(dir);
                color += Stars(dir) * _StarBrightness * aboveHorizon;

                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }

    Fallback Off
}
