Shader "Kings/B05/Facciata"
{
    Properties
    {
        _MainTex ("Ovest", 2D) = "black" {}
        _Right ("Est", 2D) = "black" {}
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
            #pragma multi_compile_local _ B05_FIXED_CAMERA
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_Right); SAMPLER(sampler_Right);
            struct Varyings { float4 positionCS : SV_POSITION; float3 ray : TEXCOORD0; };
            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(positionOS);
                o.ray = positionOS;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float2 scale = (870.0/1182.0)*float2(1,16.0/9.0);
                float2 uv = 0.5 + scale*i.ray.xy/max(i.ray.z,0.001);
                #if !defined(B05_FIXED_CAMERA)
                float dx = TransformWorldToObject(GetCameraPositionWS()).x*scale.x/max(i.ray.z,0.001);
                float screenX = uv.x-dx;
                uv.x = screenX+dx*saturate(min(screenX,1.0-screenX)*(1182.0/54.0));
                #endif
                float px=uv.x*3840.0;
                // Four original pixels beyond either side of the join, two in the HD export.
                if (px<1920.0) return half4(SAMPLE_TEXTURE2D_LOD(_MainTex,sampler_MainTex,float2(px/1924.0,uv.y),0).rgb,1);
                return half4(SAMPLE_TEXTURE2D_LOD(_Right,sampler_Right,float2((px-1916.0)/1924.0,uv.y),0).rgb,1);
            }
            ENDHLSL
        }
    }
}
