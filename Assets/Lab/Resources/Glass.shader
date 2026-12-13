Shader "Lab/Glass" {
 Properties {
    _BaseColor("Tint",Color)=(.66,.93,1,.2)
    _Shine("Glass",Range(0,1))=1
    _Wall("Glass wall",Range(0,1))=0
 }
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
        half _Wall;
        CBUFFER_END
        struct V {float4 vertex:POSITION;float3 n:NORMAL;};
        struct P {float4 pos:SV_POSITION;float3 n:TEXCOORD0;float3 p:TEXCOORD1;};
        P vert(V v) {
            P o; o.pos=TransformObjectToHClip(v.vertex.xyz);o.n=TransformObjectToWorldNormal(v.n);
            o.p=TransformObjectToWorld(v.vertex.xyz);return o;
        }
        float highlight(float v, float c, float width){
            return 1-smoothstep(width*.4,width,abs(v-c));
        }
        half4 frag(P i):SV_Target {
            float3 n=normalize(i.n), v=GetWorldSpaceNormalizeViewDir(i.p);
            float3 vn=TransformWorldToViewDir(n);
            float facing=saturate(dot(n,v));
            float fresnel=pow(1-facing,2.75);
            float3 refl=TransformWorldToViewDir(reflect(-v,n));
            float strip=highlight(vn.x,-.74,.035)*.85+highlight(vn.x,-.63,.09)*.32;
            strip+=highlight(vn.x,.81,.056)*.80+highlight(vn.x,.57,.02)*.42;
            float rim=saturate(fresnel*2+strip)*_Shine;
            half light=.76+.24*saturate(dot(n,normalize(float3(-.45,.88,-.4))));
            if(_Wall>.5){
                float edge=pow(1-facing,1.65);
                float dark=highlight(abs(vn.x),.91,.052);
                float spec=pow(saturate(dot(refl,normalize(float3(-.6,.68,.3)))),14);
                float white=saturate((1-dark)*edge*.82+strip*(.75+vn.y*.21)+spec*.47);
                float alpha=saturate(.058+edge*.48+strip*.55+spec*.31+dark*.12);
                half3 color=lerp(half3(.04,.23,.29),half3(.89,1,1),saturate(white*1.8+.16+vn.y*.13-dark*.5));
                return half4(color,alpha);
            }
            if (_Shine>.65) {
                float glint=pow(saturate(dot(refl,normalize(float3(-.5,.68,-.22)))),9);
                float shadow=smoothstep(.35,.91,abs(vn.y));
                half3 surface=_BaseColor.rgb*(.46+.45*light-.38*shadow);
                float amount=saturate(.95*rim+.65*glint+.1*vn.y);
                return half4(lerp(surface,half3(.89,1,1),amount),saturate(_BaseColor.a+amount*.61));
            }
            return half4(lerp(_BaseColor.rgb*light,half3(.83,1,1),rim),saturate(_BaseColor.a+rim*.70));
        }
        ENDHLSL
    }
 }
}
