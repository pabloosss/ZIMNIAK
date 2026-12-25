// Drawn glass: almost clear in the middle, a dark edge like an ink line and two crisp highlights.
Shader "Potato/Glass"
{
    Properties
    {
        _Tint ("Tint, alpha is how much it hides", Color) = (0.62,0.90,0.94,0.13)
        _Edge ("Edge", Color) = (0.05,0.17,0.22,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Name "Glass"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint, _Edge;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half3 normal = normalize(i.normalWS);
                half3 view = GetWorldSpaceNormalizeViewDir(i.positionWS);
                half3 sky = SampleSH(half3(0, 1, 0));
                half edge = 1 - saturate(dot(normal, view));
                half4 color = half4(_Tint.rgb * (sky * 1.5), _Tint.a);
                // The glass gets thicker towards the edge and ends with a line.
                color.a = lerp(color.a, 0.55, smoothstep(0.35, 0.95, edge));
                half rim = smoothstep(0.78, 0.86, edge);
                color.rgb = lerp(color.rgb, _Edge.rgb * (sky * 1.6 + 0.15), rim);
                color.a = lerp(color.a, 0.95, rim);
                // A window of light above and a thin one below, both in the space of the viewer.
                half3 mirror = reflect(-view, normal);
                half above = smoothstep(0.50, 0.54, mirror.y) * (1 - smoothstep(0.80, 0.84, mirror.y)) * (1 - rim);
                half below = smoothstep(-0.52, -0.49, mirror.y) * (1 - smoothstep(-0.40, -0.37, mirror.y)) * (1 - rim);
                half shine = above * 0.62 + below * 0.22;
                color.rgb = lerp(color.rgb, sky * 2.2 + 0.25, saturate(shine * 1.4));
                color.a = max(color.a, shine);
                return color;
            }
            ENDHLSL
        }
    }
}
