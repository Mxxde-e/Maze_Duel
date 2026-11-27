Shader "MazeDuel/CryptTorchLighting"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Ambient ("Ambient stone colour", Color) = (0.62,0.67,0.79,1)
        _Warmth ("Torch colour", Color) = (1.65,1.05,0.42,1)
        [HideInInspector] _TorchCount ("Torch count", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _Ambient;
                half4 _Warmth;
                float4 _TorchPositions[16];
                float _TorchCount;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; };
            struct Varyings { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; float2 positionWS:TEXCOORD1; half4 color:COLOR; };
            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 world=TransformObjectToWorld(input.positionOS.xyz);
                o.positionWS=world.xy;
                o.positionCS=TransformWorldToHClip(world);
                o.uv=input.uv;
                o.color=input.color*_Color;
                return o;
            }
            half4 Frag(Varyings input):SV_Target
            {
                half4 tex=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,input.uv)*input.color;
                float3 illumination=_Ambient.rgb;
                for(int i=0;i<min((int)_TorchCount,16);i++)
                {
                    float4 torch=_TorchPositions[i];
                    float d=distance(input.positionWS,torch.xy);
                    float falloff=1-smoothstep(0.0,torch.z,d);
                    float flicker=1+0.055*sin((_Time.y+torch.w)*11)+0.025*sin((_Time.y+torch.w)*23);
                    illumination+=_Warmth.rgb*falloff*falloff*flicker;
                }
                return half4(tex.rgb*illumination,tex.a);
            }
            ENDHLSL
        }
    }
}
