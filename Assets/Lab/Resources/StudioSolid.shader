Shader "Lab/StudioSolid" {
 Properties {
    _BaseColor("Pigment",Color)=(.3,.7,.7,1)
    _Shine("Gloss",Range(0,1))=.2
 }
 SubShader {
    Tags {"Queue"="Geometry+4" "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
    Pass {
        Cull Back ZWrite On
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
            P o;
            o.pos=TransformObjectToHClip(v.vertex.xyz);
            o.n=TransformObjectToWorldNormal(v.n);
            o.p=TransformObjectToWorld(v.vertex.xyz);return o;
        }
        half4 frag(P i):SV_Target {
            float3 eye=GetWorldSpaceNormalizeViewDir(i.p);
            float3 n=normalize(i.n);
            float3 N=TransformWorldToViewDir(n);
            float3 r=TransformWorldToViewDir(reflect(-eye,n));
            float edge=pow(1-saturate(dot(n,eye)),3);
            float key=saturate(dot(N,normalize(float3(-.55,.61,.62))));
            float bounce=saturate(dot(N,normalize(float3(.83,-.03,.4))));
            half3 base=_BaseColor.rgb*(.45+.54*key+.12*bounce);
            float ceiling=pow(saturate(dot(r,normalize(float3(-.56,.81,-.28)))),11);
            float window=pow(saturate(dot(r,normalize(float3(-.9,.35,.1)))),16);
            float strip=pow(saturate(1-abs(r.x-.88)),19)*saturate(1-abs(r.y));
            float3 light=half3(.78,.99,1)*(.24*edge+.65*ceiling+.36*window+.46*strip);
            return half4(base+light*_Shine,1);
        }
        ENDHLSL
    }
 }
}
