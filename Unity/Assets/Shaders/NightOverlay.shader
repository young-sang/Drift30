// 밤 어둠 덮개 (세부 기획서 TIM-01·CRF-03). 화면 전체를 덮는 UI 그림의 투명도를
// 빛(모닥불 등) 둘레의 타원 안에서 0으로 빼서 땅이 보이게 한다. 가장자리는 부드럽게 이어진다.
// 빛 좌표는 NightOverlayUI가 화면 비율(0~1)로 넘긴다: xy = 가운데, zw = 가로·세로 반지름.
Shader "Drift30/NightOverlay"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Feather ("Edge (radius ratio)", Float) = 0.33
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" "PreviewType" = "Plane" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            #define MAX_LIGHTS 8

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            int _LightCount;
            float4 _Lights[MAX_LIGHTS];
            float _Feathers[MAX_LIGHTS];

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 c = i.color;
                float dark = 1.0;
                for (int k = 0; k < MAX_LIGHTS; k++)
                {
                    if (k >= _LightCount)
                    {
                        break;
                    }
                    // 타원 반지름으로 나눈 거리: 1이면 반경 경계
                    float2 d = (i.uv - _Lights[k].xy) / max(_Lights[k].zw, 1e-5);
                    float r = length(d);
                    float lit = 1.0 - smoothstep(1.0, 1.0 + _Feathers[k], r);
                    dark = min(dark, 1.0 - lit);
                }
                c.a *= dark;
                return c;
            }
            ENDCG
        }
    }
}
