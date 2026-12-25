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
            // One drawn cloud: a row of puffs on a flat base. Positive inside. The second number
            // says how high the point lies between the base and the top.
            float2 Puffs(float2 p, float seed)
            {
                float body = -1.0;
                for (int k = 0; k < 6; k++)
                {
                    float n = float(k);
                    float side = (n - 2.5) / 2.5;
                    float big = 1.0 - side * side * 0.75;
                    float2 c = float2(side * 0.78 + (Cell(float2(seed, n)) - 0.5) * 0.20, 0.10 + big * (0.16 + 0.22 * Cell(float2(n, seed + 4.0))));
                    float r = 0.16 + big * (0.18 + 0.13 * Cell(float2(seed + 9.0, n)));
                    body = max(body, r - length(p - c));
                }
                body = min(body, p.y + 0.03 + 0.02 * sin(p.x * 9.0 + seed));
                return float2(body, p.y);
            }
            // A ring of clouds around the horizon. The number of cells is whole, so the ring closes.
            half2 Ring(float azimuth, float height, float cells, float size, float drift, float salt)
            {
                float x = azimuth * cells + drift;
                float here = floor(x);
                half2 best = half2(0, 0);
                for (int k = -1; k <= 1; k++)
                {
                    float id = here + float(k);
                    float seed = fmod(id + cells * 8.0, cells) + salt;
                    if (Cell(float2(seed, 1.7)) < 0.30) continue;
                    float wide = size * (0.70 + 0.75 * Cell(float2(seed, 5.1)));
                    float middle = id + 0.5 + (Cell(float2(seed, 2.3)) - 0.5) * 0.5;
                    float base = 0.10 + 0.30 * Cell(float2(seed, 3.9)) * Cell(float2(seed, 7.7));
                    float2 p = float2((x - middle) / wide, (height - base) * cells / (6.2832 * wide));
                    float2 puff = Puffs(p, seed);
                    float cover = smoothstep(0.0, 0.018, puff.x);
                    // Light above, shade below, with a drawn border between them.
                    float light = smoothstep(0.10, 0.13, puff.y + puff.x * 0.45 + 0.05 * sin(p.x * 7.0 + seed));
                    if (cover > best.x) best = half2(cover, light);
                }
                return best;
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

                if (ray.y > 0.0)
                {
                    float azimuth = atan2(ray.x, ray.z) / 6.2832 + 0.5;
                    float haze = smoothstep(0.03, 0.22, ray.y);
                    // Small and pale in the distance, large and bright in front.
                    half2 far = Ring(azimuth, ray.y * 1.5, 17.0, 0.36, _Time.y * 0.0035, 31.0);
                    half2 near = Ring(azimuth, ray.y, 9.0, 0.33, _Time.y * 0.0050, 3.0);
                    half3 glow = _SunColor.rgb * pow(toSun, 12) * 0.3 * (1 - _Night);
                    color = lerp(color, lerp(_CloudShade.rgb, _Cloud.rgb * 1.2, far.y) + glow, far.x * 0.70 * haze);
                    color = lerp(color, lerp(_CloudShade.rgb, _Cloud.rgb * 1.32, near.y) + glow, near.x * 0.98 * haze);
                }
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
