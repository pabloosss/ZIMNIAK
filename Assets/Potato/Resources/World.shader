// Painted surfaces of the whole farm in the style of a drawn film: two tones of light with
// a narrow edge, crisp gloss, an ink line around every shape, wind and shadows of clouds.
Shader "Potato/World"
{
    Properties
    {
        _BaseMap ("Grain", 2D) = "white" {}
        _BaseColor ("Paint", Color) = (1,1,1,1)
        [HDR] _EmissionColor ("Glow", Color) = (0,0,0,1)
        _Smoothness ("Smoothness", Range(0,1)) = 0.13
        _Metallic ("Metallic", Range(0,1)) = 0
        _Wind ("Sway in metres", Float) = 0
        _Leaf ("Light through leaves", Range(0,1)) = 0
        _DetailMap ("Ground detail", 2D) = "white" {}
        _Detail ("Ground detail strength", Range(0,1)) = 0
        _Ink ("Outline", Range(0,2)) = 1
        _Turf ("Ground cut out of a map", Range(0,1)) = 0
        _GrassLow ("Grass, dark", Color) = (1,1,1,1)
        _GrassMid ("Grass", Color) = (1,1,1,1)
        _GrassTop ("Grass, bright", Color) = (1,1,1,1)
        _Lip ("Edge of the turf", Color) = (1,1,1,1)
        _Rut ("Shade beside the turf", Color) = (1,1,1,1)
        _EarthLow ("Earth, dark", Color) = (1,1,1,1)
        _EarthMid ("Earth", Color) = (1,1,1,1)
        _EarthTop ("Earth, bright", Color) = (1,1,1,1)
        _Meadow ("Plain meadow around", Color) = (1,1,1,1)
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        TEXTURE2D(_BaseMap);   SAMPLER(sampler_BaseMap);
        TEXTURE2D(_DetailMap); SAMPLER(sampler_DetailMap);

        // One layout for every pass keeps the shader compatible with the SRP batcher.
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half4 _EmissionColor;
            half _Smoothness;
            half _Metallic;
            float _Wind;
            half _Leaf;
            half _Detail;
            half _Ink;
            half _Turf;
            half4 _GrassLow, _GrassMid, _GrassTop, _Lip, _Rut, _EarthLow, _EarthMid, _EarthTop, _Meadow;
        CBUFFER_END

        // The alpha of the vertex colour says how freely a point moves in the wind.
        float3 Sway(float3 world, half freedom)
        {
            float t = _Time.y;
            float gust = 0.6 + 0.4 * sin(t * 0.53 + world.x * 0.09 + world.z * 0.07);
            float2 push;
            push.x = sin(t * 1.7 + world.x * 0.8 + world.z * 0.5) + 0.35 * sin(t * 4.3 + world.z * 3.1);
            push.y = cos(t * 1.4 + world.z * 0.9 - world.x * 0.4) + 0.35 * sin(t * 3.7 + world.x * 2.7);
            world.xz += push * (gust * _Wind * freedom);
            return world;
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                half3 normalWS : TEXCOORD2;
                half4 color : TEXCOORD3;
                half fog : TEXCOORD4;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o = (Varyings)0;
                o.positionWS = Sway(TransformObjectToWorld(v.positionOS.xyz), v.color.a);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.uv = v.uv * _BaseMap_ST.xy + _BaseMap_ST.zw;
                o.color = v.color;
                o.fog = ComputeFogFactor(o.positionCS.z);
                return o;
            }

            float Cell(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float Billow(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(Cell(i), Cell(i + float2(1,0)), f.x),
                            lerp(Cell(i + float2(0,1)), Cell(i + float2(1,1)), f.x), f.y);
            }
            // Broad, slow patches. They only soften the sun and never hide it.
            half CloudShade(float2 world)
            {
                float2 p = world * 0.034 + _Time.y * float2(0.021, 0.012);
                float n = Billow(p) * 0.65 + Billow(p * 2.3 + 7.1) * 0.35;
                return lerp(1.0, 0.66, smoothstep(0.52, 0.74, n));
            }

            // Light turns into shade along a narrow band and gloss is a small spot with an edge.
            half3 Cartoon(half3 albedo, Light light, half3 normal, half3 view)
            {
                half facing = dot(normal, light.direction);
                half band = smoothstep(-0.04, 0.2, facing);
                half spot = pow(saturate(dot(normal, SafeNormalize(light.direction + view))), exp2(2.5 + 7 * _Smoothness));
                spot = smoothstep(0.4, 0.62, spot) * _Smoothness * _Smoothness;
                half reach = light.shadowAttenuation * light.distanceAttenuation * band;
                return (albedo * (0.78 + 0.22 * saturate(facing)) + spot) * light.color * reach;
            }

            float Cut(float value, float edge, float soft) { return smoothstep(edge - soft, edge + soft, value); }
            // Turf and trodden earth, cut out like paper along lines kept in a soft map, so the edges
            // stay sharp right under the feet. Red: how deep a point lies in the path. Green: shade
            // of the grass. Blue: shade of the earth. Alpha: how much shows over the plain meadow.
            float3 Ground(float4 map, float4 soft, float ink)
            {
                float deep = (map.r - 0.5) * 0.8, s = soft.r * 0.8;
                float3 paint = lerp(lerp(_GrassLow.rgb, _GrassMid.rgb, Cut(map.g, 0.42, soft.g)), _GrassTop.rgb, Cut(map.g, 0.615, soft.g));
                float3 earth = lerp(lerp(_EarthLow.rgb, _EarthMid.rgb, Cut(map.b, 0.38, soft.b)), _EarthTop.rgb, Cut(map.b, 0.645, soft.b));
                paint = lerp(paint, _Lip.rgb, Cut(deep, -0.10, s));
                paint = lerp(paint, _Lip.rgb * 0.16, Cut(deep, 0, s));
                paint = lerp(paint, _Rut.rgb, Cut(deep, ink, s));
                paint = lerp(paint, earth, Cut(deep, ink + 0.09, s));
                return lerp(_Meadow.rgb, paint, map.a);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half3 normal = normalize(i.normalWS);
                half3 view = GetWorldSpaceNormalizeViewDir(i.positionWS);
                float4 grain = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
                float4 soft = max(fwidth(grain) * 0.7, 0.0005);
                if (_Turf > 0.5)
                {
                    float away = distance(i.positionWS, _WorldSpaceCameraPos);
                    grain.rgb = Ground(grain, soft, away * lerp(0.0030, 0.0009, saturate(away / 45)));
                }
                half3 albedo = grain.rgb * _BaseColor.rgb * i.color.rgb;
                // Two scales of the same tile hide the repetition on large ground.
                half fine = SAMPLE_TEXTURE2D(_DetailMap, sampler_DetailMap, i.positionWS.xz * 0.9).r;
                half broad = SAMPLE_TEXTURE2D(_DetailMap, sampler_DetailMap, i.positionWS.xz * 0.17).r;
                albedo *= lerp(1.0, fine * broad * 4.0, _Detail);

                InputData data = (InputData)0;
                data.positionWS = i.positionWS;
                data.normalWS = normal;
                data.viewDirectionWS = view;
                data.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
                    data.shadowCoord = TransformWorldToHClip(i.positionWS);
                    data.shadowCoord = ComputeScreenPos(data.shadowCoord);
                #else
                    data.shadowCoord = TransformWorldToShadowCoord(i.positionWS);
                #endif
                half4 mask = half4(1,1,1,1);
                SurfaceData surface = (SurfaceData)0;
                surface.albedo = albedo;
                surface.occlusion = 1;
                surface.alpha = 1;
                AmbientOcclusionFactor ao = CreateAmbientOcclusionFactor(data, surface);

                Light sun = GetMainLight(data, mask, ao);
                sun.shadowAttenuation *= CloudShade(i.positionWS.xz);
                half3 lit = Cartoon(albedo, sun, normal, view);
                half lightness = sun.shadowAttenuation * sun.distanceAttenuation;
                half facing = dot(normal, sun.direction);
                // Leaves pass light on from behind.
                half wrap = saturate((facing + 0.55) / 1.55) - saturate(facing);
                half back = pow(saturate(dot(view, -sun.direction)), 4.0) * 0.55;
                lit += albedo * sun.color * lightness * _Leaf * (wrap * 0.75 + back);

                // Shade keeps the paint rich instead of turning it grey.
                half grey = dot(albedo, half3(0.3, 0.55, 0.15));
                half3 rich = max(lerp(half3(grey, grey, grey), albedo, 1.18), 0.0);
                lit += rich * SampleSH(normal) * ao.indirectAmbientOcclusion;
                // Edges and gloss catch the open sky, metal shows a bright and a dark half of it.
                half3 mirror = reflect(-view, normal);
                half rim = smoothstep(0.35, 0.95, 1 - saturate(dot(normal, view))) * (0.35 + 0.65 * saturate(normal.y + 0.4));
                half3 sky = SampleSH(half3(0, 1, 0)) * ao.indirectAmbientOcclusion;
                lit += sky * rim * (0.05 + 0.3 * _Smoothness);
                lit += sky * (albedo * 0.65 + 0.35) * _Metallic * (smoothstep(0.02, 0.14, mirror.y) - 0.35 * smoothstep(0.5, 0.56, mirror.y));

                #if defined(_ADDITIONAL_LIGHTS)
                    uint pixelLightCount = GetAdditionalLightsCount();
                    #if USE_CLUSTER_LIGHT_LOOP
                    [loop] for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); lightIndex++)
                    {
                        Light other = GetAdditionalLight(lightIndex, data, mask, ao);
                        lit += Cartoon(albedo, other, normal, view);
                    }
                    #endif
                    InputData inputData = data;
                    LIGHT_LOOP_BEGIN(pixelLightCount)
                        Light lamp = GetAdditionalLight(lightIndex, inputData, mask, ao);
                        lit += Cartoon(albedo, lamp, normal, view);
                    LIGHT_LOOP_END
                #endif

                lit += _EmissionColor.rgb;
                return half4(MixFog(lit, InitializeInputDataFog(float4(i.positionWS, 1), i.fog)), 1);
            }
            ENDHLSL
        }

        // The ink line: the same shape a little larger, dark, seen only from inside. Its width is
        // about the same on the screen near and far, and thins out in the distance.
        Pass
        {
            Name "Ink"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Front

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; half4 color : COLOR; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half3 color : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                half fog : TEXCOORD2;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o = (Varyings)0;
                float3 world = Sway(TransformObjectToWorld(v.positionOS.xyz), v.color.a);
                float away = distance(world, _WorldSpaceCameraPos);
                float width = _Ink * away * lerp(0.0024, 0.0007, saturate(away / 45));
                world += TransformObjectToWorldNormal(v.normalOS) * width;
                o.positionWS = world;
                o.positionCS = TransformWorldToHClip(world);
                half3 paint = _BaseColor.rgb * v.color.rgb;
                o.color = (paint * 0.13 + half3(0.012, 0.007, 0.010)) * (0.25 + SampleSH(half3(0, 1, 0)) * 1.6);
                o.fog = ComputeFogFactor(o.positionCS.z);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                return half4(MixFog(i.color, InitializeInputDataFog(float4(i.positionWS, 1), i.fog)), 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; half4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 world = Sway(TransformObjectToWorld(v.positionOS.xyz), v.color.a);
                float3 normal = TransformObjectToWorldNormal(v.normalOS);
                o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(world, normal, _LightDirection)));
                return o;
            }
            half4 Frag(Varyings i) : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On
            ColorMask R
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag

            struct Attributes { float4 positionOS : POSITION; half4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformWorldToHClip(Sway(TransformObjectToWorld(v.positionOS.xyz), v.color.a));
                return o;
            }
            half Frag(Varyings i) : SV_Target { return i.positionCS.z; }
            ENDHLSL
        }

        // Read by the ambient occlusion feature.
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            ZWrite On
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; half4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformWorldToHClip(Sway(TransformObjectToWorld(v.positionOS.xyz), v.color.a));
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float3 normal = normalize(i.normalWS);
                #if defined(_GBUFFER_NORMALS_OCT)
                    float2 packed = saturate(PackNormalOctQuadEncode(normal) * 0.5 + 0.5);
                    return half4(PackFloat2To888(packed), 0);
                #else
                    return half4(normal, 0);
                #endif
            }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/Lit"
}
