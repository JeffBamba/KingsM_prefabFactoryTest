// From repository root after build-fhd.cjs. No writes.
const pkg=require('../../Assets/B05/package.json')
const output='Temp/B05-FullHD-'+pkg.version+'/'+pkg.name+'/'
const fs=require('node:fs'),sharp=require('sharp'),assert=require('node:assert/strict'),crypto=require('node:crypto')
const legacy=require('../legacy.cjs')('B05')+'/'
const prefab=legacy+'Assets/B05/Prefabs/B05_Facciata.prefab',scene=legacy+'Assets/FactoryTests/B05/Editor/Facciata.prefab'
const guid=new Map(),read=p=>fs.readFileSync(p,'utf8')
function verifyLinks(){
  for(const p of [legacy+'Assets/B05',legacy+'Assets/FactoryTests/B05']){
    const files=[p,...fs.readdirSync(p,{recursive:true}).map(f=>p+'/'+f)]
    for(const f of files.filter(x=>!x.endsWith('.meta'))){
      const meta=read(f+'.meta'),id=meta.match(/^guid: ([a-f0-9]{32})$/m)[1]
      assert(!guid.has(id));guid.set(id,f)
      if(f.endsWith('.png'))for(const tag of ['enableMipMap: 0','maxTextureSize: 4096','textureCompression: 0','nPOTScale: 0','isReadable: 0'])assert(meta.includes(tag),f)
    }
  }
  for(const p of [prefab,scene]){
    const text=read(p),list=[...text.matchAll(/^--- !u!\d+ &(\d+)/gm)].map(m=>m[1])
    const ids=new Set(list);assert.equal(ids.size,list.length)
    for(const [,id] of text.matchAll(/\{fileID: (\d+)\}/g))assert(id==='0'||ids.has(id),'Internal reference '+id)
    for(const [,id] of text.matchAll(/guid: ([a-f0-9]{32})/g)){
      if(p===scene&&(id.startsWith('00000000')||id==='a79441f348de89743a2939f4d699eac1'))continue
      assert(guid.has(id),id)
      if(p===prefab)assert(guid.get(id).startsWith(legacy+'Assets/B05/'))
    }
  }
  assert.equal((read(scene).match(/^PrefabInstance:/gm)||[]).length,1)
  assert.equal(guid.get(read(scene).match(/m_SourcePrefab: .+guid: (\w+)/)[1]),prefab)
  assert(read(scene).includes('m_RenderPostProcessing: 0'))
  assert(!/B17|Camera:|AudioListener:|Canvas:|FactoryTests/.test(read(prefab)))
  for(const f of fs.readdirSync('Assets/B05/Runtime').filter(x=>x.endsWith('.cs')))
    assert(!/UnityEditor|InputSystem|B17|SceneManager|Resources\.Load/.test(read('Assets/B05/Runtime/'+f)))
  console.log('GUIDs, isolation and linked comparison OK',guid.size)
}
async function run(){
  verifyLinks()
  const src='SourceArt/B05/',master=legacy+'Assets/FactoryTests/B05/Art/'
  for(const asset of require('../../SourceArt/B05/index.json').files)
    assert.equal(crypto.createHash('sha256').update(fs.readFileSync(src+asset.path)).digest('hex'),asset.sha256)
  const expected=await sharp(src+'uhd/b05.avif').composite([{input:src+'pareri/b05.webp'}]).raw().toBuffer({resolveWithObject:true})
  const channels=expected.info.channels
  const {width,height}=expected.info;assert.equal(width,3840);assert.equal(height,2160)
  for(const base of [master+'Master','Assets/B05/Art/Facciata',output+'Art/Facciata']){
    const halves=await Promise.all([0,1].map(n=>sharp(base+n+'.png').removeAlpha().raw().toBuffer({resolveWithObject:true})))
    const w=halves[0].info.width,h=halves[0].info.height
    const factor=base.startsWith('Temp/')?2:1,overlap=8/factor
    console.log(base,w,h)
    assert.equal(w,1924/factor);assert.equal(h,2160/factor)
    for(let y=0;y<h;y++){
      // Require bit identity across the entire overlap.
      for(let j=0;j<overlap;j++)for(let c=0;c<3;c++)
        assert(Math.abs(halves[0].data[((y+1)*w-overlap+j)*3+c]-halves[1].data[(y*w+j)*3+c])===0)
      if(base===master+'Master')for(let x=0;x<width;x++){
        const side=x<1920?0:1,index=3*(y*w+x-side*1916)
        for(let c=0;c<3;c++)if(halves[side].data[index+c]!==expected.data[channels*(y*width+x)+c])throw Error('Master mismatch')
      }
    }
  }
  const layout=require('../../Assets/B05/Data/Scena.json')
  for(const r of layout.items){
    assert(r.u>=8&&r.v>=8&&r.u+r.w<=layout.width-8&&r.v+r.h<=layout.height-8)
    for(const s of layout.items)if(r!==s)assert(r.u+r.w+16<=s.u||s.u+s.w+16<=r.u||r.v+r.h+16<=s.v||s.v+s.h+16<=r.v)
  }
  for(const [w,h] of [[1920,1080],[3840,2160],[5120,1440],[1366,768],[1080,1920]]){
    const scale=Math.min(w/1280,h/720)
    const f=870*1280*scale/1182
    for(const z of [7.2,8.1,10.6,14])for(const x of [0,1613,1920,3840]){
      const world=(x-1920)*z/(870*3840/1182)
      const pixel=w/2+f*world/z
      assert(Math.abs(pixel-((w-1280*scale)*.5+x*scale/3))<1e-6)
    }
  }
  console.log('Master 4K, left/right seam, sources, UV padding and fixed gate OK')
}
run().catch(e=>{console.error(e);process.exitCode=1})
