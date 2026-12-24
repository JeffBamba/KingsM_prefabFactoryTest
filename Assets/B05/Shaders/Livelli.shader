Shader "Kings/B05/Livelli"
{
    Properties { _MainTex ("Atlante", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" "DisableBatching"="True" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off ZWrite Off ZTest LEqual
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGB
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_local _ B05_RADIAL
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; half4 tint : COLOR; float gate : TEXCOORD1; };
            Varyings Vert(float3 p : POSITION, float2 uv : TEXCOORD0, half4 tint : COLOR)
            {
                Varyings o;
                o.pos=TransformObjectToHClip(p);
                o.uv=uv; o.tint=tint;
                // Keep the walk-in and its shadow out of the pillarbox on ultrawide displays.
                o.gate=p.x+p.z*(1182.0/(2.0*870.0));
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                clip(i.gate);
                float2 xy=i.uv*2.0-1.0;
                half r=saturate(1.0-dot(xy,xy));
                #if defined(B05_RADIAL)
                return half4(i.tint.rgb,i.tint.a*r*r);
                #else
                return SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv)*i.tint;
                #endif
            }
            ENDHLSL
        }
    }
}
