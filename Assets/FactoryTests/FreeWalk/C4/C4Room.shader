Shader "Kings/Factory/C4Room" {
Properties {
 _MainTex("Sala",2D)="black"{}
 _Mask("Quinte",2D)="black"{}
 _Hud("Miniatura",2D)="black"{}
 _Tray("Cameriera",2D)="black"{}
 _Mug("Brindisi",2D)="black"{}
}
SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" }
 Pass {
 Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
 CGPROGRAM
 #pragma target 3.5
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Mask,_Hud,_Tray,_Mug;
 float _Front;
 float4 _Clock,_Guests[30],_Wait,_MugAt,_Feet,_Fire,_UI;
 struct VS {float4 pos:SV_POSITION;float2 xy:TEXCOORD0;};
 VS vert(float4 v:POSITION,float2 uv:TEXCOORD0){
  VS o;o.pos=UnityObjectToClipPos(v);o.xy=uv*float2(1920,1080);return o;
 }
 float2 UV(float2 p){return float2(p.x/1920,1-p.y/1080);}
 float pool(float2 d,float2 r){d/=r;float k=saturate(1-dot(d,d));return k*k;}
 float pulse(float t,float v){return smoothstep(v,v+.3,t)*(1-smoothstep(v+.64,v+.97,t));}
 float4 frag(VS i):SV_Target{
  float2 p=i.xy;
  float t=_Clock.x;
  if(_Front>.5){
   float mask=tex2D(_Mask,UV(p)).r;
   float3 c=tex2D(_MainTex,UV(p)).rgb;
   float2 h=p-_UI.xy;
   if(_UI.z>0&&h.x>=0&&h.x<1920&&h.y>=0&&h.y<1080&&(h.y<84||h.y>=986)){
    if(h.y>=986)h.y-=902;
    if(h.y<80&&h.x>=495&&h.x<595)h=float2(h.x-495+100*min(3,floor(t/4.5)),178+h.y);
    float4 a=tex2D(_Hud,float2(h.x/1920,1-h.y/258));
    float opacity=mask*(1-a.a)+a.a;
    return float4((a.rgb*a.a+c*mask*(1-a.a))/max(.0001,opacity),opacity);
   }
   return float4(c,mask);
  }
  float2 samplePoint=p;
  if(p.y>280&&p.y<940){
   [loop]for(int j=0;j<30;j++){
    float4 g=_Guests[j];
    float2 d=p-g.xy;
    float w=pool(d,float2(43,42)*max(.01,g.z));
    if(w>0){
     float f=t*_Clock.y*(.83+.037*(j%11))+g.w;
     float nod=pow(saturate(sin(f*1.6)),7);
     samplePoint-=w*_Clock.z*float2(1.65*sin(2.4*f)+1.4*nod,1.02*cos(2.5*f)+3.6*nod);
    }
   }
  }
  float3 c=tex2D(_MainTex,UV(samplePoint)).rgb;
  float flame=sin(t*7.5)*.11+sin(t*13)*.05+sin(t*25)*.052;
  c*=1+pool(p-_Fire.xy,float2(215,178))*_Fire.z*(.08+flame)*float3(1,.79,.51);
  c*=1+pool(p-float2(700,581),float2(149,194))*(.063*sin(t*4.68)+.047*cos(t*7.2));
  c*=1+pool(p-float2(947,232),float2(214,150))*(.065*sin(t*5.31)+.03*cos(t*10.67));
  float a=-.53+.238*(pulse(t,.83)+pulse(t,5.12)+pulse(t,9.17))+.016*sin(t*6);
  float2 d=p-_MugAt.xy;
  float2 q=(float2(cos(a)*d.x+sin(a)*d.y,cos(a)*d.y-sin(a)*d.x)+float2(54,72))/float2(72,96);
  if(_MugAt.z>0&&all(q>=0)&&all(q<1)){
   float4 mug=tex2D(_Mug,float2(q.x,1-q.y));c=lerp(c,mug.rgb,mug.a);
  }
  q=(p-_Wait.xy+float2(74,148))/float2(128,160);
  if(_Wait.w>0&&all(q>=0)&&all(q<1)){
   q=(q+float2(fmod(_Wait.z,6),floor(_Wait.z/6)))/float2(6,4);
   float4 tray=tex2D(_Tray,float2(q.x,1-q.y));c=lerp(c,tray.rgb,tray.a);
  }
  float2 footDelta=(p-_Feet.xy)/max(_Feet.z,.001);
  c*=1-.63*pool(footDelta,float2(51,10))-.24*pool(footDelta-float2(14,3),float2(72,16));
  return float4(c,1);
 }
 ENDCG
 }
}
}
