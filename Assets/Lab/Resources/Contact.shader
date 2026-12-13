Shader "Lab/Contact"
{
    Properties { _Tint("Color",Color)=(0,0,0,1) }
    SubShader {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-70" "RenderType"="Transparent" }
        Pass {
            ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Input {float4 vertex:POSITION;float2 uv:TEXCOORD0;};
            struct Output {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
            half4 _Tint;
            Output vert(Input i){
                Output o;o.pos=TransformObjectToHClip(i.vertex.xyz);o.uv=i.uv;return o;
            }
            half4 frag(Output p):SV_Target {
                half d=length(2*p.uv-1);
                half contact=.84*(1-smoothstep(.4,.54,d))+.36*(1-smoothstep(.37,.99,d));
                half caustic=1-smoothstep(.008,.06,abs(d-.51));
                half side=pow(saturate(1-abs(p.uv.x-.4)),4);
                return half4(lerp(_Tint.rgb,half3(.19,.77,.72),.22*caustic*side),saturate(contact)*_Tint.a);
            }
            ENDHLSL
        }
    }
}
