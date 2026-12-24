Shader "Kings/B17/Proiettore"
{
    Properties { _MainTex ("Sala con zone ricostruite", 2D) = "black" {} }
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
            #pragma multi_compile_local _ B17_FIXED_CAMERA
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            struct Varyings { float4 positionCS : SV_POSITION; float3 ray : TEXCOORD0; };
            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(positionOS);
                // Position relative to the locked projector, never the moving eye.
                o.ray = positionOS - float3(0, 1050.0/870.0, 0);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float2 scale = (870.0/1182.0) * float2(1, 16.0/9.0);
                float2 uv = 0.5 + scale * i.ray.xy / max(i.ray.z,0.001);
                #if !defined(B17_FIXED_CAMERA)
                // Damp only horizontal travel at the outer 54 pixels of the guide gate.
                float dx = TransformWorldToObject(GetCameraPositionWS()).x * scale.x / max(i.ray.z,0.001);
                float screenX = uv.x - dx;
                uv.x = screenX + dx * saturate(min(screenX, 1.0-screenX) * (1182.0/54.0));
                #endif
                return half4(SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, saturate(uv)).rgb, 1);
            }
            ENDHLSL
        }
    }
}
