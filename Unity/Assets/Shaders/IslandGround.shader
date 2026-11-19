// 섬 바닥 (세부 기획서 SYS-03). 빛의 영향을 받지 않고(Unlit) 그림 색을 그대로 보인다.
// 세 바닥 텍스처를 월드 좌표로 이어 깔아 칸마다 무늬가 끊기지 않게 하고,
// 칸당 1픽셀 가중치 텍스처(쌍선형)로 섞어 칸 경계가 부드럽게 넘어가게 한다.
Shader "Drift30/IslandGround"
{
    Properties
    {
        _Tex0 ("Ground 0 (R)", 2D) = "white" {}
        _Tex1 ("Ground 1 (G)", 2D) = "white" {}
        _Tex2 ("Ground 2 (B)", 2D) = "white" {}
        _Weights ("Weights (칸당 1픽셀)", 2D) = "red" {}
        _TextureTiles ("Texture Tiles", Float) = 4
        _MapSize ("Map Size (칸)", Vector) = (10, 8, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }
        Pass
        {
            Name "Unlit"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_Tex0); SAMPLER(sampler_Tex0);
            TEXTURE2D(_Tex1); SAMPLER(sampler_Tex1);
            TEXTURE2D(_Tex2); SAMPLER(sampler_Tex2);
            TEXTURE2D(_Weights); SAMPLER(sampler_Weights);

            CBUFFER_START(UnityPerMaterial)
                float _TextureTiles;
                float4 _MapSize;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; };

            Varyings vert (Attributes input)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }

            half4 frag (Varyings i) : SV_Target
            {
                float2 uv = i.positionWS.xz / _TextureTiles;
                half3 c0 = SAMPLE_TEXTURE2D(_Tex0, sampler_Tex0, uv).rgb;
                half3 c1 = SAMPLE_TEXTURE2D(_Tex1, sampler_Tex1, uv).rgb;
                half3 c2 = SAMPLE_TEXTURE2D(_Tex2, sampler_Tex2, uv).rgb;
                // 칸 (x, z)의 가중치 픽셀 중심이 칸 중심과 겹치도록 지도 크기로 나눈다
                half3 w = SAMPLE_TEXTURE2D(_Weights, sampler_Weights, i.positionWS.xz / _MapSize.xy).rgb;
                w /= max(w.r + w.g + w.b, 1e-4);
                return half4(c0 * w.r + c1 * w.g + c2 * w.b, 1);
            }
            ENDHLSL
        }
    }
}
