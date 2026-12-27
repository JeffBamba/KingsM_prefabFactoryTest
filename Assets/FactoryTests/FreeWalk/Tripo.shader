Shader "Kings/Factory/Mercante Tripo"
{
    Properties
    {
        _MainTex ("Colore Tripo", 2D) = "white" {}
        [Normal] _NormalMap ("Normali Tripo", 2D) = "bump" {}
        _Foot ("Ground and height", Vector) = (0,0,480,0)
        _LocalLight ("Colore sorgenti", Vector) = (1,1,1,1)
        _Key ("Direction, strength, ambient and edge", Vector) = (0,0,1,0)
        _Grade ("Temperature and contrast", Vector) = (0,1,0,0)
        _Depth ("Art gate depth", Float) = 1.65
    }
    SubShader
    {
        // The surroundings are ordered transparent paintings. Keep A2 in their
        // sorting band, with real internal depth for sleeves, face and coat.
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Back ZWrite On ZTest LEqual Blend Off
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Packing.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_NormalMap); SAMPLER(sampler_NormalMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _Key, _Foot, _Grade, _LocalLight;
                float _Depth;
            CBUFFER_END
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                half4 tangentWS : TEXCOORD2;
                half height : TEXCOORD3;
            };
            Varyings Vert(float3 positionOS:POSITION,float2 uv:TEXCOORD0,
                          float3 normalOS:NORMAL,float4 tangentOS:TANGENT)
            {
                Varyings o;
                float3 view=TransformWorldToView(TransformObjectToWorld(positionOS));
                // Parallel projection about the actor, even at the edges of the
                // wide stage. The profile already accounts for depth and scale.
                float y=1080-view.y*(870.0*3840/1182)/_Depth;
                o.height=saturate((_Foot.y-y)/max(_Foot.z,1.0));
                view.xy*=-view.z/_Depth;
                o.positionCS=mul(UNITY_MATRIX_P,float4(view,1));
                o.uv=uv;
                o.normalWS=TransformObjectToWorldNormal(normalOS);
                o.tangentWS=half4(TransformObjectToWorldDir(tangentOS.xyz),tangentOS.w*GetOddNegativeScale());
                return o;
            }
            half4 Frag(Varyings i):SV_Target
            {
                half3 n=normalize(i.normalWS);
                half3 t=i.tangentWS.xyz;
                half3 b=cross(n,t)*i.tangentWS.w;
                half3 detail=UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalMap,sampler_NormalMap,i.uv),.46);
                n=normalize(n*detail.z+t*detail.x+b*detail.y);
                half3 paint=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).rgb;
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    paint=LinearToSRGB(paint);
                #endif
                // Il rosso del 03 riceve la stessa luce della scena. Più ombra verso gli stivali.
                paint=lerp(paint,dot(paint,half3(.299,.587,.114)).xxx,.19)*(.77+.12*smoothstep(0,.66,i.height));
                half3 key=normalize(half3(_Key.x*1.6,.69,-.61));
                half lit=smoothstep(-.36,.93,dot(n,key));
                half3 tint=half3(1+_Grade.x,1-.42*_Grade.x,1-1.6*_Grade.x);
                half lamp=_Key.y*(.38+.62*i.height)*(.25+.75*lit);
                half rim=pow(saturate(1-abs(n.z)),3)*lit*_Key.w;
                half3 albedo=saturate((paint-.31)*_Grade.y+.31);
                half3 c=albedo*(tint*(_Key.z*(.81+.32*lit)) + lamp*_LocalLight.rgb*half3(.52,.35,.19));
                c+=rim*half3(.41,.25,.12)*(.28+.72*i.height);
                c=saturate(c);
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    c=SRGBToLinear(c);
                #endif
                return half4(c,1);
            }
            ENDHLSL
        }
    }
}
