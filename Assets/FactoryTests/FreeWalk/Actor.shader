Shader "Kings/Factory/Actor"
{
    Properties
    {
        _MainTex ("Costume", 2D) = "white" {}
        _Foot ("Ground and height", Vector) = (0,0,480,0)
        _LocalLight ("Colore sorgenti", Vector) = (1,1,1,1)
        _Key ("Direction, strength, ambient and edge", Vector) = (0,0,1,0)
        _Grade ("Temperature, contrast, projected pass", Vector) = (0,1,0,0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off ZWrite Off ZTest Always
            Blend One OneMinusSrcAlpha, One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_TexelSize;
                float4 _Key, _Foot, _Grade, _LocalLight;
            CBUFFER_END
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 local : TEXCOORD1;
                half4 color : COLOR;
            };
            Varyings Vert(float3 positionOS:POSITION,float2 uv:TEXCOORD0,half4 tint:COLOR)
            {
                Varyings o;
                o.positionCS=TransformObjectToHClip(positionOS);
                // Object-space geometry is projected in the full art gate, including
                // on ultrawide displays. Screen resolution never moves the highlights.
                float2 pixel=float2(1920,1080)+float2(positionOS.x,1050.0/870-positionOS.y)
                           * (870.0*3840/1182)/max(.001,positionOS.z);
                o.local=(pixel-_Foot.xy)/max(1.0,_Foot.z);
                o.uv=uv;
                o.color=tint;
                return o;
            }
            half4 Frag(Varyings i):SV_Target
            {
                if (_Grade.z>0.5)
                {
                    half alpha;
                    if (i.color.r<.5)
                    {
                        // Analytic foot contacts, independent of which atlas supplies the pose.
                        half2 p=i.uv*2-1;
                        half falloff=saturate(1-dot(p,p));
                        alpha=falloff*falloff;
                    }
                    else
                    {
                        float2 d=_MainTex_TexelSize.xy*1.1;
                        alpha=.4*SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).a;
                        alpha+=.15*SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv+d).a;
                        alpha+=.15*SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv-d).a;
                        alpha+=.15*SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv+float2(d.x,-d.y)).a;
                        alpha+=.15*SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv+float2(-d.x,d.y)).a;
                    }
                    alpha*=i.color.a;
                    return half4(half3(.019,.011,.008)*alpha,alpha);
                }
                half4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);
                half3 paint=c.rgb;
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    paint=LinearToSRGB(paint);
                #endif
                // Work on painted values, keeping the leather blacks and warm trim.
                half h=saturate(-i.local.y);
                half side=clamp(i.local.x*5,-1,1)*_Key.x;
                half light=_Key.y*(.46+.54*h);
                half3 tint=half3(1+_Grade.x,1-.42*_Grade.x,1-1.6*_Grade.x);
                // Match the muted crimson of the counter actor before adding local light.
                half grey=dot(paint,half3(.30,.58,.12));
                paint=lerp(paint,grey.xxx,.21)*half3(.94,.98,.98);
                half3 grade=saturate((paint-.31)*_Grade.y+.31);
                half3 lit=grade*(tint*(_Key.z+.085*side)+light*_LocalLight.rgb*half3(.36,.23,.115)*(.9+.52*side));
                // Sample towards the source so that only the facing outline catches the key.
                float2 tap=_MainTex_TexelSize.xy*float2(sign(_Key.x)*1.6,1.05);
                half edge=saturate(c.a-SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv+tap).a);
                lit+=edge*_Key.w*(.23+.77*abs(_Key.x))*half3(1,.64,.27)*(.36+.64*h);
                lit=saturate(lit);
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    lit=SRGBToLinear(lit);
                #endif
                half opacity=c.a*i.color.a;
                return half4(lit*opacity,opacity);
            }
            ENDHLSL
        }
    }
}
