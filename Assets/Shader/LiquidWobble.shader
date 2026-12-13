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
        [HideInInspector] _Studio ("Studio", Float) = 0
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
                float _Studio;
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
                if (_Studio < .5) return isFront ? bodyCol : _TopColor;

                float3 n = normalize(input.normalWS);
                float3 vn = TransformWorldToViewDir(n);
                float level = saturate(input.fillEdge / max(_FillAmount, .00001));
                float sky = saturate(.55 + .42 * vn.x + .12 * vn.y);
                float edge = smoothstep(.964,1,level);
                float low = 1 - smoothstep(.04,.21,level);
                float caustic = (1 - smoothstep(.01,.16,abs(level-.2))) * (1 - abs(vn.x));
                float sheen = pow(saturate(1 - abs(vn.x+.42)),12);
                float strip = pow(saturate(1 - abs(vn.x-.68)),45);
                if (!isFront) {
                    float band = .65 + .35 * pow(saturate(1-abs(vn.x+.12)),2);
                    half3 top = lerp(_TopColor.rgb*band, half3(.94,1,.98), .28*edge+.12*sheen);
                    return half4(top,_TopColor.a);
                }
                float3 light = _BaseColor.rgb * (.47+.41*sky+.18*level+.14*caustic-.22*low);
                light += _BaseColor.rgb * .16 * pow(saturate(1-abs(vn.x+.35)),3);
                light = lerp(light,_RimColor.rgb,saturate(.48*edge+.38*fresnel+.22*strip+.07*sheen));
                return half4(light, saturate(_BaseColor.a+.28*fresnel+.29*edge+.09*low));
            }
            ENDHLSL
        }
    }
}