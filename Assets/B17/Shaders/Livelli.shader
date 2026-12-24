Shader "Kings/B17/Livelli"
{
    Properties
    {
        _MainTex ("Atlante", 2D) = "white" {}
        [Enum(UnityEngine.Rendering.BlendMode)] _Destination ("Destinazione", Float) = 10
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off ZWrite Off ZTest Always
            Blend One [_Destination], One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            struct Varyings { float4 positionCS : SV_POSITION; float3 uvq : TEXCOORD0; half alpha : COLOR; };
            Varyings Vert(float3 pos : POSITION, float2 uv : TEXCOORD0, half4 color : COLOR)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(pos);
                // The colour plates are affine in the reference image, including the angled bar.
                o.uvq = float3(uv, 1) * o.positionCS.w;
                o.alpha = color.a;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uvq.xy / i.uvq.z);
                c.a *= i.alpha;
                return half4(c.rgb*c.a, c.a);
            }
            ENDHLSL
        }
    }
}
