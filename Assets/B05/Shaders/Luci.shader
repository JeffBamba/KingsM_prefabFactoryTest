Shader "Kings/B05/Luci"
{
    Properties { _MainTex ("Atlante", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off ZWrite Off ZTest LEqual
            Blend One OneMinusSrcColor
            ColorMask RGB
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; half4 tint : COLOR; };
            Varyings Vert(float3 p : POSITION, float2 uv : TEXCOORD0, half4 tint : COLOR)
            {
                Varyings o;
                o.pos=TransformObjectToHClip(p);
                o.uv=uv; o.tint=tint;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float2 xy=i.uv*2.0-1.0;
                half r=saturate(1.0-dot(xy,xy));
                return half4(i.tint.rgb*r*r*r,1);
            }
            ENDHLSL
        }
    }
}
