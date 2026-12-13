Shader "Lab/StudioBackground"
{
    Properties { _MainTex("Studio", 2D)="black" {} }
    SubShader {
        Tags { "Queue"="Background+10" "RenderPipeline"="UniversalPipeline" }
        Pass {
            ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Input {float4 vertex:POSITION;float2 uv:TEXCOORD0;};
            struct Output {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            float4 _Crop;
            float _CameraFeed;
            Output vert(Input v) {
                Output o;
                o.pos=TransformObjectToHClip(v.vertex.xyz);
                o.uv=v.uv;
                return o;
            }
            half4 frag(Output p):SV_Target {
                float2 uv=(p.uv-.5)*_Crop.xy+.5+_Crop.zw;
                half3 rgb=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv).rgb;
                if (_CameraFeed>.5) return half4(rgb,1);
                float2 v=(p.uv-.5)*2;
                float light=1.01-.22*v.x*v.x-.32*v.y*v.y;
                light*=1-.81*smoothstep(.58,1,p.uv.y);
                light*=.38+.62*smoothstep(0,.32,p.uv.y);
                rgb=lerp(rgb,half3(.021,.099,.104),.085);
                return half4(rgb*light,1);
            }
            ENDHLSL
        }
    }
}
