// Text on boards and packets. Unlike the built-in font shader it respects depth
// and hides the mirrored back. It works in URP as an unlit pass.
Shader "Potato/Sign"
{
    Properties
    {
        _MainTex ("Font", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "DisableBatching"="True" }
        Cull Off
        ZWrite Off
        ZTest LEqual
        Offset -1, -1
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;

            struct Input
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };
            struct Varying
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
                float front : TEXCOORD1;
            };

            Varying vert(Input v)
            {
                Varying o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                // Text colours arrive as picked, so convert them when the project uses linear light.
                #ifndef UNITY_COLORSPACE_GAMMA
                    o.color.rgb = GammaToLinearSpace(o.color.rgb);
                #endif
                // Text is readable from its local -Z side.
                float3 camera = mul(unity_WorldToObject, float4(_WorldSpaceCameraPos, 1)).xyz;
                o.front = -camera.z;
                return o;
            }
            fixed4 frag(Varying i) : SV_Target
            {
                clip(i.front);
                return fixed4(i.color.rgb, i.color.a * tex2D(_MainTex, i.uv).a);
            }
            ENDCG
        }
    }
}
