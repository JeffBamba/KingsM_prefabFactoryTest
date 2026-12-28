// Validates the frozen Factory input. --refresh explicitly regenerates the two derived data files.
const pkg=require('../../Assets/B05/package.json')
const output='Temp/B05-FullHD-'+pkg.version+'/'+pkg.name+'/'
const fs=require('node:fs'),sharp=require('sharp'),assert=require('node:assert/strict'),crypto=require('node:crypto')
const base=require('../legacy.cjs')('B05')+'/Assets/B05/',out=output
const data=require('./regions.json')
const refresh=process.argv.includes('--refresh')
function verify(name,buffer){
  const file='Assets/B05/Data/'+name
  if(refresh)fs.writeFileSync(file,buffer)
  assert(fs.readFileSync(file).equals(buffer),'Stale '+file)
}
function motions(){
  // Quadrilateral control tracks: pivot, scalar (angle, displacement or strength), radius.
  const signals=[
    [3381,1331,t=>-.048*(1-Math.cos(2*t))*(.60+.40*Math.sin(3*t)),0,0],
    [3141,1355,t=>.116*Math.sin(3*t)+.06*Math.sin(7*t),0,0],
    [2729,1376,t=>(Math.sin(7*t)*3.2+Math.sin(13*t)*1.1)*(1-.65*Math.cos(t)),0,0],
    ...[[1554,1218,134,168],[2085,1215,145,169],[1820,1362,220,171],
        [1095,1466,86,88],[456,1580,80,100],[85,1125,84,108],
        [922,841,198,150],[1814,790,222,127],[2680,846,135,125]].map(([x,y,w,h],i)=>
        [x,y,t=>.11+.045*Math.sin(t*(11+i)+i)+.025*Math.cos(t*(29-i)+2*i),w,h])
  ]
  const count=301,columns=5,rows=signals.map(track=>track.map(value=>{
    const col=Buffer.alloc(count*4)
    for(let i=0;i<count;i++)col.writeFloatLE(typeof value==='number'?value:value((i%300)*Math.PI/150),4*i)
    return col
  }))
  const header=Buffer.alloc(24)
  ;[0xb050,3,30,count,signals.length,columns].forEach((n,i)=>header.writeInt32LE(n,i*4))
  const parts=[header]
  let constants=0
  for(const row of rows){
    const mask=Buffer.alloc(1);parts.push(mask)
    row.forEach((col,k)=>{
      if(col.subarray(4).equals(col.subarray(0,-4))){constants++;parts.push(col.subarray(0,4))}
      else {mask[0]|=1<<k;parts.push(col)}
    })
  }
  const bytes=Buffer.concat(parts)
  let pos=24
  for(const row of rows){
    const mask=bytes[pos++]
    row.forEach((col,k)=>{
      const stride=mask&(1<<k)?4:0
      for(let f=0;f<count;f++)assert.equal(col.readUInt32LE(f*4),bytes.readUInt32LE(pos+f*stride))
      pos+=stride?count*4:4
    })
  }
  assert.equal(pos,bytes.length);verify('Movimenti.bytes',bytes)
  console.log({constants,variable:rows.length*columns-constants,dense:24+count*columns*rows.length*4,packed:bytes.length})
}
async function run(){
  motions()
  fs.mkdirSync(out,{recursive:true})
  const paths=fs.readdirSync(base,{recursive:true}).filter(p=>fs.statSync(base+p).isFile()).sort()
  // Filter the full painting once, then cut. Independent Lanczos kernels disagree at the join.
  const west=await sharp(base+'Art/Facciata0.png').extract({left:0,top:0,width:1920,height:2160}).png().toBuffer()
  const east=await sharp(base+'Art/Facciata1.png').extract({left:4,top:0,width:1920,height:2160}).png().toBuffer()
  const both=await sharp({create:{width:3840,height:2160,channels:3,background:'#000'}})
    .composite([{input:west,left:0,top:0},{input:east,left:1920,top:0}]).png().toBuffer()
  const full=await sharp(both).removeAlpha().resize(1920,1080,{kernel:'lanczos3'}).png().toBuffer()
  let memory=0
  for(const path of paths){
    if(!path.endsWith('.png'))continue
    const input=sharp(base+path),{width,height}=await input.metadata()
    memory+=width*height*(path.includes('Atlante')?4:3)
    fs.mkdirSync(out+'Art/',{recursive:true})
    if(path.includes('Facciata'))await sharp(full).extract({left:path.endsWith('0.png')?0:958,top:0,width:962,height:1080}).png().toFile(out+path)
    else await input.resize(width/2,height/2,{kernel:'lanczos3'}).png().toFile(out+path)
  }
  const alpha=async root=>sharp(root+'Art/Atlante.png').extractChannel('alpha').raw().toBuffer()
  const a=await alpha(base),b=await alpha(out)
  let before=0,after=0,rectangles=0
  for(const item of data.items){
    if(item.kind!=='still')continue
    const {w,h,u,v}=item,rects=[],nx=Math.ceil(w/32),ny=Math.ceil(h/32)
    const grid=new Uint8Array(nx*ny),visited=new Uint8Array(w*h)
    // An FHD pixel covers 2x2 source pixels. Test both alpha planes independently.
    const active=(x,y)=>a[(v+y)*data.width+u+x]||b[((v+y)>>1)*(data.width/2)+((u+x)>>1)]
    for(let y=0;y<h;y++)for(let x=0;x<w;x++)if(active(x,y)){
      for(let j=Math.max(0,(y-4)>>5);j<=Math.min(ny-1,(y+4)>>5);j++)
        for(let i=Math.max(0,(x-4)>>5);i<=Math.min(nx-1,(x+4)>>5);i++)grid[j*nx+i]=1
    }
    for(let j=0;j<ny;j++)for(let i=0;i<nx;){
      if(!grid[j*nx+i]){i++;continue}
      const x=i*32,y=j*32
      while(i<nx&&grid[j*nx+i])i++
      const r=Math.min(w,i*32),bottom=Math.min(h,y+32)
      const prev=rects.find(box=>box.x===x&&box.r===r&&box.b===y)
      if(prev)prev.b=bottom
      else rects.push({x,y,r,b:bottom})
    }
    for(const box of rects)for(let y=box.y;y<box.b;y++)for(let x=box.x;x<box.r;x++){
      assert.equal(visited[y*w+x]++,0);after++
    }
    for(let y=0;y<h;y++)for(let x=0;x<w;x++)if(active(x,y)){
      for(let j=Math.max(0,y-4);j<Math.min(h,y+5);j++){
        assert(visited[j*w+Math.max(0,x-4)]&&visited[j*w+Math.min(w-1,x+4)])
      }
    }
    item.boxes=rects;before+=w*h;rectangles+=rects.length
  }
  verify('Scena.json',Buffer.from(JSON.stringify(data)+'\n'))
  for(const path of paths)if(!path.endsWith('.png')){
    fs.mkdirSync(require('node:path').dirname(out+path),{recursive:true})
    fs.copyFileSync(base+path,out+path)
    assert(fs.readFileSync(base+path).equals(fs.readFileSync(out+path)))
  }
  assert.deepEqual(fs.readdirSync(out,{recursive:true}).filter(p=>fs.statSync(out+p).isFile()).sort(),paths)
  const hash=crypto.createHash('sha256')
  paths.forEach(p=>hash.update(p+'\0').update(crypto.createHash('sha256').update(fs.readFileSync(out+p)).digest()))
  console.log({before,after,rectangles,bytes4K:memory,bytesHD:memory/4,files:paths.length,sha256:hash.digest('hex')})
}
run().catch(e=>{console.error(e);process.exitCode=1})
