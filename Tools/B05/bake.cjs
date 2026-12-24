// From the Factory root, Node + sharp 0.35.6. Source coordinates 1280x720 unless specified.
const sharp=require('sharp'), fs=require('node:fs'), crypto=require('node:crypto')
const S='SourceArt/B05/', T='Assets/FactoryTests/B05/Art/', A='Assets/B05/Art/'
const W=3840,H=2160,raw={width:W,height:H,channels:4}
const png=(b)=>sharp(b,{raw})
const pass=async name=>sharp(S+'luoghi/b05-'+name+'.webp').resize(W,H,{fit:'fill'}).ensureAlpha().raw().toBuffer()
const svg=(d,pad=0)=>Buffer.from('<svg xmlns="http://www.w3.org/2000/svg" width="3840" height="2160" viewBox="0 0 1280 720"><path d="'+d+'" stroke="white" fill="white" stroke-width="'+(2*pad)+'" stroke-linejoin="round"/></svg>')
const mask=async (d,pad=0,blur=0)=>{
  let img=sharp(svg(d,pad))
  if(blur)img=img.blur(blur)
  return img.extractChannel(3).raw().toBuffer()
}
function restore(dst,src,alpha){
  for(let i=0;i<alpha.length;i++) if(alpha[i]){
    const a=alpha[i]/255
    for(let k=4*i;k<4*i+3;k++)dst[k]=Math.round(dst[k]*(1-a)+src[k]*a)
  }
}
async function halves(rgb,prefix){
  for(let i=0;i<2;i++)await png(rgb).removeAlpha().extract({left:i*1916,top:0,width:1924,height:H}).png().toFile(prefix+i+'.png')
}
const ui='M0 0H1280V60H648L640 64L632 60H0Z M0 651H628L640 639L652 651H1280V720H0Z '+
 'M115 372L125 353H231L240 372L231 392H187L212 419L178 454L143 419L169 392H125Z '+
 'M541 296L550 277H659L668 296L659 316H615L640 342L605 378L570 342L596 316H550Z M860 319L896 283L931 319L896 354Z '+
 'M262 555L272 545H1008L1018 555V631L1008 641H272L262 631Z '+
 'M21 580L46 549H112V535L128 525L144 535V549H214L237 580L214 610H145V651H111V610H46Z '+
 'M1043 580L1067 549H1136V535L1152 525L1168 535V549H1235L1259 580L1235 610H1169V651H1135V610H1067Z'
const a2='M509 489L532 474H550L560 481L571 478V487L560 496V509L578 538V553H509L514 527L521 505Z'
const two='M691 569L702 458L708 449L705 440L723 426L732 428L746 435L736 442L735 451L745 474L764 468L764 453L755 435L769 428L790 439L782 445L793 458L805 531L801 569Z'
const lady='M929 572L939 510L932 483L945 464L940 451L948 440H959L970 461L983 481L989 516L984 527L994 572Z'
const guests='M283 565L290 485L305 472L302 460L316 452L349 466L344 490L372 492L394 475L386 455L407 454L420 470L435 503L439 519L433 565Z'
const board='M817 414L918 366L997 409L989 421L975 416L966 540L955 540V506H853V561H836L842 498L837 417L820 421Z'
const table='M267 518L315 518L315 493L356 492L356 469H373V492H411L411 516H457L454 563H270Z'
const horse='M1033 529L1036 451L1050 446L1058 428L1082 418L1135 415L1189 453L1192 503L1173 504L1168 482L1167 498L1145 483L1132 527L1137 544L1108 548L1106 504L1084 494L1078 520L1085 544L1042 547L1040 529Z'
const trough='M1141 500L1197 497L1223 490L1268 501V509L1264 513V542H1141Z'
const head='M1126 431Q1133 425 1143 431Q1164 440 1176 453L1180 456L1190 452L1187 460L1189 475L1188 486L1191 497L1189 502L1177 503L1173 495L1166 490L1160 492L1153 487L1143 469L1135 472L1124 456Z'
const tail='M1053 447Q1038 449 1037 466L1034 505L1037 526L1046 522L1047 492L1052 476Z'
const paper='M909.3 458.3L930 458.6L931.5 486.6L909.1 484Z'
async function main(){
  const files=[]
  for(const p of fs.readdirSync(S,{recursive:true}).sort()){
    if(!fs.statSync(S+p).isFile()||p.endsWith('.json'))continue
    const {width,height}=await sharp(S+p).metadata()
    files.push({path:p,width,height,sha256:crypto.createHash('sha256').update(fs.readFileSync(S+p)).digest('hex')})
  }
  fs.writeFileSync(S+'index.json',JSON.stringify({revision:48,siteCommit:"6240dec3102b20fc0b7b7e5c53150ff3c8ab6999",screen:"B05",state:"approved",updatedAt:1798137731780,files},null,2)+'\n')
  const original=sharp(S+'uhd/b05.avif')
  const ref=await original.clone().ensureAlpha().composite([{input:S+'pareri/b05.webp'}]).raw().toBuffer()
  await halves(ref,T+'Master')
  await sharp(await mask(ui,1,1.35),{raw:{width:W,height:H,channels:1}}).greyscale().png().toFile(T+'HUD.png')
  const art=await pass('arredi'), blank=await pass('vuoto'), scene=await pass('scena')
  const world=await original.ensureAlpha().raw().toBuffer()
  // Extract from the clean pass only where UI or the pre-review A2 had occluded the world.
  restore(world,scene,await mask(ui,4,5))
  restore(world,scene,await mask('M267 543H455V567H267Z M679 543H804V568H679Z M926 542H995V573H926Z',2,3))
  restore(world,art,await mask(a2+' M507 539H578V620H507Z',4,6))
  const wall=Buffer.from(world)
  restore(wall,blank,await mask([horse,guests,two,lady,board,table].join(' '),6,6))
  // The left corner of the foreground stone rim stays in front of the legs.
  restore(wall,world,await mask(trough))
  await halves(wall,A+'Facciata')
  const items=[]
  const crop=async (id,source,d,pad=0,blur=0,kind='still')=>{
    const a=await mask(d,pad,blur)
    let x=W,y=H,r=0,b=0
    for(let i=0;i<a.length;i++)if(a[i]){
      const u=i%W,v=Math.floor(i/W)
      x=Math.min(x,u);y=Math.min(y,v);r=Math.max(r,u+1);b=Math.max(b,v+1)
    }
    x=x&~1;y=y&~1
    const w=(r-x+1)&~1,h=(b-y+1)&~1,pix=Buffer.alloc(w*h*4)
    for(let v=0;v<h;v++)for(let u=0;u<w;u++){
      let i=(v+y)*W+x+u, j=(v*w+u)*4
      source.copy(pix,j,i*4,i*4+3);pix[j+3]=a[i]
    }
    const input=await sharp(pix,{raw:{width:w,height:h,channels:4}}).png().toBuffer()
    items.push({id,x,y,w,h,kind,input})
  }
  // Recover every surface seen as a moving part uncovers it. No UI in the runtime atlas.
  const behind=Buffer.from(world)
  restore(behind,blank,await mask(head+' '+tail,1,1))
  restore(behind,art,await mask(guests+' '+lady,1,1))
  // Reuse the adjacent wood between the pinned notices behind the fluttering bottom edge.
  for(let v=1376;v<1460;v++)for(let u=2727;u<2797;u++){
    const i=4*(W*v+u),j=4*(W*(1464+(v%19))+u)
    behind.copy(behind,i,j,j+3)
  }
  await crop('board',behind,board,2,1.5)
  await crop('table',behind,table,2,1.5)
  await crop('horse',behind,horse,3,2)
  await crop('tail',world,tail,.4,.8,'tail')
  await crop('head',world,head,.65,1.2,'head')
  await crop('sheet',world,paper,.4,.7,'sheet')
  await crop('guests',world,guests,1.5,1.5)
  await crop('locals',world,two,3,2)
  await crop('reader',world,lady,2,2)
  await crop('stone',world,'M1141 502L1191 505L1191 510L1170 511L1167 526H1143Z',.3,.5)
  await crop('jamb',world,'M546 409H557V509H546Z M654 405H674V514H654Z')
  // The exact approved dimensions, pivot and orientation from revision-cast.
  const hero=await sharp(S+'mercante/Mercante_A2.png').resize({height:379}).extend({right:1,bottom:1,background:'#0000'}).png().toBuffer()
  const {width:hw}=await sharp(hero).metadata()
  items.push({id:'hero',x:1613-Math.round((hw-1)/2),y:1248,w:hw,h:380,kind:'rig',input:hero})
  const width=2048
  let u=8,v=8,row=0
  for(const item of [...items].sort((a,b)=>b.h-a.h)){
    if(u+item.w+8>width){v+=row+16;u=8;row=0}
    item.u=u;item.v=v;u+=item.w+16;row=Math.max(row,item.h)
  }
  const height=(v+row+23)&~15
  await sharp({create:{width,height,channels:4,background:'#0000'}}).composite(items.map(it=>({input:it.input,left:it.u,top:it.v}))).png().toFile(A+'Atlante.png')
  fs.writeFileSync('Tools/B05/regions.json',JSON.stringify({width,height,items:items.map(({input,...it})=>it)},null,2)+'\n')
  console.log(width,height,hw)
}
main().catch(e=>{console.error(e);process.exitCode=1})
