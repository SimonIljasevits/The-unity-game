Shader "Custom/UnlitRetroDisplay"
{
    Properties
    {
        _BaseMap ("Base Map", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1,1,1,1)
        _PixelWidth ("Pixel Width", Float) = 240
        _PixelHeight ("Pixel Height", Float) = 150
        _Curvature ("CRT Curvature", Range(0, 0.25)) = 0.06
        _ScanlineIntensity ("Scanline Intensity", Range(0, 0.6)) = 0.18
        _ScanlineCount ("Scanline Count", Float) = 150
        _ChromaticOffset ("Chromatic Aberration", Range(0, 0.01)) = 0.0022
        _DistortionStrength ("TV Wobble Strength", Range(0, 0.02)) = 0.0025
        _DistortionSpeed ("TV Wobble Speed", Float) = 2.5
        _Vignette ("Edge Vignette", Range(0, 0.8)) = 0.22
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        LOD 100

        Pass
        {
            Name "UnlitRetroDisplay"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                float _PixelWidth;
                float _PixelHeight;
                float _Curvature;
                float _ScanlineIntensity;
                float _ScanlineCount;
                float _ChromaticOffset;
                float _DistortionStrength;
                float _DistortionSpeed;
                float _Vignette;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                return OUT;
            }

            float2 ApplyCurvature(float2 uv, float curvature)
            {
                float2 centered = uv * 2.0 - 1.0;
                float2 offset = centered.yx * centered.yx * curvature;
                centered += centered * offset;
                return centered * 0.5 + 0.5;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 uv = ApplyCurvature(IN.uv, _Curvature);

                // Black bezel outside curved CRT bounds
                if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0)
                    return half4(0.02, 0.02, 0.03, 1.0);

                // Subtle animated TV scan wobble + periodic horizontal sync jitter
                float t = _Time.y * _DistortionSpeed;
                float wave = sin(uv.y * 28.0 + t * 3.0) * _DistortionStrength;
                float band = step(0.92, sin(t * 1.7 + uv.y * 7.0)) * sin(t * 37.0) * (_DistortionStrength * 2.5);
                uv.x += wave + band;

                // Pixelate UVs
                float2 grid = max(float2(_PixelWidth, _PixelHeight), float2(16.0, 16.0));
                float2 pixUV = (floor(uv * grid) + 0.5) / grid;

                // Chromatic aberration
                half r = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, pixUV + float2(_ChromaticOffset, 0.0)).r;
                half g = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, pixUV).g;
                half b = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, pixUV - float2(_ChromaticOffset, 0.0)).b;
                half3 col = half3(r, g, b) * _BaseColor.rgb;

                // Horizontal CRT scanlines
                float scan = 0.5 + 0.5 * sin(uv.y * _ScanlineCount * 6.2831853);
                col *= 1.0 - _ScanlineIntensity * (1.0 - scan);

                // Subtle CRT edge vignette
                float2 vigVec = uv * (1.0 - uv.yx);
                float vig = clamp(pow(max(vigVec.x * vigVec.y * 15.0, 0.0), _Vignette), 0.25, 1.0);
                col *= vig;

                return half4(col, 1.0);
            }
            ENDHLSL
        }
    }
}
