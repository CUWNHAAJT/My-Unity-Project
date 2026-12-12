Shader "Lab/Glass" {
 Properties { _BaseColor("Tint",Color)=(.66,.93,1,.2) _Shine("Glass",Range(0,1))=1 }
 SubShader {
    Tags {"Queue"="Transparent+20" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent"}
    Pass {
        Cull Back ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        HLSLPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
        half4 _BaseColor;
        half _Shine;
        CBUFFER_END
        struct V {float4 vertex:POSITION;float3 n:NORMAL;};
        struct P {float4 pos:SV_POSITION;float3 n:TEXCOORD0;float3 p:TEXCOORD1;};
        P vert(V v) {
            P o; o.pos=TransformObjectToHClip(v.vertex.xyz);o.n=TransformObjectToWorldNormal(v.n);
            o.p=TransformObjectToWorld(v.vertex.xyz);return o;
        }
        half4 frag(P i):SV_Target {
            float3 n=normalize(i.n), v=GetWorldSpaceNormalizeViewDir(i.p);
            float3 vn=TransformWorldToViewDir(n);
            float fresnel=pow(1-saturate(dot(v,n)),2.35);
            float sheen=pow(saturate(1-abs(vn.x+.57)),44)*.65 +pow(saturate(1-abs(vn.x-.77)),22)*.45;
            float rim=saturate(fresnel*1.9+sheen)*_Shine;
            half light=.73+.27*saturate(dot(n,normalize(float3(-.45,.88,-.4))));
            return half4(lerp(_BaseColor.rgb*light,half3(.87,1,1),rim),saturate(_BaseColor.a+rim*.75));
        }
        ENDHLSL
    }
 }
}
