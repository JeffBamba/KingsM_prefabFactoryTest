Shader "Kings/B06/Mercante" {
Properties { _MainTex("Abito",2D)="white"{} _Color("Luce",Color)=(1,1,1,1) }
SubShader { Tags { "Queue"="Geometry" }
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;float4 _Color;float3 _Sun;
 struct v2f {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 n:TEXCOORD1;};
 v2f vert(float4 vertex:POSITION,float2 uv:TEXCOORD0,float3 n:NORMAL){
 v2f o;o.pos=UnityObjectToClipPos(vertex);o.uv=uv;o.n=UnityObjectToWorldNormal(n);return o;
 }
 float4 frag(v2f i):SV_Target{
 float3 n=normalize(i.n);float3 c=tex2D(_MainTex,i.uv).rgb;
 float l=saturate(dot(n,_Sun));float edge=pow(1-saturate(-n.z),3);
 return float4(c*(_Color.rgb*(.62+.23*n.y)+float3(1,.79,.51)*l*.69)+edge*l*float3(.12,.068,.015),1);
 }
 ENDCG
 }
}
}
