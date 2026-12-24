const fs=require('fs'),sharp=require('sharp'),{createCanvas,Path2D,loadImage,ImageData}=require('@napi-rs/canvas')
// Offline exporter for the B17 rig in Slice MVP 5.0 v43. It never writes over Unity assets.
// The JS adapters use the site's own drawing functions. Verify each input before compiling it.
const path=require('node:path'),crypto=require('node:crypto')
const repo=path.resolve(__dirname,'../..')
const expected={
  "tavern-lab.jsx": "421647cb1593049f5cc6b86f7c6f1ab54652da8d9c66d95ebd1d59ba087b8afa",
  "b17-play.js": "17d5e4e83978fe112097710fbff2b28302a2401e213d5e2585d9ffcd7f57302f",
  "b17-guests.js": "1223c18f5098c3eaedc09745bb1063dd43817d8cbef93ec5082d38cab76101e6",
  "b17-exchange.js": "d7e2bb0954916a10432495de97e6f3e7220a1687dc6c82be45b30830ba5b477c",
  "b17-hearth.js": "a9e55cdc07e8bde13d88f4cb739f35c9d1267aa8e28c3ce80600b3d568f00734"
}
if (!process.argv[2]) throw Error('Usage: node Tools/B17/export.cjs <site-checkout> [--verify]')
const scripts={}
for(const [file,expectedHash] of Object.entries(expected)){
 const src=fs.readFileSync(path.resolve(process.argv[2],'app',file),'utf8').replace(/\r\n/g,'\n')
 if(crypto.createHash('sha256').update(src).digest('hex')!==expectedHash)
  throw Error('Revisione del rig diversa. Verificare prima le modifiche a '+file)
 scripts[file]=src
}
const app=name=>scripts[name]
const inputs=path.join(repo,'SourceArt/B17'),root=path.join(inputs,'guida/taverna')+'/'
const temp=path.join(repo,'Temp')
fs.mkdirSync(temp,{recursive:true})
const dest=fs.mkdtempSync(path.join(temp,'B17-'))
const out=path.join(dest,'Assets/B17')+'/',art=out+'Art/',test=path.join(dest,'Assets/FactoryTests/B17/Art')+'/'
for(const dir of [art,test,out+'Data']) fs.mkdirSync(dir,{recursive:true})
console.log('Output',dest)
const pngSettings={adaptiveFiltering:true,compressionLevel:9}
const W=3840,H=2160,K=W/1182,F=870*K,topEdge=(H-659*K)/2
const document={createElement:()=>createCanvas(1,1)}
const src=app('tavern-lab.jsx')
const {plate,ui,nearLeft,nearRight,hearth,tables,far}=new Function('document','Path2D','W','H',src.slice(src.indexOf('function plate('),src.indexOf('export function TavernLab'))+';return {plate,ui,nearLeft,nearRight,hearth,tables,far}')(document,Path2D,W,H)
function asCanvas(p,w=W,h=H){const c=createCanvas(w,h);c.getContext('2d').putImageData(new ImageData(new Uint8ClampedArray(p.buffer,p.byteOffset,p.byteLength),w,h),0,0);return c}
const rgba=path=>sharp(path).ensureAlpha().raw().toBuffer()
const getCanvas=async file=>asCanvas(await rgba(file))
const write=(name,data)=>fs.writeFileSync(out+name,data)
async function scenery(){
 const bg=await rgba(root+'4k/vuoto.avif'), back=await rgba(root+'4k/retro.webp'), mask=await rgba(root+'4k/uv.png')
 const raw={width:W,height:H,channels:4}
 for(let i=0;i<bg.length;i+=4){
   if(mask[i])continue
   back.writeUInt32LE(bg.readUInt32LE(i),i);bg.writeUInt32LE(0,i)
 }
 await sharp(back,{raw}).removeAlpha().png(pngSettings).toFile(art+'Sala.png')
 let strips=[[0,180,54,260,7.44,7.70],[54,180,201,260,7.70,8.85],[410,30,240,170,6.6,6.6],[680,349,296,121,7.93,6.45],[976,349,88,121,6.45,7.06]]
 const over=asCanvas(bg)
 for(let [i,[x,y,w,h,z,r]] of strips.entries()){
  let x0=Math.round(x*K),x1=Math.round((x+w)*K),y0=Math.floor(y*K+topEdge),h0=Math.ceil(h*K)+1
  const p=createCanvas(x1-x0,h0);p.getContext('2d').drawImage(over,-x0,-y0)
  front.push([p,x0,y0,z,r])
 }
 const geom=JSON.parse(fs.readFileSync(root+'4k/mesh.json','utf8'))
 const removed=new Set(['Camino','Focolare','Pilastro camino','Mensola','Pietra','Stendardo','Punta','Banco','Banco bordo','Zoccolo','Piano','Lampadario','Candela','Catena'])
 let floats=[]
 for(const [name,...coords] of geom)if(!removed.has(name))for(const [x,d,z] of coords)floats.push(x,z+(1080-(topEdge+300*K))*d/F,d)
 write('Data/Proiezione.bytes',Buffer.from(new Float32Array(floats).buffer))
 console.log('quads',floats.length/12,'from',geom.length)
 const m=createCanvas(W,H),g=m.getContext('2d');g.scale(W/836,H/471);g.fillStyle='white';g.fill(new Path2D(ui))
 await sharp(m.toBuffer('image/png')).extractChannel('alpha').png().toFile(test+'MascheraHUD.png')
}
const front=[]
const scrollCache=new Map()
function scroll(open,draw){
 const key=Math.round(open*60)
 if(!scrollCache.has(key)){
  const s=createCanvas(96,96),b=s.getContext('2d');b.translate(5,70);draw(b,key/60);scrollCache.set(key,s)
 }
 return scrollCache.get(key)
}
function rig(file,func,patch){
 let code=app(file).replace('export function','function')
 if(patch)code=patch(code)
 return new Function('document','Path2D','bake','createCanvas',code+';return '+func)(document,Path2D,scroll,createCanvas)
}
const guestRig=rig('b17-guests.js','seatedGuests',code=>code.replace(/const mask=new Path2D\(path\)[\s\S]+?(?=const \[seat)/,`
 const tile=document.createElement('canvas');tile.width=216;tile.height=350
 const b=tile.getContext('2d');b.clip(new Path2D(path));b.translate(-origin*dir,0);b.scale(dir,1);b.drawImage(img,0,0)
 return g=>g.drawImage(tile,0,0)
 }
 `).replace('if(talk){','{g.globalAlpha=talk?1:0;'))
const counterRig=rig('b17-exchange.js','rigCounter',code=>code.replace('if(size>0){','{').replace('g.scale(size,1)','g.scale(Math.max(size,.0001),1);g.globalAlpha=size>0?1:0;const image=bake(open,(g,open)=>{').replace('g.fill();g.stroke()\n   g.restore()', 'g.fill();g.stroke()\n   });g.drawImage(image,-5,-70);g.restore()'))
const hearthRig=rig('b17-hearth.js','hearthActors',code=>code.replace('if(eye>.02){','{').replace('g.scale(1,eye)', 'g.scale(1,Math.max(eye,.002));g.globalAlpha=eye>.02?1:0; const c0=imageFor("occhio"+w,16,10,8,5,g=>{').replace('1.2,1.2);g.restore()', '1.2,1.2);});g.drawImage(c0,-8,-5);g.restore()').replace('if(lick>.35){','{g.save();g.translate(206,324);g.rotate(.3);g.scale(1,Math.max(.001,lick));g.globalAlpha=lick>.35?1:0; const c1=imageFor("lingua",10,16,5,8,g=>{').replace('206,324,3,6*lick,.3,0,7);g.fill()','0,0,3,6,0,0,7);g.fill()});g.drawImage(c1,-5,-8);g.restore()').replace('const wave=Math.sin',`const vecs={}
 function imageFor(key,w,h,x,y,draw){ if(vecs[key])return vecs[key];const c=createCanvas(w,h),b=c.getContext('2d');b.translate(x,y);draw(b);return vecs[key]=c }
 const wave=Math.sin`))
const play=app('b17-play.js')
const player=new Function('K','W','H','topEdge','sprites',play.slice(play.indexOf('return (canvas'),play.lastIndexOf('}')))
const images=new Map(),assets=[]
function add(c){
 if(images.has(c))return assets[images.get(c)]
 const id=assets.length;images.set(c,id)
 const w=c.width,h=c.height
 let ctx=c.getContext?.('2d');if(!ctx){ctx=createCanvas(w,h).getContext('2d');ctx.drawImage(c,0,0)}
 let p=ctx.getImageData(0,0,w,h).data
 let x0=w,x1=-1,y0=h,y1=-1
 for(let y=0;y<h;y++)for(let x=0;x<w;x++)if(p[4*(y*w+x)+3]){x0=Math.min(x,x0);x1=Math.max(x,x1);y0=Math.min(y,y0);y1=Math.max(y,y1)}
 if(x1<0)throw Error('empty sprite '+id)
 const data={id,c,x0,y0,w:x1-x0+1,h:y1-y0+1}
 assets.push(data);return data
}
const gradients={}
// Capture the original Canvas draw order, alpha and affine transforms, not flattened frames.
class Context{
 constructor(){this.list=[];this.stack=[];this.resetTransform();this.globalAlpha=1;this.globalCompositeOperation='source-over'}
 getContext(){return this}
 clearRect(){}
 save(){this.stack.push([this.m,this.globalAlpha,this.globalCompositeOperation])}
 restore(){[this.m,this.globalAlpha,this.globalCompositeOperation]=this.stack.pop()}
 resetTransform(){this.m=[1,0,0,1,0,0]}
 setTransform(...a){this.m=a}
 transform(a,b,c,d,e,f){const [A,B,C,D,E,G]=this.m;this.m=[A*a+C*b,B*a+D*b,A*c+C*d,B*c+D*d,A*e+C*f+E,B*e+D*f+G]}
 translate(x,y){this.transform(1,0,0,1,x,y)}
 scale(x,y){this.transform(x,0,0,y,0,0)}
 rotate(a){const s=Math.sin(a),c=Math.cos(a);this.transform(c,s,-s,c,0,0)}
 drawImage(c,x,y,w=c.width,h=c.height){
  const [a,b,u,v,tx,ty]=this.m,tile=add(c)
  let dx=w/c.width,dy=h/c.height
  x+=dx*tile.x0;y+=dy*tile.y0
  this.list.push({tile,glow:this.globalCompositeOperation==='screen',alpha:this.globalAlpha,T:[tx+a*x+u*y,ty+b*x+v*y,a*dx*tile.w,b*dx*tile.w,u*dy*tile.h,v*dy*tile.h]})
 }
 createRadialGradient(x,y,r,xx,yy,R){let a=[];return {r:r/R,stops:a,addColorStop:(...t)=>a.push(t)}}
 fillRect(x,y,w,h){
  const{r,stops}=this.fillStyle,key=JSON.stringify(stops)
  if(!gradients[key]){
   const c=createCanvas(512,512),b=c.getContext('2d'),g=b.createRadialGradient(256,256,256*r,256,256,256)
   for(let p of stops)g.addColorStop(...p);b.fillStyle=g;b.fillRect(0,0,512,512);gradients[key]=c
  }
  this.drawImage(gradients[key],x,y,w,h)
 }
}
async function main(){
 for(const file of [inputs+'/uhd/b17.avif',...['arredi.avif','vuoto.avif','scena.avif','retro.webp','uv.png'].map(n=>root+'4k/'+n)]) {
  const {width,height}=await sharp(file).metadata()
  if(width!==W||height!==H) throw Error('Expected native 3840 x 2160: '+file)
 }
 await sharp(inputs+'/uhd/b17.avif').removeAlpha().png(pngSettings).toFile(test+'Master.png')
 await scenery()
 const master=await getCanvas(test+'Master.png'),prop=await getCanvas(root+'4k/arredi.avif'),sc=await getCanvas(root+'4k/scena.avif')
 let b=sc.getContext('2d');b.save();b.scale(W/836,H/471);b.clip(new Path2D('M0 0H836V471H0Z '+ui),'evenodd');b.resetTransform();b.drawImage(master,0,0);b.restore()
 const items={
  near:plate(prop,nearLeft+' '+nearRight,[0,304,836,471]),
  bar:plate(prop,far,[302,228,742,338]),
  hearth:plate(prop,hearth,[0,200,105,325]),
  tables:plate(prop,tables,[84,250,280,381]),
  guests:guestRig(master),counter:counterRig(sc),...hearthRig(sc)
 }
 const sprites={}
 for(let file of ['Bagliore','Scintilla','Vapore',...Array.from({length:8},(_,i)=>'4k/sala/'+i),...Array.from({length:36},(_,i)=>'Fuoco_'+i)])sprites[file]=await loadImage(root+(file.includes('/')?'':'pose/')+file+'.png')
 const animate=player(K,W,H,topEdge,sprites)
 function run(t,cm){
  let g=new Context()
  for(let [c,x,y,z,z2] of front){
   g.drawImage(c,x-F*cm/(100*z),y)
   const {tile,T}=g.list.at(-1);let k=(1/z2-1/z)/c.width
   g.list.at(-1).depths=[1/(1/z+k*tile.x0),1/(1/z+k*(tile.x0+tile.w))]
  }
  animate(g,t,cm,{Personaggi:1,Animali:1,Props:1,Fumo:1,Luci:1},items)
  g.resetTransform();g.drawImage(items.near,-F*cm/360,items.near.originY)
  if(g.stack.length)throw Error('unbalanced context')
  return g.list
 }
 const groups=[
 ['Camino',2],['Lampadario',1],['Banco',2],['Arredi',2],
 ['Avventore 1',8],['Avventore 2',8],['Avventore 3',8],['Avventore 4',8],
 ['Fuoco',11],['Fumo',8],['Bagliore',1],['Tessa',2],['Mercante A2',2],['Pergamena',1],['Tessa',3],['Mercante A2',3],
 ['Menestrello',6],['Gatto',6],['Tavoli',1],['Cameriera',2],['Luci',11],['Primo piano',1]
 ].flatMap(([name,n])=>Array(n).fill(name))
 const frames=[],fps=30
 for(let f=0;f<=fps*10;f++){
  // Two camera positions recover depth in metres from the source parallax.
  const t=f/fps,a=run(t,0),b=run(t,5)
  if(a.length!==groups.length)throw Error('Count '+a.length+' expected '+groups.length)
  frames.push(a.map(({T,tile,glow,alpha,depths},i)=>{
   const z=F*.05/(T[0]-b[i].T[0])
   if(!isFinite(z)||z<3||z>11.1)throw Error('depth '+z+' at '+i)
   return [tile.id,glow?1:0,alpha,...T,...depths||[z,z]]
  }))
 }
 console.log('Samples',frames.length,'Tracks',groups.length, 'Sprites',assets.length)
 fs.writeFileSync(dest+'/groups.json',JSON.stringify(groups));fs.writeFileSync(dest+'/frames.json',JSON.stringify(frames))
 let packed=[],lineW=0,lineY=0,lineH=0
 const width=4096,margin=3
 for(const a of [...assets].sort((a,b)=>b.h-a.h)){
  const w=a.w+2*margin,h=a.h+2*margin
  if(lineW+w>width){lineW=0;lineY+=lineH;lineH=0}
  if(lineY+h>4096){lineW=lineY=lineH=0;packed.push([])}
  if(!packed.length)packed.push([])
  a.ax=lineW+margin;a.ay=lineY+margin;a.page=packed.length-1
  packed.at(-1).push(a);lineW+=w;lineH=Math.max(lineH,h)
 }
 if(packed.length!==1 || groups.length!==97 || assets.length!==168)
  throw Error('Schema modificato. Aggiornare rig, lettore e test insieme.')
 for(const [i,page] of packed.entries()){
  let w=Math.max(...page.map(a=>a.ax+a.w+margin)),h=Math.max(...page.map(a=>a.ay+a.h+margin))
  w=Math.ceil(w/4)*4;h=Math.ceil(h/4)*4
  let c=createCanvas(w,h),g=c.getContext('2d')
  for(let a of page)g.drawImage(a.c,a.x0,a.y0,a.w,a.h,a.ax,a.ay,a.w,a.h)
  const image=c.toBuffer('image/png');write('Art/Atlante'+i+'.png',image);console.log('Page',i,w,h,image.length)
 }
 fs.writeFileSync(dest+'/tiles.json',JSON.stringify(assets.map(({c,...a})=>a)))
 const table=[0xB170,1,fps,frames.length,groups.length,assets.length]
 for(const a of assets)table.push(a.page,a.ax,a.ay,a.w,a.h)
 for(let row of frames)for(let v of row)table.push(...v)
 if(table.some(n=>!isFinite(n)))throw Error('non finite')
 write('Data/Movimenti.bytes',Buffer.from(new Float32Array(table).buffer))
 if (process.argv.includes('--verify')) {
  for(const f of [art+'Sala.png',art+'Atlante0.png',test+'Master.png',test+'MascheraHUD.png',
                  out+'Data/Proiezione.bytes',out+'Data/Movimenti.bytes']){
   const rel=path.relative(dest,f),live=path.resolve(repo,rel)
   const decode=name=>name.endsWith('.png') ? sharp(name).ensureAlpha().raw().toBuffer() : fs.readFileSync(name)
   const ok=(await decode(f)).equals(await decode(live))
   console.log(ok?'OK':'DIFF',rel)
   if(!ok) process.exitCode=1
  }
 }
}
main().catch(e=>{console.error(e);process.exit(1)})
