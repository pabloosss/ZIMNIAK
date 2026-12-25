// The sky behind the farm: colour bands, sun, moon, stars and drifting clouds.
Shader "Potato/Sky"
{
    Properties
    {
        _Zenith ("Zenith", Color) = (0.2,0.45,0.8,1)
        _Horizon ("Horizon", Color) = (0.7,0.85,0.95,1)
        _SunColor ("Sun", Color) = (1,0.9,0.7,1)
        _Cloud ("Cloud light", Color) = (1,1,1,1)
        _CloudShade ("Cloud shade", Color) = (0.7,0.76,0.86,1)
        _SunDirection ("Towards the sun", Vector) = (0,1,0,0)
        _Night ("Night", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Zenith, _Horizon, _SunColor, _Cloud, _CloudShade;
                float4 _SunDirection;
                half _Night;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 ray : TEXCOORD0; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.ray = v.positionOS.xyz;
                return o;
            }

            float Cell(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(Cell(i), Cell(i + float2(1,0)), f.x),
                            lerp(Cell(i + float2(0,1)), Cell(i + float2(1,1)), f.x), f.y);
            }
            float Fluff(float2 p)
            {
                float sum = 0, size = 0.5;
                for (int k = 0; k < 5; k++)
                {
                    sum += Noise(p) * size;
                    p = p * 2.07 + float2(3.1, 1.7);
                    size *= 0.5;
                }
                return sum;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 ray = normalize(i.ray);
                float3 sun = normalize(_SunDirection.xyz);
                float up = saturate(ray.y);
                half3 color = lerp(_Horizon.rgb, _Zenith.rgb, 1 - pow(1 - up, 3.2));
                float toSun = saturate(dot(ray, sun));

                // Warm haze around the sun, stronger near the horizon.
                color += _SunColor.rgb * (pow(toSun, 9) * 0.16 + pow(toSun, 90) * 0.35) * (1 - _Night);
                float disc = smoothstep(0.99925, 0.99955, dot(ray, sun));
                color += _SunColor.rgb * disc * 9 * (1 - _Night);

                if (_Night > 0.01 && ray.y > 0)
                {
                    // Stars sit in a grid on the dome, each at a random place of its cell.
                    float2 dome = ray.xz / (1 + ray.y) * 46;
                    float2 cell = floor(dome), spot = frac(dome) - 0.5;
                    float pick = Cell(cell);
                    float2 shift = (float2(Cell(cell + 3.7), Cell(cell + 9.2)) - 0.5) * 0.7;
                    float star = smoothstep(0.09 * pick, 0, length(spot - shift)) * step(0.62, pick);
                    star *= 0.65 + 0.35 * sin(_Time.y * (1 + 3 * pick) + pick * 40);
                    color += star * _Night * smoothstep(0, 0.25, ray.y) * 1.3;
                    float3 moon = normalize(float3(-0.45, 0.5, 0.62));
                    float near = dot(ray, moon);
                    float face = smoothstep(0.99885, 0.9991, near);
                    float bite = smoothstep(0.9988, 0.9992, dot(ray, normalize(moon + float3(0.028, 0.012, 0))));
                    color += half3(1, 0.96, 0.84) * _Night * (face * (1 - bite) * 2.2 + pow(saturate(near), 220) * 0.13);
                }

                if (ray.y > 0.015)
                {
                    float2 plane = ray.xz / (ray.y + 0.16) * 1.15 + _Time.y * float2(0.0052, 0.0028);
                    float body = Fluff(plane);
                    float cover = smoothstep(0.5, 0.66, body);
                    // The same noise a step towards the sun tells which side is lit.
                    float ahead = Fluff(plane + normalize(sun.xz + 0.001) * 0.13);
                    float lightSide = saturate(0.62 + (body - ahead) * 3.6);
                    half3 cloud = lerp(_CloudShade.rgb, _Cloud.rgb, lightSide);
                    cloud += _SunColor.rgb * pow(toSun, 12) * 0.3 * (1 - _Night);
                    color = lerp(color, cloud, cover * 0.94 * smoothstep(0.015, 0.17, ray.y));
                }
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
