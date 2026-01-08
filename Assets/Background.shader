Shader "Custom/Background"
{
    Properties
    {
        _topColor("Top Color ", Color) = (1, 1, 1, 1)
        _bottomColor("Bottom Color ", Color) = (0, 0, 0, 1)  
        _middlePosition ("Middle Position", Range(0,1)) = 0.5
        _smoothness ("Smoothness", Range(0,1)) = 0.5
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Opaque" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            fixed4 _topColor;
            fixed4 _bottomColor;
            float _middlePosition;
            float _smoothness;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float t = i.uv.y;

                float3 color;
                if (t < _middlePosition)
                {
                    float localT = t / _middlePosition;
                    localT = smoothstep(0.0, 1.0, localT * (1.0 + _smoothness));
                    color = lerp(_bottomColor.rgb, (_topColor.rgb + _bottomColor.rgb) * 0.5, localT);
                }
                else
                {
                    float localT = (t - _middlePosition) / (1.0 - _middlePosition);
                    localT = smoothstep(0.0, 1.0, localT * (1.0 + _smoothness));
                    color = lerp((_topColor.rgb + _bottomColor.rgb) * 0.5, _topColor.rgb, localT);
                }
                return fixed4(color, 1.0);
            }

            ENDCG
        }
    }
}
