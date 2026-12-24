Shader "Kings/B17/Interfaccia"
{
    Properties
    {
        [PerRendererData] _MainTex ("Master", 2D) = "white" {}
        _Cutout ("Sagome", 2D) = "black" {}
        _Dialogue ("Dialogo", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Pass
        {
            ZWrite Off ZTest Always Cull Off Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _Cutout;
            float _Dialogue;
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings Vert(float4 vertex : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(vertex);
                o.uv = uv;
                return o;
            }
            fixed4 Frag(Varyings i) : SV_Target
            {
                fixed alpha = tex2D(_Cutout, i.uv).r;
                float y = (1-i.uv.y)*471;
                float split = (i.uv.x < 0.33) ? 422 : 417;
                if (y > 250 && y < split) alpha *= _Dialogue;
                return fixed4(tex2D(_MainTex, i.uv).rgb, alpha);
            }
            ENDCG
        }
    }
}
