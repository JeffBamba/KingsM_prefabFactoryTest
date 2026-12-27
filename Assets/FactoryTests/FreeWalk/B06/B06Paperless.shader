Shader "Kings/B06/Figures" {
Properties { _MainTex("Atlante",2D)="white"{} _Color("Tinta",Color)=(1,1,1,1) }
SubShader {
 Tags { "Queue"="Background+500" }
 Pass {
 Blend SrcAlpha OneMinusSrcAlpha Cull Off ZWrite Off ZTest Always
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex; float4 _Color,_Pose;
 struct v2f {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 v2f vert(float4 vertex:POSITION,float2 uv:TEXCOORD0,float2 pixel:TEXCOORD1){
   float2 d=0;
   if(_Pose.x==1){
     float head=(1-smoothstep(90,129,pixel.y))*(1-smoothstep(430,455,pixel.x));
     float hand=(1-smoothstep(338,391,pixel.x))*smoothstep(117,146,pixel.y)*(1-smoothstep(178,200,pixel.y));
     d.y=head*(_Pose.z*5+sin(_Pose.y*2)*1.25)-hand*(_Pose.z*9+sin(_Pose.y*2)*1.3);
     d.x=-head*_Pose.z*2.8-hand*_Pose.z*3;
   }
   if(_Pose.x>=3){
     float a=sin(_Pose.y*1.35+_Pose.x*2);
     d.x=1.6*a*(1-smoothstep(.18,.84,pixel.y))*_Pose.z;
     d.y=sin(_Pose.y*2+_Pose.x)*1.2*(1-smoothstep(.19,.85,pixel.y))*_Pose.z;
   }
   vertex.xy+=float2(d.x,-d.y)*.002;
   v2f o;o.pos=UnityObjectToClipPos(vertex);o.uv=uv;return o;
 }
 float4 frag(v2f i):SV_Target{
   if(_Pose.x==-1){float2 p=i.uv*2-1;return float4(.036,.015,.006,_Color.a*pow(saturate(1-dot(p,p)),2));}
   return tex2D(_MainTex,i.uv)*_Color;
 }
 ENDCG
 }
}
}
