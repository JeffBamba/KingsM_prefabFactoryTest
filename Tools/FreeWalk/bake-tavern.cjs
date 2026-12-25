// Technical cutout rig, from the transparent, painted eight-view sheet.
// All pivots below use the original 418 x 470 cells. No runtime readback.
const sharp=require('sharp'),fs=require('node:fs'),path=require('node:path');
const root=path.resolve(__dirname,'../..'),dst=path.join(root,'Assets/FactoryTests/FreeWalk');
const W=418,H=470,raw={width:W,height:H,channels:4};
const pieces=[];
function arm(x,y,r,points){return {x,y,r,p:points.split(' ').map(s=>s.split(',').map(Number))}}
// center, top, sole, hem center, leg split, ankle centers and hands in screen order.
const views=[
 ['E',209,12,457,324,0,202,202,
  arm(203,138,.12,'178,146 184,128 196,118 210,118 222,125 225,142 221,182 224,200 231,230 241,256 239,277 217,280 210,271 206,241 196,225 181,195')],
 ['SE',206,13,457,321,201,158,231,
  arm(152,134,-.24,'109,100 142,114 157,121 165,138 159,170 137,209 118,283 70,280 74,157'),
  arm(244,133,.25,'260,103 250,112 246,142 247,182 280,222 300,290 349,273 342,155')],
 ['S',208,12,457,321,208,166,251,
  arm(161,136,-.26,'124,91 146,109 162,137 163,170 138,204 116,284 64,283 73,156'),
  arm(255,136,.26,'292,91 270,109 254,137 253,170 278,204 300,284 352,283 343,156')],
 ['SW',212,13,457,321,211,182,258,
  arm(163,134,-.25,'145,106 164,125 168,178 135,221 116,280 77,282 65,160'),
  arm(263,134,.24,'293,106 270,112 260,121 253,135 251,156 258,176 286,203 301,290 344,282 345,163')],
 ['W',210,14,462,326,0,220,220,
  arm(211,138,-.12,'234,150 230,130 217,117 205,117 194,126 191,147 192,173 190,199 182,229 173,255 174,279 193,280 201,275 207,245 216,229 232,183')],
 ['NW',211,14,462,326,215,179,255,
  arm(169,137,-.22,'132,98 163,113 179,123 186,140 181,176 147,205 112,286 66,280 78,159'),
  arm(259,135,.20,'289,106 271,116 259,142 257,178 279,217 295,285 353,284 342,160')],
 ['N',208,14,462,326,209,164,252,
  arm(160,136,-.26,'118,95 147,112 160,139 161,174 136,218 114,290 61,285 72,157'),
  arm(257,136,.26,'300,95 271,112 258,139 257,174 282,218 304,290 357,285 346,157')],
 ['NE',208,14,462,326,203,164,242,
  arm(155,132,-.22,'135,106 149,116 159,140 167,177 136,207 123,285 71,283 75,164'),
  arm(257,135,.24,'289,104 261,114 248,125 241,143 247,174 280,215 305,285 355,286 344,161')]
];
function inside(x,y,poly){
 let hit=false;
 for(let i=0,j=poly.length-1;i<poly.length;j=i++){
  const [a,b]=poly[i],[c,d]=poly[j];
  if((b>y)!=(d>y) && x<(c-a)*(y-b)/(d-b)+a)hit=!hit;
 }
 return hit;
}
function part(pixels,cx,sole,unit,shade=1){
 // Remove detached alpha specks around the cell edge, keep the full connected part.
 const seen=new Uint8Array(W*H),q=new Int32Array(W*H);
 let max=0,first;
 for(let i=0;i<seen.length;i++){
  if(seen[i]||pixels[4*i+3]<38)continue;
  let end=1;seen[i]=1;q[0]=i;
  for(let n=0;n<end;n++){
   const k=q[n];
   for(const j of [k-1,k+1,k-W,k+W])if(!seen[j]&&pixels[4*j+3]>=38){seen[j]=1;q[end++]=j}
  }
  if(end>max){first=q.slice(0,end);max=end}
 }
 if(max<1800)throw Error('Missing part');
 let l=W,r=0,t=H,b=0;
 const keep=new Uint8Array(W*H);
 for(const i of first){
  let x=i%W,y=i/W|0;l=Math.min(l,x);r=Math.max(r,x);t=Math.min(t,y);b=Math.max(b,y);
  for(const k of [i,i-1,i+1,i-W,i+W])keep[k]=1;
 }
 for(let i=0;i<keep.length;i++){
  if(!keep[i])pixels[i*4+3]=0;
  if(shade!==1)for(let k=0;k<3;k++)pixels[i*4+k]*=shade;
 }
 l-=2;r+=3;t-=2;b+=3;
 if(l<0||t<0||b>H||r>W)throw Error('Cell overflow');
 const p={pixels,l,t,r,b,w:r-l,h:b-t,cx,sole,unit};
 pieces.push(p);return p;
}
async function split([name,cx,top,sole,hem,splitX,ankleL,ankleR,left,right],index){
 const image=await sharp(path.join(root,'SourceArt/FreeWalk/MercanteB17.png'))
  .extract({left:index%4*W,top:index<4?0:471,width:W,height:H}).ensureAlpha().raw().toBuffer();
 const unit=335/(sole-top),side=!splitX;
 const alloc=()=>Buffer.alloc(image.length);
 const body=alloc(),arms=[alloc(),alloc()],legs=[alloc(),alloc()];
 function copy(dest,p,from=p){dest.writeUInt32LE(image.readUInt32LE(from),p)}
 for(let y=0;y<hem;y++)for(let x=0;x<W;x++){
  const p=(y*W+x)*4;
  if(!image[p+3])continue;
  const i=y>100 && inside(x,y,left.p)?0:right && y>100 && inside(x,y,right.p)?1:-1;
  if(i<0){
   if(!side && y>179 && y<210 && Math.abs(x-cx)>50)continue;
   if(!side && y>209 && y<238 && Math.abs(x-cx)>77)continue;
   copy(body,p);continue;
  }
  copy(arms[i],p);
  if(!side){
   if(y<168 && Math.abs(x-cx)<49)copy(body,p);
   continue;
  }
  // Patch hidden pleats behind the swinging sleeve with the same garment.
  if(y<182)copy(body,p);
  else if(y>=187&&y<=201)copy(body,p,(y*W+(index?171:236)+x%6)*4);
  else copy(body,p,((284+(y%15))*W+x)*4);
 }
 for(let x=0;x<W;x++){
  const i=side?0:Number(x>=splitX);
  const edge=hem-Math.floor(Math.pow(Math.abs(x-cx)/67,2)*4);
  for(let y=Math.max(hem-9,edge);y<hem;y++)body[(y*W+x)*4+3]=0;
  for(let y=hem-45;y<H;y++){
   let src=y;
   if(y<edge+3)src=hem+4+(hem+6-y)%10;
   if(y<hem+7&&image[((hem+7)*W+x)*4+3]<65)continue;
   copy(legs[i],4*(W*y+x),4*(W*src+x));
  }
 }
 const X=x=>135+(x-cx)*unit,Y=y=>343+(y-sole)*unit;
 const piece=(p,m)=>part(p,cx,sole,unit,m);
 const foot=(p,x,m)=>({piece:piece(p,m),x:X(x),y:343,r:0});
 const hand=(p,a,m)=>({piece:piece(p,m),x:X(a.x),y:Y(a.y),r:a.r});
 const joints=[[foot(legs[0],ankleL),hand(arms[0],left)],
  side?[foot(Buffer.from(legs[0]),ankleR,.7),hand(Buffer.from(arms[0]),left,.75)]:
       [foot(legs[1],ankleR),hand(arms[1],right)]];
 if([3,4,6,7].includes(index))joints.reverse();
 return {cx:135,torso:piece(body),joints};
}
(async()=>{
 const cuts=[];
 for(let i=0;i<views.length;i++)cuts.push(await split(views[i],i));
 const width=1536,images=[];
 let x=0,y=0,line=0;
 for(const p of pieces.sort((a,b)=>b.h-a.h)){
  if(x+p.w+6>width){y+=line;line=x=0}
  p.x=x+3;p.y=y+3;
  x+=p.w+6;line=Math.max(line,p.h+6);
  const buffer=await sharp(p.pixels,{raw}).extract({top:p.t,left:p.l,width:p.r-p.l,height:p.b-p.t})
   // Low pass before bilinear sampling at game scale. Retain the source art intact.
   .blur(.86).png().toBuffer();
  images.push({input:buffer,top:p.y,left:p.x});
 }
 const height=768;
 if(y+line>height)throw Error('Atlas overflow '+(y+line));
 // New cutouts occupy the empty lower right corner. Do not shift the eight skins.
 const source=path.join(root,'SourceArt/FreeWalk/Sguardi.png')
 const extras=[
  [56,40,312,348],[459,46,345,342],[892,39,302,351],
  [48,446,334,352],[457,448,314,349],[870,441,339,357],
  [70,870,296,354],[448,982,354,128],[964,841,161,371]
 ]
 for(let i=0;i<extras.length;i++){
  const [left,top,w,h]=extras[i],a=i<6
  const x=a?966+i*94:[966,1066,1204][i-6],y=a?520:624
  const tw=a?88:[92,128,56][i-6],th=a?96:[110,46,128][i-6]
  if(pieces.some(p=>p.x+p.w+2>x && p.y+p.h+2>y))throw Error('pose overlaps skin')
  let patch=sharp(source).extract({left,top,width:w,height:h}).resize(tw,th,{fit:'fill'})
  if(a)patch=patch.modulate({brightness:.81,saturation:.85})
  images.push({input:await patch.png().toBuffer(),left:x,top:y})
 }
 const png=await sharp({create:{width,height,channels:4,background:'#00000000'}})
  .composite(images).png({compressionLevel:9}).toFile(path.join(dst,'A2_Taverna.png'));
 const rect=p=>[p.x,p.y,p.w,p.h,135+(p.l-p.cx)*p.unit,343+(p.t-p.sole)*p.unit,135+(p.r-p.cx)*p.unit,343+(p.b-p.sole)*p.unit].map(n=>+n.toFixed(4)+'f').join(',');
 const limb=p=>'new Cut('+rect(p.piece)+','+[p.x,p.y,p.r].map(n=>+n.toFixed(4)+'f').join(',')+',page:TavernHeight)';
 const data=cuts.map(({cx,torso,joints},i)=>'            // '+views[i][0]+'\n            new Skin('+cx+',new Cut('+rect(torso)+',page:TavernHeight),\n                '+joints.flat().map(limb).join(',\n                ')+'),').join('\n');
 fs.writeFileSync(path.join(dst,'Rig/A2TavernAtlas.cs'),`// Generated by Tools/FreeWalk/bake-tavern.cjs. Do not edit by hand.
namespace Kings.B17
{
    internal static partial class A2Atlas
    {
        public const int TavernHeight=${height};
        public static readonly Skin[] Tavern={
${data}
        };
    }
}
`);
 console.log('A2',width,height,png.size);
})().catch(err=>{console.error(err);process.exitCode=1});
