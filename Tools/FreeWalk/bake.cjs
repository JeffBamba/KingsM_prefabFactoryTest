// Offline only. node Tools/FreeWalk/bake.cjs with sharp 0.35.6.
// Calibrations are in the 270 x 350 blueprint gate, +X right, +Y down.
// Initials: E SE S SW W NW N NE. Both sides come from the original sheets.
const fs=require('node:fs'),path=require('node:path'),sharp=require('sharp');
const root=path.resolve(__dirname,'../..');
const dst=path.join(root,'Assets/FactoryTests/FreeWalk');
fs.mkdirSync(path.join(root,'Temp'),{recursive:true});
const input=path.join(root,'SourceArt/FreeWalk');
const W=540,H=700,raw={width:W,height:H,channels:4};
const pieces=[];
const L=(x,y,r,p)=>({x,y,r,polygon:p.split(' ').map(row=>row.split(',').map(Number))});
// Shoulder pivots, hanging angles and sleeve cuts. Leg entries give ankle x and sole y.
// Left/right here are in screen space, before conversion to anatomical left and right.
const views=[
 ['Principali_2',133,0,[123,343],[123,343],
  L(132,92,.125,'116,100 120,86 128,81 137,81 145,85 147,110 145,125 150,150 153,164 159,180 158,191 152,192 148,195 141,192 137,187 134,166 129,162 121,140 116,119')],
 ['TreQuarti_1',133,129,[102,343],[149,338],
  L(103,94,-.257,'73,74 99,82 109,86 114,100 110,114 92,144 85,180 74,204 40,201 45,120'),
  L(160,98,.238,'178,76 164,89 160,111 160,134 182,158 188,196 222,201 217,112')],
 ['Principali_1',135,135,[106,343],[163,343],
  L(96,94,-.273,'76,74 90,82 101,89 102,112 85,138 69,179 60,202 22,199 25,116'),
  L(174,94,.273,'194,74 180,82 169,89 168,112 185,138 201,179 210,202 248,199 245,116')],
 ['TreQuarti_4',134,133,[112,338],[160,343],
  L(105,100,-.257,'96,75 102,90 106,111 106,133 90,153 79,202 40,192 65,105'),
  L(158,93,.267,'184,74 166,81 154,82 149,89 150,108 157,124 181,158 186,201 223,201 215,115')],
 ['Principali_4',136,0,[145,343],[145,343],
  L(136,92,-.125,'151,98 147,86 140,81 131,81 123,85 123,110 124,124 120,145 117,153 116,159 110,172 109,186 111,190 116,192 124,194 129,193 132,189 134,179 136,165 140,164 143,151 151,122')],
 ['TreQuarti_3',140,145,[123,343],[172,338],
  L(115,93,-.218,'90,77 110,81 120,83 127,90 128,106 118,124 108,145 89,174 86,201 49,198 53,110'),
  L(172,97,.206,'184,77 175,87 169,106 169,125 178,145 189,164 194,202 222,200 213,116')],
 ['Principali_3',135,135,[107,343],[163,343],
  L(96,94,-.273,'76,74 90,82 101,89 103,114 85,138 69,179 60,202 22,199 25,116'),
  L(174,94,.273,'194,74 180,82 169,89 169,114 185,138 201,179 210,202 248,199 245,116')],
 ['TreQuarti_2',134,130,[102,338],[148,343],
  L(106,98,-.21,'96,75 103,87 109,100 110,124 98,149 86,169 76,201 47,197 59,117'),
  L(157,93,.26,'178,70 167,81 159,81 148,87 144,96 145,111 153,129 175,154 184,205 213,198 208,114')]
];
function inside(x,y,poly){
 let hit=false;
 for(let i=0,j=poly.length-1;i<poly.length;j=i++){
  const [a,b]=poly[i],[c,d]=poly[j];
  if((b>y)!=(d>y) && x<(c-a)*(y-b)/(d-b)+a) hit=!hit;
 }
 return hit;
}
// Keep the connected silhouette, discarding isolated hem and paper pixels.
function clean(pixels){
 const seen=new Uint8Array(W*H),queue=new Int32Array(W*H);
 for(let i=0;i<seen.length;i++){
  if(seen[i] || !pixels[i*4+3])continue;
  let end=1;seen[i]=1;queue[0]=i;
  for(let n=0;n<end;n++){
   const k=queue[n];
   for(const j of [k-1,k+1,k-W,k+W])if(!seen[j] && pixels[j*4+3]){seen[j]=1;queue[end++]=j}
  }
  if(end<680)for(let k=0;k<end;k++)pixels[queue[k]*4+3]=0;
 }
}
function part(pixels,shade=1){
 clean(pixels);
 let t=H,l=W,r=0,b=0;
 for(let y=0;y<H;y++) for(let x=0;x<W;x++){
  const p=(y*W+x)*4;
  if(!pixels[p+3])continue;
  l=Math.min(l,x);r=Math.max(r,x);t=Math.min(t,y);b=Math.max(b,y);
  if(shade!==1) for(let j=0;j<3;j++)pixels[p+j]*=shade;
 }
 l-=3;t-=3;r+=4;b+=4;
 if(l<0||t<0||r>=W||b>=H||l>=r) throw Error('Bad crop '+[l,t,r,b]);
 const w=Math.ceil((r-l)*.8),h=Math.ceil((b-t)*.8);
 const piece={pixels,l,t,r,b,w,h};
 pieces.push(piece);return piece;
}
async function split([name,cx,divide,left,right,armL,armR],index){
 const side=!divide;
 const image=await sharp(path.join(input,name+'.png')).resize(W,H,{fit:'contain',background:'#fff'}).ensureAlpha().raw().toBuffer();
 const back=side ? await sharp(path.join(input,'Principali_3.png')).resize(W,H,{fit:'contain',background:'#fff'}).ensureAlpha().raw().toBuffer() : null;
 const alloc=()=>Buffer.alloc(image.length);
 const body=alloc(),arms=[alloc(),alloc()],legs=[alloc(),alloc()];
 // Remove the white paper, including negative space inside the feather.
 for(let p=0;p<image.length;p+=4){
  const a=Math.max(0,Math.min(1,(246-Math.min(image[p],image[p+1],image[p+2]))/67));
  image[p+3]=Math.round(255*a);
  if(a && a<1) for(let i=0;i<3;i++) image[p+i]=Math.max(0,255+(image[p+i]-255)/a);
 }
 // Remove residual white matte at the contour. Keep interior highlights intact.
 const orig=Buffer.from(image);
 for(let y=2;y<H-2;y++)for(let x=2;x<W-2;x++){
  const p=4*(y*W+x);
  if(!orig[p+3])continue;
  let min=255,max=0,best=p;
  for(let dy=-2;dy<=2;dy++)for(let dx=-2;dx<=2;dx++){
   const k=p+4*(dy*W+dx);
   min=Math.min(min,orig[k+3]);
   if(orig[k+3]>max || (orig[k+3]===max && orig[k]<orig[best])){max=orig[k+3];best=k}
  }
  if(min>48 || max<250)continue;
  const amount=Math.max(0,Math.min(1,(orig[p+2]-orig[best+2])/78));
  for(let j=0;j<3;j++)image[p+j]=orig[p+j]*(1-amount)+orig[best+j]*amount;
 }
 function copy(dst,p,from=p){dst.writeUInt32LE(image.readUInt32LE(from),p)}
 for(let y=0;y<490;y++) for(let x=0;x<W;x++){
  const p=4*(y*W+x),u=(x+.5)/2,v=(y+.5)/2;
  if(!image[p+3])continue;
  const a=v>72 && inside(u,v,armL.polygon)?0:armR && v>72 && inside(u,v,armR.polygon)?1:-1;
  if(a<0){
   if(!side && v>89 && v<115 && Math.abs(u-cx)>39)continue;
   if(!side && v>115 && v<159 && Math.abs(u-cx)>34+(v-115)*.26)continue;
   copy(body,p);continue;
  }
  copy(arms[a],p);
  // Fill the cloth behind a rotating sleeve from neighbouring fabric on this same row.
  const half=side?(v<132?22:23+(v-132)*.18):(v<129?29:30+(v-129)*.19);
  if(v<80 || Math.abs(u-cx)>half)continue;
  if(!side && (v<114 || Math.abs(u-cx)>half-2)){
   if(v<115)copy(body,p);
   continue;
  }
  if(side){
   // The profile hand hides fabric, belt and (west only) part of the bag.
   // Source the belt from the back and the folds from below the cuff.
   let k=p,source=image;
   if(v<132) {
    source=back;k=4*(W*y+Math.round(250+(u-cx)*1.25));
   }else if(v<146){
    source=back;k=4*(W*y+Math.round(269+(u-cx)*1.95));
   }else if(index===4 && v>154 && u>122 && v>154+Math.max(0,128-u)*1.35){
    k=4*(W*y+Math.round(330-(u-122)*1.13));
   }else{
    k=4*(W*(400+Math.round((197-v)*1.03))+x);
   }
   for(let j=0;j<3;j++)body[p+j]=source[k+j]*.88;
   body[p+3]=255;
   continue;
  }
  let sl=0,sr=0;
  for(let k=1;k<122;k++){
   if(!sl && image[p-4*k+3]>245 && !inside(u-k*.5,v,(a?armR:armL).polygon))sl=p-4*k;
   if(!sr && image[p+4*k+3]>245 && !inside(u+k*.5,v,(a?armR:armL).polygon))sr=p+4*k;
   if(sl&&sr)break;
  }
  if(!sl&&!sr){copy(body,p);continue}
  const blend=sl&&sr?(p-sl)/(sr-sl):sr?1:0;
  for(let j=0;j<3;j++)body[p+j]=Math.min(255,(image[sl+j]*(1-blend)+image[sr+j]*blend)*(.87+.09*Math.sin(u*.63)));
  body[p+3]=255;
 }
 // Cut under the gold hem. Continue leather under the tunic for the bent knee.
 for(let x=0;x<W;x++){
  const i=side?0:Number(x>=divide*2);
  let edge=476;
  for(let y=469;y<=482;y++){
   const p=(y*W+x)*4;
   if(image[p+3]>80 && image[p]>image[p+1]*1.56)edge=Math.min(y+1,478);
  }
  if(image[4*(W*488+x)+3]<10){
   // No leg under this part of the hem.
   for(let y=478;y<490;y++)body[4*(y*W+x)+3]=0;
   // Columns outside the thigh can still contain the shin, heel or toe.
   for(let y=485;y<H;y++)copy(legs[i],4*(y*W+x));
   continue;
  }
  for(let y=edge;y<H;y++){
   const p=(y*W+x)*4;
   body[p+3]=0;copy(legs[i],p);
  }
  for(let y=edge-1;y>=419;y--){
   const p=(y*W+x)*4;
   copy(legs[i],p,4*(W*(edge+2+(edge-y)%11)+x));
  }
 }
 const torso=part(body);
 // Near arm and leg in profile occlude their counterpart in the source.
 const foot=(data,[x,y],shade)=>({piece:part(data,shade),x,y,r:0});
 const hand=(data,{x,y,r},shade)=>({piece:part(data,shade),x,y,r});
 const joints=[[foot(legs[0],left),hand(arms[0],armL)],
  side?[foot(Buffer.from(legs[0]),right,.69),hand(Buffer.from(arms[0]),armL,.72)]:
       [foot(legs[1],right),hand(arms[1],armR)]];
 if([3,4,6,7].includes(index))joints.reverse();
 // First pair is nearest (or anatomical right when facing front/back).
 return {cx,torso,joints};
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
   .resize(p.w,p.h,{fit:'fill'}).png().toBuffer();
  images.push({input:buffer,top:p.y,left:p.x});
 }
 const height=Math.ceil((y+line+48)/4)*4;
 const shadow=Buffer.alloc(192*40*4);
 for(let v=0;v<40;v++)for(let u=0;u<192;u++){
  const k=4*(v*192+u);
  shadow[k]=26;shadow[k+1]=15;shadow[k+2]=8;
  shadow[k+3]=Math.round(204*Math.max(0,1-((u-95.5)/95)**2-((v-19.5)/19)**2)**2);
 }
 images.push({input:shadow,raw:{width:192,height:40,channels:4},left:4,top:height-44});
 const png=await sharp({create:{width,height,channels:4,background:'#00000000'}})
  .composite(images).png({compressionLevel:9}).toFile(path.join(root,'Temp/A2.png'));
 const rect=p=>[p.x,p.y,p.w,p.h,p.l/2,p.t/2,p.r/2,p.b/2].map(n=>n+'f').join(',');
 const limb=p=>'new Cut('+rect(p.piece)+','+[p.x,p.y,p.r].map(n=>n+'f').join(',')+')';
 const data=cuts.map(({cx,torso,joints},i)=>'            // '+views[i][0]+'\n            new Skin('+cx+',new Cut('+rect(torso)+'),\n                '+joints.flat().map(limb).join(',\n                ')+'),').join('\n');
 fs.writeFileSync(path.join(dst,'Rig/A2Atlas.cs'),`// Generated by Tools/FreeWalk/bake.cjs. Do not edit by hand.
namespace Kings.B17
{
    internal static partial class A2Atlas
    {
        public const int Width=${width},Height=${height};
        public static readonly Skin[] Skins={
${data}
        };
    }
}
`);
 console.log('A2',width,height,png.size);
})().catch(err=>{console.error(err);process.exitCode=1});
