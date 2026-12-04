Shader "DontPop/UI/AirGauge"
{
    Properties
    {
        [PerRendererData] _MainTex ("Gauge Artwork", 2D) = "white" {}
        _AirAmount ("Air Remaining", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "CanUseSpriteAtlas" = "False" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _AirAmount;

            struct Attributes
            {
                float4 vertex : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.color = input.color;
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // Crop the transparent margins while keeping the original paper frame.
                const float2 artworkSize = float2(2172.0, 724.0);
                const float2 cropOrigin = float2(37.0, 271.0);
                const float2 cropSize = float2(2099.0, 182.0);
                float2 uv = saturate(input.uv);
                float2 artworkUV = (cropOrigin + uv * cropSize) / artworkSize;
                half4 artwork = tex2D(_MainTex, artworkUV);
                half trackMask = smoothstep(0.015, 0.047, artwork.b - artwork.r);

                // Sample the two painted track regions at the same height as the frame.
                float fullX = lerp(140.0, 1300.0, uv.x);
                // This tile spans eight stripes so its repeat follows the painted pattern.
                float emptyX = 1518.0 + fmod(uv.x * cropSize.x, 560.0);
                half3 full = tex2D(_MainTex, float2(fullX / artworkSize.x, artworkUV.y)).rgb;
                half3 empty = tex2D(_MainTex, float2(emptyX / artworkSize.x, artworkUV.y)).rgb;

                const float slope = 0.043;
                float fillEdge = lerp(-slope, 1.0 + slope, _AirAmount) + slope * (uv.y - 0.5);
                float edgeWidth = fwidth(uv.x) * 0.5;
                half fill = 1.0 - smoothstep(-edgeWidth, edgeWidth, uv.x - fillEdge);
                artwork.rgb = lerp(artwork.rgb, lerp(empty, full, fill), trackMask);
                return artwork * input.color;
            }
            ENDCG
        }
    }
}
