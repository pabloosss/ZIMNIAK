// The pond. Depth comes from the vertex colour, the sky is mirrored with a simple gradient.
Shader "Potato/Water"
{
    Properties
    {
        _Shallow ("Shallow", Color) = (0.36,0.68,0.66,1)
        _Deep ("Deep", Color) = (0.08,0.28,0.38,1)
        _Sky ("Sky", Color) = (0.6,0.8,0.95,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-20" }
        Pass
        {
            Name "Water"
            Tags { "LightMode"="UniversalForward" }
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Shallow, _Deep, _Sky;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; half4 color : COLOR; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half shore : TEXCOORD1;
                half fog : TEXCOORD2;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.shore = v.color.r;
                o.fog = ComputeFogFactor(o.positionCS.z);
                return o;
            }

            // Slope of several crossing ripples.
            float2 Ripples(float2 p)
            {
                float t = _Time.y;
                float2 slope = float2(0, 0);
                slope += float2(0.8, 0.6) * cos(dot(p, float2(0.8, 0.6)) * 2.3 + t * 1.1);
                slope += float2(-0.5, 0.86) * cos(dot(p, float2(-0.5, 0.86)) * 3.7 + t * 1.5) * 0.7;
                slope += float2(0.26, -0.96) * cos(dot(p, float2(0.26, -0.96)) * 6.1 - t * 2.1) * 0.5;
                slope += float2(-0.94, -0.34) * cos(dot(p, float2(-0.94, -0.34)) * 9.7 + t * 2.7) * 0.35;
                return slope * 0.045;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 slope = Ripples(i.positionWS.xz);
                half3 normal = normalize(half3(-slope.x, 1, -slope.y));
                half3 view = GetWorldSpaceNormalizeViewDir(i.positionWS);
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                half3 body = lerp(_Deep.rgb, _Shallow.rgb, smoothstep(0.1, 0.95, i.shore));
                half3 color = body * (sun.color * sun.shadowAttenuation * saturate(sun.direction.y + 0.2) + SampleSH(normal));
                half fresnel = 0.04 + 0.8 * pow(1 - saturate(dot(normal, view)), 4);
                color = lerp(color, _Sky.rgb, fresnel);
                half glint = pow(saturate(dot(normal, normalize(sun.direction + view))), 420);
                color += sun.color * glint * 3 * sun.shadowAttenuation;
                // A thin moving line of foam along the bank.
                half foam = smoothstep(0.93, 0.98, i.shore + slope.x * 0.6 + 0.012 * sin(_Time.y * 1.3 + i.positionWS.x * 2));
                color = lerp(color, (sun.color * sun.shadowAttenuation + SampleSH(normal)) * 0.8, foam * 0.55);
                return half4(MixFog(color, InitializeInputDataFog(float4(i.positionWS, 1), i.fog)), 1);
            }
            ENDHLSL
        }
    }
}
