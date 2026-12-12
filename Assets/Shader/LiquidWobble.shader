Shader "Custom/LiquidWobble"
{
    Properties
    {
        _BaseColor ("Màu thân nước", Color) = (0.2, 0.75, 1.0, 0.65)
        _TopColor ("Màu mặt thoáng", Color) = (0.55, 0.9, 1.0, 0.85)
        _RimColor ("Màu viền phản sáng", Color) = (1.0, 1.0, 1.0, 0.9)
        _FillAmount ("Mức nước (Fill Amount)", Float) = 0.0
        _FillAxis ("Trục dâng nước", Vector) = (1, 0, 0, 0)
        _WobbleAxis1 ("Trục nghiêng 1", Vector) = (0, 1, 0, 0)
        _WobbleAxis2 ("Trục nghiêng 2", Vector) = (0, 0, 1, 0)
        _WobbleX ("Nghiêng 1", Float) = 0.0
        [Toggle] _DepthWrite ("Write depth", Float) = 1
        _WobbleZ ("Nghiêng 2", Float) = 0.0
    }

    SubShader
    {
        Tags 
        { 
            "RenderType" = "Transparent" 
            "Queue" = "Transparent" 
            "RenderPipeline" = "UniversalPipeline" 
        }

        Pass
        {
            ZWrite [_DepthWrite]
            Cull Off
            AlphaToMask Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float fillEdge : TEXCOORD2;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _TopColor;
                half4 _RimColor;
                float _FillAmount;
                float4 _FillAxis;
                float4 _WobbleAxis1;
                float4 _WobbleAxis2;
                float _WobbleX;
                float _WobbleZ;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);

                // Tính khoảng cách từ đáy bình dọc theo trục nằm ngang của bình
                float3 objectOriginWS = UNITY_MATRIX_M._m03_m13_m23;
                float3 worldPosOffset = output.positionWS - objectOriginWS;

                float height = dot(worldPosOffset, normalize(_FillAxis.xyz));
                float wobble = dot(worldPosOffset, normalize(_WobbleAxis1.xyz)) * _WobbleX 
                             + dot(worldPosOffset, normalize(_WobbleAxis2.xyz)) * _WobbleZ;

                output.fillEdge = height + wobble;
                return output;
            }

            half4 frag(Varyings input, FRONT_FACE_TYPE frontFace : FRONT_FACE_SEMANTIC) : SV_Target
            {
                clip(_FillAmount - input.fillEdge);

                float3 viewDirWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                float fresnel = pow(1.0 - saturate(dot(normalize(input.normalWS), viewDirWS)), 2.5);
                half4 bodyCol = lerp(_BaseColor, _RimColor, fresnel * 0.45);

                bool isFront = IS_FRONT_VFACE(frontFace, true, false);
                return isFront ? bodyCol : _TopColor;
            }
            ENDHLSL
        }
    }
}