Shader "Lab/StudioInk" {
 Properties {
    _MainTex("Font",2D)="white" {}
    _Radius("Bottle radius",Float)=0
 }
 SubShader {
    Tags {"Queue"="Transparent+32" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent"}
    Pass {
        Cull Off ZWrite Off ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
        HLSLPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
        float _Radius;
        struct V {float4 vertex:POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;};
        struct P {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;};
        P vert(V v) {
            P o;
            float3 p=v.vertex.xyz;
            if(_Radius>.001){
                float a=p.x/_Radius;
                p.x=_Radius*sin(a);
                p.z+=_Radius*(1-cos(a));
            }
            o.pos=TransformObjectToHClip(p);
            o.color=v.color;
            #ifndef UNITY_COLORSPACE_GAMMA
            o.color.rgb=SRGBToLinear(o.color.rgb);
            #endif
            o.uv=v.uv;return o;
        }
        half4 frag(P i):SV_Target {
            return half4(i.color.rgb,i.color.a*SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).a);
        }
        ENDHLSL
    }
 }
}
