Shader "Kings/Factory/Proiezione modificata"
{
    Properties
    {
        _MainTex ("Sala o facciata ovest", 2D) = "black" {}
        _Right ("Facciata est", 2D) = "black" {}
        _Sala ("Interno", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" "DisableBatching"="True" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off ZTest LEqual ZWrite On
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_Right); SAMPLER(sampler_Right);
            CBUFFER_START(UnityPerMaterial)
                float _Sala;
            CBUFFER_END
            struct Varyings { float4 positionCS : SV_POSITION; float3 ray : TEXCOORD0; };
            Varyings Vert(float3 positionOS : POSITION,float3 original : TEXCOORD0)
            {
                Varyings o;
                o.positionCS=TransformObjectToHClip(positionOS);
                o.ray=original-float3(0,_Sala*(1050.0/870.0),0);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv=.5+(870.0/1182.0)*float2(1,16.0/9.0)*i.ray.xy/max(i.ray.z,.001);
                if(_Sala>.5)return half4(SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,saturate(uv)).rgb,1);
                float px=uv.x*3840;
                if(px<1920)return half4(SAMPLE_TEXTURE2D_LOD(_MainTex,sampler_MainTex,float2(px/1924,uv.y),0).rgb,1);
                return half4(SAMPLE_TEXTURE2D_LOD(_Right,sampler_Right,float2((px-1916)/1924,uv.y),0).rgb,1);
            }
            ENDHLSL
        }
    }
}
