Shader "Kings/Factory/C4Coat" {
Properties { _MainTex("Abito",2D)="white"{} _Color("Tinta",Color)=(1,1,1,1) }
SubShader {
 Tags {"Queue"="Geometry"}
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float _Warm;
 struct VS {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 n:TEXCOORD1;};
 VS vert(float4 v:POSITION,float2 uv:TEXCOORD0,float3 n:NORMAL){
  VS o;o.pos=UnityObjectToClipPos(v);o.uv=uv;o.n=UnityObjectToWorldNormal(n);return o;
 }
 float4 frag(VS i):SV_Target{
  float3 n=normalize(i.n);
  float3 c=tex2D(_MainTex,i.uv).rgb;
  float lit=smoothstep(-.36,.93,dot(n,normalize(float3(.45,.69,-.61))));
  float edge=pow(saturate(1-abs(n.z)),3)*lit;
  #ifndef UNITY_COLORSPACE_GAMMA
  c=LinearToGammaSpace(c);
  #endif
  float grey=dot(c,float3(.299,.587,.114));c=lerp(c,float3(grey,grey,grey),.19);
  c=saturate(c*.91-.03)*(float3(.81,.75,.68)*(.79+.37*lit)+_Warm*float3(.32,.23,.14)*lit);
  c+=edge*(.17+.28*_Warm)*float3(.41,.25,.12);
  #ifndef UNITY_COLORSPACE_GAMMA
  c=GammaToLinearSpace(c);
  #endif
  return float4(c,1);
 }
 ENDCG
 }
}
}
