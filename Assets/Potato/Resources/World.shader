// Painted surfaces of the whole farm: grain texture, vertex colours, wind, soft light
// through leaves and the slow shadows of passing clouds.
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

            half4 Frag(Varyings i) : SV_Target
            {
                half3 normal = normalize(i.normalWS);
                half3 view = GetWorldSpaceNormalizeViewDir(i.positionWS);
                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb * i.color.rgb;
                // Two scales of the same tile hide the repetition on large ground.
                half fine = SAMPLE_TEXTURE2D(_DetailMap, sampler_DetailMap, i.positionWS.xz * 0.9).r;
                half broad = SAMPLE_TEXTURE2D(_DetailMap, sampler_DetailMap, i.positionWS.xz * 0.17).r;
                albedo *= lerp(1.0, fine * broad * 4.0, _Detail);

                SurfaceData surface = (SurfaceData)0;
                surface.albedo = albedo;
                surface.metallic = _Metallic;
                surface.smoothness = _Smoothness;
                surface.occlusion = 1;
                surface.alpha = 1;
                BRDFData brdf;
                InitializeBRDFData(surface, brdf);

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
                AmbientOcclusionFactor ao = CreateAmbientOcclusionFactor(data, surface);

                Light sun = GetMainLight(data, mask, ao);
                sun.shadowAttenuation *= CloudShade(i.positionWS.xz);
                half3 lit = LightingPhysicallyBased(brdf, sun, normal, view);
                half lightness = sun.shadowAttenuation * sun.distanceAttenuation;
                half facing = dot(normal, sun.direction);
                // Leaves pass light on from behind; other paint only gets a softer edge of shade.
                half wrap = saturate((facing + 0.55) / 1.55) - saturate(facing);
                half back = pow(saturate(dot(view, -sun.direction)), 4.0) * 0.55;
                lit += albedo * sun.color * lightness * _Leaf * (wrap * 0.75 + back);

                half3 sky = SampleSH(normal);
                lit += albedo * sky * ao.indirectAmbientOcclusion;
                // The open sky stands in for a reflection probe.
                half3 mirror = reflect(-view, normal);
                half rim = Pow4(1 - saturate(dot(normal, view)));
                half3 above = SampleSH(half3(0, 1, 0)) * lerp(0.45, 1.5, smoothstep(-0.25, 0.6, mirror.y));
                lit += above * lerp(brdf.specular, brdf.grazingTerm.xxx, rim) * (0.25 + _Smoothness) * ao.indirectAmbientOcclusion;

                #if defined(_ADDITIONAL_LIGHTS)
                    uint pixelLightCount = GetAdditionalLightsCount();
                    #if USE_CLUSTER_LIGHT_LOOP
                    [loop] for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); lightIndex++)
                    {
                        Light other = GetAdditionalLight(lightIndex, data, mask, ao);
                        lit += LightingPhysicallyBased(brdf, other, normal, view);
                    }
                    #endif
                    InputData inputData = data;
                    LIGHT_LOOP_BEGIN(pixelLightCount)
                        Light lamp = GetAdditionalLight(lightIndex, inputData, mask, ao);
                        lit += LightingPhysicallyBased(brdf, lamp, normal, view);
                    LIGHT_LOOP_END
                #endif

                lit += _EmissionColor.rgb;
                return half4(MixFog(lit, InitializeInputDataFog(float4(i.positionWS, 1), i.fog)), 1);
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
