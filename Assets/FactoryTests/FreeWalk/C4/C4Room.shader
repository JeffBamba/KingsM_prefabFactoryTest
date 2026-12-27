Shader "Kings/Factory/C4Room" {
Properties {
 [HideInInspector] _Project("Camera projection",Float)=0
 [HideInInspector] _Write("Depth write",Float)=0
 [HideInInspector] _Test("Depth test",Float)=8
 _MainTex("Sala",2D)="black"{}
 _Mask("Quinte, servizio e fondo boccale",2D)="black"{}
 _Clean("Fondo del brindisi",2D)="black"{}
 _Hud("Miniatura",2D)="black"{}
 _Tray("Cameriera",2D)="black"{}
 _Mug("Brindisi",2D)="black"{}
}
SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" }
 Pass {
 Cull Off ZWrite [_Write] ZTest [_Test] Blend SrcAlpha OneMinusSrcAlpha
 CGPROGRAM
 #pragma target 3.5
 #pragma vertex vert
 #pragma multi_compile_instancing
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Clean,_Mask,_Hud,_Tray,_Mug;
 float _Front,_Project,_Live,_Clay,_TrayFront,_Return;
 float4 _West,_East,_Haze;
 float4 _Clock,_Guests[30],_Wait,_MugAt,_Feet,_Fire,_UI;
 struct InputA {float4 vertex:POSITION;float2 uv:TEXCOORD0;float3 normal:NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
 struct VS {float4 pos:SV_POSITION;float3 ray:TEXCOORD0;float3 normal:TEXCOORD1;};
 VS vert(InputA v){
  UNITY_SETUP_INSTANCE_ID(v);
  VS o;o.pos=UnityObjectToClipPos(v.vertex);
  o.normal=UnityObjectToWorldNormal(v.normal);
  o.ray=float3(v.uv*float2(1920,1080),1);
  if(_Project>.5){
   // Perspective-correct projection from the locked B17 camera, even in Scene view.
   float3 p=mul(unity_ObjectToWorld,v.vertex).xyz-float3(0,1050.0/870.0,0);
   o.ray=float3(float2(960,540)*p.z+p.xy*float2(1,-1)*(870.0*1920.0/1182.0),p.z);
  }
  return o;
 }
 float2 UV(float2 p){return float2(p.x/1920,1-p.y/1080);}
 float pool(float2 d,float2 r){d/=r;float k=saturate(1-dot(d,d));return k*k;}
 float pulse(float t,float v){return smoothstep(v,v+.3,t)*(1-smoothstep(v+.64,v+.97,t));}
 // D adds cool light and moving haze to the warm A painting. The screen origin is top left.
 float hashD(float2 p){
  float3 q=frac(p.xyx*float3(.1031,.1030,.0973));
  q+=dot(q,q.yzx+33.33);
  return frac((q.x+q.y)*q.z);
 }
 float mistD(float2 p){
  float2 i=floor(p),u=frac(p);
  u=u*u*(3-2*u);
  return lerp(lerp(hashD(i),hashD(i+float2(1,0)),u.x),
              lerp(hashD(i+float2(0,1)),hashD(i+1),u.x),u.y);
 }
 float bandD(float y,float width){
  float a=saturate(1-y*y/(width*width));
  return a*a;
 }
 float3 atmosphereD(float3 baseColor,float2 p,float t){
  if(p.y<100 || p.y>665)return baseColor;
  float2 l=p-_West.xy;
  float2 r=float2(_East.x-p.x,p.y-_East.y);
  float yl=l.y-.435*l.x;
  float yr=r.y-.375*r.x;
  float s=1+max(l.x,0)*.00083;
  float left=(.51*bandD(yl+38,12*s)+.24*bandD(yl+18,5*s)+.69*bandD(yl,20*s)
            +.43*bandD(yl-24,6*s)+.22*bandD(yl+2,83*s))
            *smoothstep(-28,54,l.x)*(1-smoothstep(34,594,l.x))*_West.z;
  left*=1-.92*smoothstep(372,386,p.x)*(1-smoothstep(461,481,p.x))*(1-smoothstep(445,470,p.y));
  float right=(.36*bandD(yr+16,16)+.42*bandD(yr-16,24)+.19*bandD(yr-3,83))
              *smoothstep(0,84,r.x)*(1-smoothstep(70,623,r.x))*_East.z;
  right*=1-.83*smoothstep(1506,1528,p.x)*(1-smoothstep(1603,1620,p.x));
  float time=t*_Haze.y;
  float2 uv=(p+float2(-19,1.4)*time)/float2(124,48);
  float a=mistD(uv*float2(.67,.45)+float2(30,.16*time));
  float b=mistD(uv*float2(1.19,.77)+float2(3.1*a-.043*time,.95*a));
  float g=mistD(uv*float2(2.35,1.61)+float2(.33*b-.27*time,1.61*a+.24*time+1.3*b));
  float e=mistD(uv*float2(4.74,3.8)+float2(-.52*time+.83*b,1.08*g+1.3*b));
  float f=smoothstep(.14,.88,dot(float4(a,b,g,e),float4(.18,.42,.28,.12)));
  float cloud=.75*bandD(p.y-473-38*sin(.0037*p.x),140)
      +.48*pool(p-float2(1183,312),float2(660,211))
      +.51*pool(p-float2(325,296),float2(300,212));
  float gate=smoothstep(100,150,p.y)*(1-smoothstep(580,665,p.y));
  #if defined(UNITY_COLORSPACE_GAMMA)
   float3 lit=baseColor;
  #else
   float3 lit=LinearToGammaSpace(baseColor);
  #endif
  float shade=1-smoothstep(.28,.65,lit.r);
  float density=saturate(cloud*gate*shade*_Haze.x*(.021+.17*f*f));
  float cool=gate*shade*saturate(.6*cloud+.13)*saturate(_Haze.x);
  lit=lerp(lit,lit*float3(.74,.9,1.05)+float3(.005,.017,.043),cool);
  lit=lerp(lit,float3(.51,.605,.72),density);
  lit+=float3(.17,.32,.53)*(left+.4*right)*gate*(.55+.45*shade)*(.60+.48*f);
  #if defined(UNITY_COLORSPACE_GAMMA)
   return saturate(lit);
  #else
   return GammaToLinearSpace(saturate(lit));
  #endif
 }
 float4 server(float2 p){
  float2 st=(p-_Wait.xy+float2(74,148))/float2(128,160);
  if(_Wait.w<.5 || any(st<0) || any(st>=1))return 0;
  if(_Return>.5)st.x=1-st.x;
  st=(st+float2(fmod(_Wait.z,6),floor(_Wait.z/6)))/float2(6,4);
  float4 tray=tex2D(_Tray,float2(st.x,1-st.y));
  tray.a*=1-tex2D(_Mask,UV(p)).g;
  return tray;
 }
 float4 frag(VS i):SV_Target{
  float2 p=i.ray.xy/max(.0001,i.ray.z);
  if(_Project>.5){
   if(_Clay>.5 || any(p<0) || any(p>float2(1920,1080))){
    float l=.29+.5*max(0,dot(normalize(i.normal),normalize(float3(-.6,.9,-.55))));
    return float4(float3(.79,.71,.58)*l,1);
   }
   if(_Live<.5)return float4(tex2D(_MainTex,UV(p)).rgb,1);
  }
  float t=_Clock.x;
  if(_Front>.5){
   float mask=tex2D(_Mask,UV(p)).r;
   float3 c=tex2D(_MainTex,UV(p)).rgb;
   if(_TrayFront>.5){
    float4 a=server(p);float alpha=mask+a.a*(1-mask);
    c=(c*mask+a.rgb*a.a*(1-mask))/max(.0001,alpha);mask=alpha;
   }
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
  float3 masks=tex2D(_Mask,UV(p)).rgb;
  float3 c=tex2D(_MainTex,UV(samplePoint)).rgb;
  // Restore the wall behind the original moving arm before the toast.
  if(masks.b>0){
   // 224 x 224 detail patch, origin (1072,1220) in the 4K master.
   float2 patchUV=(samplePoint-float2(536,610))/112;
   patchUV.y=1-patchUV.y;
   c=lerp(c,tex2Dlod(_Clean,float4(patchUV,0,0)).rgb,masks.b);
  }
  c=atmosphereD(c,p,t);
  float flame=sin(t*7.5)*.11+sin(t*13)*.05+sin(t*25)*.052;
  c*=1+pool(p-_Fire.xy,float2(215,178))*_Fire.z*(.08+flame)*float3(1,.79,.51);
  c*=1+pool(p-float2(370,574),float2(149,194))*(.063*sin(t*4.68)+.047*cos(t*7.2));
  c*=1+pool(p-float2(971,265),float2(214,150))*(.065*sin(t*5.31)+.03*cos(t*10.67));
  float2 lampSize=float2(96,123);
  float lamp=pool(p-float2(420,366),lampSize)+pool(p-float2(1570,369),lampSize);
  c*=1+lamp*float3(1,.74,.36)*(.062*sin(t*3.65)+.03*sin(t*11.83)+.044*sin(t*8.15));
  float a=-.53+.238*(pulse(t,.83)+pulse(t,5.12)+pulse(t,9.17))+.016*sin(t*6);
  float2 d=p-_MugAt.xy;
  float2 q=(float2(cos(a)*d.x+sin(a)*d.y,cos(a)*d.y-sin(a)*d.x)+float2(54,72))/float2(72,96);
  if(_MugAt.z>0&&all(q>=0)&&all(q<1)){
   float4 mug=tex2D(_Mug,float2(q.x,1-q.y));c=lerp(c,mug.rgb,mug.a);
  }
  if(_TrayFront<.5){float4 tray=server(p);c=lerp(c,tray.rgb,tray.a);}
  float2 footDelta=(p-_Feet.xy)/max(_Feet.z,.001);
  c*=1-.63*pool(footDelta,float2(51,10))-.24*pool(footDelta-float2(14,3),float2(72,16));
  return float4(c,1);
 }
 ENDCG
 }
}
}
