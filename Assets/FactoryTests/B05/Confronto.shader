Shader "Kings/Factory/B05/Confronto"
{
    Properties
    {
        _MainTex ("Master Ovest", 2D) = "black" {}
        _East ("Master Est", 2D) = "black" {}
        _Mask ("HUD", 2D) = "black" {}
        _Cut ("Divisione", Float) = -1
        _Hud ("Mostra HUD", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Overlay" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off ZTest Always ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_East); SAMPLER(sampler_East);
            TEXTURE2D(_Mask); SAMPLER(sampler_Mask);
            CBUFFER_START(UnityPerMaterial)
            float _Cut, _Hud;
            CBUFFER_END
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings Vert(float3 p:POSITION,float2 uv:TEXCOORD0)
            {
                Varyings o; o.pos=TransformObjectToHClip(p); o.uv=uv; return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float px=i.uv.x*3840.0;
                half3 col=px<1920.0 ?
                    SAMPLE_TEXTURE2D_LOD(_MainTex,sampler_MainTex,float2(px/1924.0,i.uv.y),0).rgb :
                    SAMPLE_TEXTURE2D_LOD(_East,sampler_East,float2((px-1916.0)/1924.0,i.uv.y),0).rgb;
                half a=SAMPLE_TEXTURE2D(_Mask,sampler_Mask,i.uv).r*_Hud;
                if(abs(_Cut-i.uv.x)<0.0007) return half4(1,.7,.21,1);
                return half4(col,i.uv.x<_Cut ? 1 : a);
            }
            ENDHLSL
        }
    }
}
