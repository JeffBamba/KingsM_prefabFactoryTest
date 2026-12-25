// Factory root, Node + sharp 0.35.6. B05 life V1. Only the test consumes the result.
// Rigid bones use absolute pivots in the source crop. Never resample a rendered frame.
const fs=require('node:fs'),sharp=require('sharp')
const art='Assets/B05/Art/',out='Assets/FactoryTests/FreeWalk/'
const {items}=require('../B05/regions.json')
const pieces=[],tracks=[],tau=Math.PI*2,{sin,cos}=Math
const unit=t=>Math.max(0,Math.min(1,t)),ease=t=>unit(t)**2*(3-2*unit(t))
const cue=(t,a,b,c,d)=>ease((t-a)/(b-a))-ease((t-c)/(d-c))
const wave=(t,p,n=1,phase=0)=>sin(t*tau*n/p+phase)
function svg(w,h,html){return Buffer.from('<svg xmlns="http://www.w3.org/2000/svg" width="'+w+'" height="'+h+'">'+html+'</svg>')}
async function tile(input,ox=0,oy=0){
 const info=await sharp(input).metadata()
 const p={input,w:info.width,h:info.height,ox,oy}
 pieces.push(p);return p
}
async function rawFile(img){
 const {data,info}=await img.ensureAlpha().raw().toBuffer({resolveWithObject:true})
 return {data,w:info.width,h:info.height}
}
async function crop(img,x,y,w,h){return rawFile(sharp(img).extract({left:x,top:y,width:w,height:h}))}
async function source(id){
 const p=items.find(a=>a.id===id)
 return crop(art+'Atlante.png',p.u,p.v,p.w,p.h)
}
async function cut(img,path,scale=1,shade=1,blur=.52){
 const {w,h,data}=img
 const mask=await sharp(svg(w,h,'<path fill="white" d="'+path+'"/>')).blur(blur).extractChannel(3).raw().toBuffer()
 const pixels=Buffer.from(data)
 let l=w,r=0,a=h,b=0
 for(let k=0;k<w*h;k++){
  const alpha=pixels[4*k+3]*mask[k]/255
  pixels[4*k+3]=Math.round(alpha)
  if(alpha<1)continue
  l=Math.min(l,k%w);r=Math.max(r,k%w+1);a=Math.min(a,k/w|0);b=Math.max(b,(k/w|0)+1)
  for(let j=0;j<3;j++)pixels[4*k+j]*=shade
 }
 if(r<=l||b<=a)throw Error(path)
 const t=await sharp(pixels,{raw:{width:w,height:h,channels:4}}).extract({left:l,top:a,width:r-l,height:b-a})
   .resize(Math.max(1,Math.round((r-l)*scale)),Math.max(1,Math.round((b-a)*scale)),{fit:'fill'}).png().toBuffer()
 return tile(t,l*scale,a*scale)
}
// World origin, rotation in radians, scale, opacity. Pivot remains fixed through rotation.
function joint(p,x,y,cx=0,cy=0,rot=0,sx=1,sy=sx,alpha=1){
 const u=(p.ox-cx)*sx,v=(p.oy-cy)*sy
 return [x+u*cos(rot)-v*sin(rot),y+u*sin(rot)+v*cos(rot),rot,sx,sy,alpha]
}
function add(p,group,period,fn,once=false,hz=24){
 const n=Math.round(period*hz)
 const keys=Array.from({length:n+1},(_,i)=>fn(i/hz,p))
 if(keys.flat().some(v=>!Number.isFinite(v)))throw Error('invalid key')
 if(n&&!once&&keys[n][5]>.005&&keys[0][5]>.005&&keys[n].some((v,i)=>Math.abs(v-keys[0][i])>.002))
    throw Error('loop '+tracks.length+' '+keys[n]+' '+keys[0])
 tracks.push({p,group,n,hz,once,keys})
}
function rig(img,x,y,time){
 return async(path,cx=0,cy=0,act=null)=>{
  const p=await cut(img,path)
  add(p,0,act?time:0,t=>{
    const [angle=0,dx=0,dy=0,sx=1,sy=1,alpha=1]=act?act(t):[]
    return joint(p,x+cx+dx,y+cy+dy,cx,cy,angle,sx,sy,alpha)
  })
 }
}
async function tavern(){
 const g=await source('guests'),part=rig(g,842,1348,18)
 // Alternating lines, nods and pauses. Keep elbows, benches and tabletop registered.
 const sip=t=>cue(t,.2,1.3,1.7,3.8)+cue(t,10.8,12.5,13.3,15.2)
 const talk=t=>cue(t,4,4.6,6.1,6.7)+cue(t,14,14.4,16.9,17.4)
 const reply=t=>cue(t,.35,.9,2.1,2.6)+cue(t,9,9.5,11,11.8)
 const bite=t=>cue(t,5.7,6.8,7.36,8.52)+cue(t,13.1,14.23,14.66,15.8)
 const lower=t=>cue(t,2,3.8,10.5,12.1)+cue(t,13.5,15,16.6,18)
 await part('M11 231L32 205L111 195L167 207L177 191L125 180V157L168 155L179 138H194V120H215V149H235V118H269V150H283V120H303V154L379 163V189L338 197V205L445 202L477 224V350H7Z')
 await part('M23 215Q26 174 38 132Q46 81 83 77L105 82L117 119L108 182L164 205L165 232H40Z',74,194,t=>[.013*wave(t,18,4)-.03*sip(t)+.024*talk(t),0,0,1,1+.012*wave(t,18,5)])
 await part('M63 47Q91 0 124 17L139 21L126 30L130 47L136 54L129 56L128 75L113 81L104 92L76 77Z',96,77,
  t=>[-.12*sip(t)+.031*wave(t,18,4)+talk(t)*(.061*wave(t,18,25)+.045)+.09*reply(t)*wave(t,18,17),-5*sip(t)+4*talk(t),2*wave(t,18,5)])
 // Two linked sleeve segments and the tankard. Lower the cup to chest level while talking.
 function elbow(t){
  const a=.23*lower(t)-.05*sip(t)+.035*talk(t)*wave(t,18,12)
  return [a,48*(cos(a)-1)-24*sin(a),48*sin(a)+24*(cos(a)-1)]
 }
 await part('M83 100Q91 76 114 94L135 105L152 112L155 135L146 147L123 144Q77 127 83 100',96,104,t=>[elbow(t)[0]])
 await part('M131 124L145 115L149 78L141 68L136 43L144 40L153 44L169 50L194 56L189 88L170 85L166 75L163 124Q160 146 141 146Z',144,128,t=>{
  const [,dx,dy]=elbow(t)
  return [.79*lower(t)-.16*sip(t)+.05*talk(t)*wave(t,18,16),dx,dy]
 })
 await part('M338 201L384 181L383 154L363 148L362 120L369 90L394 68Q430 84 442 122L463 181Q472 219 436 224L341 238Z',414,183,t=>[.024*wave(t,18,4)+.034*bite(t),0,0,1,1+.012*wave(t,18,5,2)])
 await part('M334 34Q368 1 415 47L420 58L402 54L411 71L376 96L372 84L348 79L353 65L345 57L354 44L351 39Z',380,77,
   t=>[-.1*bite(t)-.07*reply(t)*wave(t,18,21)+.026*wave(t,18,5)+talk(t)*.075*wave(t,18,15),3*wave(t,18,4,1)+3*bite(t),1.6*wave(t,18,5)])
 await part('M351 143L373 97Q408 70 427 102L431 142L414 158L388 158L381 134Z',405,107,t=>[.075*bite(t)])
 // Near arm pivots at the elbow with the bite held between the fingers.
 await part('M403 129Q420 149 401 164L368 166L341 158L301 160L304 142L320 131L342 136L371 140L384 130Z',400,148,t=>[1.08*bite(t)+reply(t)*(.19+.08*wave(t,18,18)),5*bite(t),-1*bite(t)])
 const roll=await cut(g,'M179 145L190 142L194 148L190 157L177 157Z')
 add(roll,0,18,t=>{
  const k=bite(t),a=k*1.08+reply(t)*(.19+.08*wave(t,18,18))
  return joint(roll,1242+5*k-86*cos(a)+7*sin(a),1496-k-86*sin(a)-7*cos(a),185,149,a,1.24,1,1-.65*k)
 })
 const m=await source('locals'),town=rig(m,2060,1266,14)
 const speak=t=>cue(t,.4,1.1,3.1,3.9)+cue(t,7.6,8.4,10.1,10.9)
 const answer=t=>cue(t,4,4.7,6.4,7)+cue(t,11,11.6,12.9,13.7)
 await town('M52 288H151L138 371L169 395L165 404L113 403L101 418L60 413L64 377Z M222 295H314L306 393L306 412L272 412L258 402L196 403L198 391L230 373Z')
 await town('M24 304L42 160L60 112L51 105L84 77L136 101L152 173L169 309Q119 338 24 310Z',98,296,t=>[.015*wave(t,14,3)+.018*speak(t),0,0,1,1+.009*wave(t,14,4)])
 await town('M62 65L85 48L90 27Q135 5 146 39L173 36L161 52L143 57L149 75L138 93L123 90L117 97L83 84Z',111,84,t=>[.03*wave(t,14,4)+.08*speak(t)*wave(t,14,15)+.09*answer(t)*wave(t,14,11),3*speak(t)+3*wave(t,14,3),2*wave(t,14,4)])
 await town('M113 144L126 142L147 160L185 149L189 161L156 184L132 196L113 184Z',118,167,t=>[-speak(t)*(.28+.18*wave(t,14,12))])
 await town('M193 298L208 205L190 179L211 144L227 89L272 76L318 100L357 310L296 318L248 326L195 310Z',270,295,t=>[.018*wave(t,14,4)-.019*answer(t)])
 await town('M210 46L209 36L228 36Q263 10 291 46L303 53L292 68L275 65L272 98L244 108L236 92L227 86L231 65Z',254,86,t=>[.04*wave(t,14,3)-.08*answer(t)*wave(t,14,12)+.072*speak(t)*wave(t,14,9),-3*answer(t)+3*wave(t,14,4),2*wave(t,14,4)])
 await town('M212 167L246 166L280 181L286 215L245 211L213 188Z',276,193,t=>[answer(t)*(.18+.08*wave(t,14,13)),0,2*wave(t,14,3)])
}

async function walkers(){
 const sheet='SourceArt/FreeWalk/Bacheca.png'
 const woman=await crop(sheet,491,0,350,887),back=await crop(sheet,62,0,384,887)
 const reading=await cut(back,'M0 0H384V887H0Z',.462,.82)
 const side=await cut(woman,'M0 0H350V805L180 820L0 811Z',.46,.82)
 const shoe=await cut(woman,'M112 782L195 782L247 838V872H108Z',.46,.78)
 const shade=await tile(svg(180,32,'<defs><radialGradient id="s"><stop stop-color="#130c0a"/><stop offset="1" stop-color="#1b110d" stop-opacity="0"/></radialGradient></defs><ellipse cx="90" cy="16" rx="90" ry="16" fill="url(#s)"/>'))
 // Split the rear view at the scarf. Let the gaze scan the paper before turning.
 const head=await cut(back,'M0 0H384V183L282 182L222 235L144 193L51 181H0Z',.462,.82)
 const dress=await cut(back,'M0 187L120 170L290 184L384 165V887H0Z',.462,.82)
 pieces.splice(pieces.indexOf(reading),1)
 const gate=await crop(art+'Facciata0.png',84,1270,216,218)
 // Only uncover the moving figures. Preserve the actual arch and the street at both ends.
 const clean=await sharp('SourceArt/FreeWalk/Arco.png').resize(369,520,{fit:'fill'}).ensureAlpha().raw().toBuffer()
 const lane=Buffer.from(gate.data)
 for(let y=5;y<183;y++)for(let x=14;x<190;x++){
  const dst=(y*216+x)*4,src=((y+290)*369+x+84)*4
  const a=ease((y-5)/30)*ease((183-y)/42)
  for(let j=0;j<3;j++)lane[dst+j]=Math.round(gate.data[dst+j]*(1-a)+clean[src+j]*a)
 }
 const road=await cut({...gate,data:lane},'M14 4H187V184H14Z')
 add(road,2,0,()=>joint(road,84,1270))
 for(const [which,per,delay,dir,height,y] of [[0,12,1.35,1,57,1374],[1,12,6.6,-1,62,1379],[1,15,0,-1,82,1411],[0,15,6,1,77,1418]]){
  const z=height/840, img=await crop(sheet,which?1350:970,0,which?345:293,887)
  const torso=await cut(img,which?'M0 0H345V602L100 631L0 543Z':'M0 0H293V460L167 479L0 466Z',.16,.78)
  const leg=await cut(img,which?'M90 547H189L176 802L257 832V875H107Z':'M35 431H171L126 788L190 843L189 873H63Z',.16,.68)
  const arm=await cut(img,which?'M104 278L150 207L180 284L211 507L180 553L147 496Z':'M62 226L125 184L144 263L134 446L168 526L143 550L104 477L52 371Z',.16,.76)
  // Hide resets behind the arch. The two lanes have independent cadence and depth.
  function path(t){
    const speed=.93*height,d=(t-delay)*speed,phase=d/(height*.334)*Math.PI
    return [Math.max(72,Math.min(279,dir>0?52+d:310-d)),phase,unit((d-20)/19)*unit((241-d)/22)]
  }
  add(shade,2,per,t=>{const [x,s,a]=path(t);return joint(shade,x,y,90,16,0,height/235,height/320,.58*a)})
  for(let i=0;i<2;i++)add(leg,2,per,t=>{
    const [x,s,a]=path(t),v=s+i*Math.PI,dx=sin(v)*.022*height,dy=-height*.046*Math.max(0,cos(v))
    const hip=which?571:456
    return joint(leg,x+dir*dx,y-(855-hip)*z+dy-1,135*.16,hip*.16,-.34*sin(v)*dir,dir*z/.16,z/.16,a)
  })
  add(torso,2,per,t=>{const [x,s,a]=path(t);return joint(torso,x,y-1.6*sin(s)**2,145*.16,855*.16,0,dir*z/.16,z/.16,a)})
  add(arm,2,per,t=>{const [x,s,a]=path(t);return joint(arm,x,y-height*.71-1.6*sin(s)**2,109*.16,255*.16,.37*sin(s)*dir,dir*z/.16,z/.16,a)})
 }
 const posts=await cut(gate,'M0 0H17V218H0Z M185 0L175 62L171 85L166 93L166 128L162 141L159 218H216V0Z')
 add(posts,2,0,()=>joint(posts,84,1270))
 const motion=t=>{
  const u=Math.max(0,t-5.8),d=265*(u<.6?u*u/1.2:u-.3),phase=d*Math.PI/98
  return {x:2880+d,y:1696+72*ease(d/365),phase,bob:3.6*sin(phase)**2,walk:ease(u/.53),turn:ease((t-5.35)/.48)}
 }
 const reader=(p,f)=>add(p,1,11.5,t=>f(motion(t),t),true,30)
 reader(shade,({x,y})=>joint(shade,x,y,90,16,0,1.22,1.32,.82))
 reader(dress,({x,y,turn},t)=>joint(dress,x,y,90,399,.011*sin(t*2.7),1-.26*turn,1+.005*sin(t*3),1-turn))
 reader(head,({x,y,turn},t)=>joint(head,x+3*sin(t*2.7)+7*turn,y-318-2*sin(t*3),90,81,-.085*cue(t,.7,1.8,3.8,5.1)+.033*sin(t*2.9),1-.3*turn,1,1-turn))
 for(let i=0;i<2;i++)reader(shoe,({x,y,turn,walk,phase})=>{
   const u=(phase+i*Math.PI)%(2*Math.PI),s=u/Math.PI,lift=Math.max(0,sin(u))
   const step=s<1?2*ease(s)-s-.5:1.5-s
   return joint(shoe,x+walk*98*step,y-17*lift*lift*walk,72,397,.19*sin(2*u)*lift*walk,1,1,turn)
 })
 reader(side,({x,y,bob,walk,turn,phase})=>joint(side,x+3*walk*sin(phase),y-bob,81,397,.028*walk*cos(phase)+.022*walk,.74+.26*turn,1,turn))
}
async function weather(){
 const right=art+'Facciata1.png'
 // Overlap sky only, never the roof or the tower. Soft feather beyond the last leaf.
 for(const [i,x,y,w,h,mask,ax,ay,amp] of [
  [0,0,0,394,310,'M0 0H381L350 161L245 228L170 302H0Z',0,0,.026],
  [0,485,0,740,260,'M10 0H740L720 143L547 240L87 188Z',276,0,-.021],
  [1,3000,0,840,453,'M12 0H840V431L345 437L112 275Z',840,0,.017]
 ]){
  const img=await crop(i?right:art+'Facciata0.png',i?x-1916:x,y,w,h)
  const leaves=await cut(img,mask,1,1,5)
  add(leaves,3,20,t=>{
    const wind=t-x/2500,envelope=.45+.25*wave(wind,20,2)+.18*wave(wind,20,5)
    const a=amp*envelope*(wave(wind,20,6)+.34*wave(wind,20,13)+.18*wave(wind,20,24))
    return joint(leaves,x+ax,y+ay,ax,ay,a,1+.48*a,1+.2*a)
  })
 }
 const drop=await tile(svg(8,28,'<ellipse cx="4" cy="14" rx="1.8" ry="12" fill="#ceddfc"/>'))
 const ring=await tile(svg(102,16,'<path d="M1 7Q5 1 43 1M63 1Q101 2 101 7Q99 14 60 14M25 14Q1 12 1 7" stroke="#bfd9fa" stroke-width="1.8" fill="none"/>'))
 for(let i=0;i<12;i++)add(drop,4,1.5,t=>{
  const v=(t*2+i/12)%1,f=v*(.53+.47*v)
  return joint(drop,3666-27*Math.sqrt(f)+3*sin(7*i)+2*sin(t*tau*4+i),1401+104*f,4,14,.49-.41*v,.54+.3*v,.28+.53*v,.74*sin(Math.PI*v)**2)
 },false,48)
 for(let i=0;i<3;i++)add(ring,4,1.5,t=>{
  const v=(t*4/3+i/3)%1
  return joint(ring,3640,1504,51,8,0,.19+.96*v,.25+.75*v,.75*sin(Math.PI*v)*(1-v))
 })
 for(let i=0;i<7;i++)add(drop,4,1.5,t=>{
  const v=(t*2+i/7)%1
  return joint(drop,3641+(i%2?-1:1)*(9+i*3)*v,1503-((12+i%3*5)*4*v*(1-v)),4,14,(i%2?1:-1)*.52,.62,.16,.74*sin(Math.PI*v))
 },false,48)
}
async function service(){
 const f=await rawFile(sharp('SourceArt/FreeWalk/Servizio.png'))
 const far=await cut(f,'M215 378L266 365L281 422L217 433L215 411L237 403Z',1,.84)
 const near=await cut(f,'M215 378L266 365L281 422L217 433L215 411L237 403Z')
 const body=await cut(f,'M181 64L209 56L218 91L222 157L233 170L214 203L148 218L158 144L155 108Z')
 const head=await cut(f,'M141 4H243V74L216 91L188 84L178 70L155 66Z')
 const skirt=await cut(f,'M162 164L235 162L318 370Q230 446 76 375L110 293H98Z')
 const apron=await cut(f,'M161 159L206 170L173 325L94 295Z')
 const tray=await cut(f,'M186 96Q218 77 221 116L218 164L196 176L68 158V88L160 105V148H183Z')
 const move=(p,fn)=>add(p,0,1,t=>{
  const u=t*tau,bob=-5.4*sin(u)**2,lag=sin(u-.45)
  const [x,y,a,sx=1,sy=1,cx=x,cy=y]=fn(u,bob,lag)
  return joint(p,x,y,cx,cy,a,sx,sy)
 },false,48)
 for(const [i,p] of [far,near].entries()) move(p,u=>{
  const v=(u/Math.PI+i)%2,k=Math.max(0,sin(v*Math.PI))
  const step=v<1 ? .5+v-2*ease(v):v-1.5
  return [191+157.7*step,425-34*k*k,-.23*Math.sin(v*Math.PI)*k,1,1,249,425]
 })
 move(skirt,(u,b,lag)=>[193+2*lag,170+b,.018*lag,.956+.047*cos(2*u),1,193,170])
 move(body,(u,b,lag)=>[193+2*lag,169+b,.014*sin(u+.45),1,1,193,169])
 move(apron,(u,b,lag)=>[187+2*lag,168+b,.042*lag,1,1,187,168])
 move(head,(u,b,lag)=>[191+2*lag,79+b*.78,.024*sin(u-.35),1,1,191,79])
 move(tray,(u,b,lag)=>[197+1.6*lag,101+b*.65,.014*sin(2*u+.6),1,1,197,101])
}
async function bake(name,width){
 let x=0,y=0,line=0
 // The same packer serves both locations.
 for(const p of pieces.sort((a,b)=>b.h-a.h)){
   if(x+p.w+6>width){y+=line;x=line=0}
   p.u=x+3;p.v=y+3;x+=p.w+6;line=Math.max(line,p.h+6)
 }
 const height=Math.ceil((y+line)/32)*32
 if(height>2048)throw Error('overflow')
 await sharp({create:{width,height,channels:4,background:'#0000'}}).composite(pieces.map(p=>({input:p.input,left:p.u,top:p.v}))).png().toFile(out+name+'.png')
 const data=[]
 // KML1, little endian. Per track: UV rect, channel group, sample count, Hz, clamped flag.
 const ints=(...a)=>{const b=Buffer.alloc(a.length*4);a.forEach((v,i)=>b.writeInt32LE(v,4*i));data.push(b)}
 ints(0x314c4d4b,width,height,tracks.length)
 for(const {p,group,n,hz,once,keys} of tracks){
   ints(p.u,p.v,p.w,p.h,group,n,hz,+once)
   for(const [x,y,a,sx,sy,alpha] of keys){
    const b=Buffer.alloc(12)
    b.writeUInt16LE(Math.round((x+64)*14),0);b.writeUInt16LE(Math.round((y+64)*14),2)
    b.writeInt16LE(Math.round(a*16000),4);b.writeInt16LE(Math.round(sx*12000),6);b.writeInt16LE(Math.round(sy*12000),8)
    b.writeUInt16LE(Math.round(alpha*65535),10);data.push(b)
   }
 }
 const clip=Buffer.concat(data)
 fs.writeFileSync(out+name+'.bytes',clip)
 console.log(name,width,height,tracks.length,clip.length)
}
async function run(){
 await tavern();await walkers();await weather();await bake('Vita',2048)
 pieces.length=tracks.length=0
 await service();await bake('Vassoio',512)
}
run().catch(e=>{console.error(e);process.exitCode=1})
