Shader "Custom/DayNightSky"
{
    Properties
    {
        [Header(Sky)]
        _DayTopColor ("Day Top", Color) = (0.22, 0.47, 0.88, 1)
        _DayHorizonColor ("Day Horizon", Color) = (0.70, 0.82, 0.95, 1)
        _NightTopColor ("Night Top", Color) = (0.005, 0.01, 0.03, 1)
        _NightHorizonColor ("Night Horizon", Color) = (0.03, 0.04, 0.08, 1)
        _SunsetColor ("Sunset Glow", Color) = (1.0, 0.45, 0.15, 1)

        [Header(Sun)]
        _SunColor ("Sun Color", Color) = (1, 0.95, 0.8, 1)
        _SunSize ("Sun Size", Range(0.0002, 0.01)) = 0.0015

        [Header(Moon)]
        _MoonColor ("Moon Color", Color) = (0.85, 0.88, 1, 1)
        _MoonSize ("Moon Size", Range(0.0002, 0.01)) = 0.001

        [Header(Stars)]
        _StarDensity ("Star Density", Float) = 120
        _StarAmount ("Star Amount", Range(0, 0.2)) = 0.04
        _StarBrightness ("Star Brightness", Float) = 1.5

        [Header(Clouds)]
        _CloudDayColor ("Cloud Day Color", Color) = (1, 1, 1, 1)
        _CloudNightColor ("Cloud Night Color", Color) = (0.05, 0.06, 0.09, 1)
        _CloudScale ("Cloud Scale", Float) = 1.5
        _CloudSpeed ("Cloud Speed", Float) = 0.02
        _CloudCoverage ("Cloud Coverage", Range(0, 1)) = 0.45
        _CloudNightOpacity ("Cloud Night Opacity", Range(0, 1)) = 0.3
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
                float4 _DayTopColor;
                float4 _DayHorizonColor;
                float4 _NightTopColor;
                float4 _NightHorizonColor;
                float4 _SunsetColor;
                float4 _SunColor;
                float _SunSize;
                float4 _MoonColor;
                float _MoonSize;
                float _StarDensity;
                float _StarAmount;
                float _StarBrightness;
                float4 _CloudDayColor;
                float4 _CloudNightColor;
                float _CloudScale;
                float _CloudSpeed;
                float _CloudCoverage;
                float _CloudNightOpacity;
            CBUFFER_END

            float3 _SunDir;
            float3 _MoonDir;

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

            float Hash2(float2 p) // 2D nokta için rastgele sayı üretir
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }

            float ValueNoise(float2 p) // yumuşak gürültü üretir
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);

                float a = Hash2(i);
                float b = Hash2(i + float2(1, 0));
                float c = Hash2(i + float2(0, 1));
                float d = Hash2(i + float2(1, 1));

                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            float Fbm(float2 p) // katmanlı gürültüyle bulut dokusu üretir
            {
                float value = 0.0;
                float amplitude = 0.5;

                for (int octave = 0; octave < 5; octave++)
                {
                    value += amplitude * ValueNoise(p);
                    p *= 2.0;
                    amplitude *= 0.5;
                }

                return value;
            }

            float3 SkyGradient(float3 dir, float dayFactor) // gece/gündüz gökyüzü rengi buradan değişiyor
            {
                float height = sqrt(saturate(dir.y));
                float3 day = lerp(_DayHorizonColor.rgb, _DayTopColor.rgb, height);
                float3 night = lerp(_NightHorizonColor.rgb, _NightTopColor.rgb, height);
                return lerp(night, day, dayFactor);
            }

            float SunsetGlow(float3 dir, float3 sunDir) // gün batımındaki turuncu parlamayı hesaplar
            {
                float sunNearHorizon = 1.0 - saturate(abs(sunDir.y) / 0.35);
                float towardSun = pow(saturate(dot(dir, sunDir) * 0.5 + 0.5), 6.0);
                float lowSky = 1.0 - saturate(dir.y * 2.0);
                return sunNearHorizon * towardSun * lowSky;
            }

            float Stars(float3 dir) // yıldızları çizer, parıldatır
            {
                float3 p = dir * _StarDensity;
                float3 cell = floor(p);
                float3 local = frac(p) - 0.5;

                float random = Hash3(cell);
                float isStar = step(1.0 - _StarAmount, random);
                float shape = saturate(1.0 - length(local) * 4.0);
                float twinkle = 0.7 + 0.3 * sin(_Time.y * 3.0 + random * 100.0);

                return isStar * shape * shape * twinkle;
            }

            float Disc(float3 dir, float3 target, float size) // güneş ve ay diskini çizer
            {
                float offset = 1.0 - dot(dir, target);
                return 1.0 - smoothstep(size * 0.8, size, offset);
            }

            float Halo(float3 dir, float3 target, float sharpness) // güneş ve ayın etrafındaki parlamayı çizer
            {
                return pow(saturate(dot(dir, target)), sharpness);
            }

            float Clouds(float3 dir) // hareketli bulutları çizer
            {
                float2 uv = dir.xz / (dir.y + 0.2) * _CloudScale + _Time.y * _CloudSpeed;
                float noise = Fbm(uv);
                float cloud = smoothstep(_CloudCoverage, _CloudCoverage + 0.25, noise);
                float aboveHorizon = saturate(dir.y * 5.0);
                return cloud * aboveHorizon;
            }

            half4 frag(Varyings input) : SV_Target // tüm katmanları birleştirip pikselin rengini verir
            {
                float3 dir = normalize(input.viewDir);
                float3 sunDir = SafeNormalize(_SunDir);
                float3 moonDir = SafeNormalize(_MoonDir);

                float dayFactor = smoothstep(-0.15, 0.15, sunDir.y);
                float nightFactor = 1.0 - dayFactor;
                float aboveHorizon = smoothstep(-0.02, 0.02, dir.y);
                float glow = SunsetGlow(dir, sunDir);

                float3 color = SkyGradient(dir, dayFactor);
                color += _SunsetColor.rgb * glow;
                color += Stars(dir) * _StarBrightness * nightFactor * saturate(dir.y * 3.0);

                float moon = Disc(dir, moonDir, _MoonSize) * aboveHorizon;
                float moonShade = 0.8 + 0.2 * ValueNoise(dir.xy * 400.0);
                color = lerp(color, _MoonColor.rgb * moonShade, moon);
                color += _MoonColor.rgb * Halo(dir, moonDir, 2000.0) * 0.15 * nightFactor;

                float sun = Disc(dir, sunDir, _SunSize) * aboveHorizon;
                color = lerp(color, _SunColor.rgb, sun);
                color += _SunColor.rgb * Halo(dir, sunDir, 400.0) * 0.4 * aboveHorizon;

                float cloud = Clouds(dir) * lerp(_CloudNightOpacity, 1.0, dayFactor);
                float3 cloudColor = lerp(_CloudNightColor.rgb, _CloudDayColor.rgb, dayFactor);
                cloudColor = lerp(cloudColor, _SunsetColor.rgb, saturate(glow * 0.6));
                color = lerp(color, cloudColor, cloud * 0.9);

                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }

    Fallback Off
}
