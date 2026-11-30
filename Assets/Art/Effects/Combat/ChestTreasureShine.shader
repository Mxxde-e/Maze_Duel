Shader "MazeDuel/ChestTreasureShine"
{
    Properties { [PerRendererData] _MainTex("Sprite", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            struct Attributes { float3 positionOS : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; float phase : TEXCOORD1; };
            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS);
                o.uv = v.uv; o.color = v.color;
                o.phase = UNITY_MATRIX_M._m03 * .17 + UNITY_MATRIX_M._m13 * .11;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv) * i.color;
                // A brief diagonal glint, with a long quiet gap between passes.
                float sweep = frac(_Time.y * .27 + i.phase) * 5.0 - 1.5;
                float band = 1.0 - smoothstep(.025, .16, abs(i.uv.x + i.uv.y * .65 - sweep));
                float metal = smoothstep(.18, .65, max(c.r, c.g));
                c.rgb = saturate(c.rgb * 1.22 + half3(.95, .8, .4) * band * metal * .7);
                return c;
            }
            ENDHLSL
        }
    }
}
