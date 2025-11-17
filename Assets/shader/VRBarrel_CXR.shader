Shader "Custom/VRBarrel_CXR"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Distortion ("Distortion Strength", Range(0,1)) = 0.2
        _XOffset ("UV X Offset", Float) = 0.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;

            float _Distortion;
            float _XOffset;

            // ----------------------------
            // 배럴 왜곡 함수
            // ----------------------------
            float2 BarrelDistort(float2 uv, float strength)
            {
                float2 centered = uv * 2 - 1;      // -1~1 정규화
                float r2 = dot(centered, centered);
                float k = 1 + strength * r2;
                float2 distorted = centered * k;
                return (distorted + 1) * 0.5;      // 다시 0~1로
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);

                // 기본 UV + 좌우 분리 오프셋
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.uv.x += _XOffset;

                UNITY_TRANSFER_FOG(o, o.vertex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // 배럴 왜곡 적용
                float2 uv = BarrelDistort(i.uv, _Distortion);

                fixed4 col = tex2D(_MainTex, uv);
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
}
