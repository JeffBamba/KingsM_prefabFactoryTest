Shader "Kings/B06/Projection" {
Properties { _MainTex("Fondale",2D)="white"{} }
SubShader {
 Tags { "Queue"="Background" "RenderType"="Opaque" }
 Pass {
 Cull Off ZWrite Off ZTest Always
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.5
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float4 _Wave, _Gain;
 struct v2f {float4 pos:SV_POSITION; float3 ray:TEXCOORD0; float4 tint:COLOR;};
 v2f vert(float4 vertex:POSITION,float3 uv:TEXCOORD0,float4 tint:COLOR){
   v2f o;o.pos=UnityObjectToClipPos(vertex);o.ray=uv;o.tint=tint;return o;
 }
 float spot(float2 p,float2 centre,float2 size){
   float2 q=(p-centre)/size;return 1-smoothstep(.22,1,dot(q,q));
 }
 float2 wing(float2 p,float x,float y,float phase){
   float2 d=p-float2(x,y);
   float a=sin(_Wave.y*4.9+phase);
   float b=spot(d,0,float2(33,22))*_Gain.y;
   return float2(sin(_Wave.y*.56+phase)*4,cos(_Wave.y*1.27+phase)*2.1+a*min(abs(d.x)*.22,4.2))*b;
 }
 float4 frag(v2f i):SV_Target {
   float2 p=i.ray.xy/i.ray.z;
   float2 uv=p;
   float t=_Wave.x;
   float w=spot(p,float2(985,1045),float2(571,244))+spot(p,float2(672,1030),float2(262,203));
   w=min(1,w)*(1-smoothstep(1130,1260,p.y));
   w+= (1-smoothstep(220,500,p.y))*(1-smoothstep(1030,1380,p.x)+smoothstep(2580,2990,p.x));
   uv+=float2(2.4*sin(1.48*t+p.x*.004)+1.2*sin(2.91*t+p.y*.038),1.6*sin(1.93*t+p.x*.026))*w*_Gain.x;
   if(p.x>2460 && p.x<2735 && p.y>380 && p.y<530){
     uv+=wing(p,2505,491,0)+wing(p,2560,471,1.3)+wing(p,2605,445,3)
       +wing(p,2627,481,4)+wing(p,2650,459,1)+wing(p,2670,440,2)+wing(p,2697,410,3.8);
   }
   float market=spot(p,float2(2622,1082),float2(43,54));
   float shop=spot(p,float2(2854,1059),float2(40,36));
   uv+=_Gain.z*float2(market*1.5*sin(_Wave.z*1.2)+shop*1.7*sin(_Wave.z*.9),shop*1.4*cos(_Wave.z*1.56)+market*.8*sin(_Wave.z*2));
   float flag=spot(p,float2(3540,702),float2(108,150));
   uv.x+=flag*_Gain.w*2.7*sin(_Wave.w*2.5-p.y*.035)*smoothstep(509,749,p.y);
   return tex2D(_MainTex,float2(uv.x/3840,1-uv.y/2160))*i.tint;
 }
 ENDCG
 }
}
}
