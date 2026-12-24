'use strict'
// Plan approved B17 texture updates without modifying a checkout or accessing the network.
// Usage: node Tools/B17/sync.cjs <site git checkout> <snapshot.json> <plan.json>
const fs=require('node:fs'),path=require('node:path'),assert=require('node:assert/strict')
const {execFileSync:exec}=require('node:child_process'),crypto=require('node:crypto')
const sharp=require('sharp')
const root=path.resolve(__dirname,'../..')
const prod='Assets/B17/',test='Assets/FactoryTests/B17/',sources='SourceArt/B17/',tools='Tools/B17/'
const name='com.kingsmerchant.location.b17',pkg='KingsMarchant/Packages/'+name+'/'
const art=['Art/Atlante0.png','Art/Sala.png'],textures=[...art,'Art/PrimoPiano.png']
const generated=[...art.map(p=>prod+p),prod+'Data/Movimenti.bytes',prod+'Data/Proiezione.bytes',
  test+'Art/Master.png',test+'Art/MascheraHUD.png']
const writable=[...art.map(p=>prod+p),test+'Art/Master.png']
const b17=p=>p.startsWith(prod)||p.startsWith(test)||p.startsWith(sources)
const read=f=>fs.readFileSync(f),load=f=>JSON.parse(read(f))
function write(file,data){fs.mkdirSync(path.dirname(file),{recursive:true});fs.writeFileSync(file,data)}
function sha(data){return crypto.createHash('sha256').update(data).digest('hex')}
const gitId=(type,buf)=>crypto.createHash('sha1').update(type+' '+buf.length+'\0').update(buf).digest('hex')
const blob=f=>gitId('blob',read(f))
function gitTree(map){
  const groups=new Map(),entries=[]
  for(const [p,id] of Object.entries(map)){
    const slash=p.indexOf('/')
    if(slash<0)entries.push([p,'100644',id])
    else{
      const k=p.slice(0,slash)
      if(!groups.has(k))groups.set(k,{})
      groups.get(k)[p.slice(slash+1)]=id
    }
  }
  for(const [k,v] of groups)entries.push([k+'/','40000',gitTree(v)])
  const records=entries.sort((a,b)=>Buffer.compare(Buffer.from(a[0]),Buffer.from(b[0])))
    .flatMap(([k,m,h])=>[Buffer.from(m+' '+k.replace(/\/$/,'')+'\0'),Buffer.from(h,'hex')])
  return gitId('tree',Buffer.concat(records))
}
function files(dir){
  return fs.readdirSync(dir,{recursive:true}).map(p=>p.split(path.sep).join('/')).filter(p=>fs.lstatSync(path.join(dir,p)).isFile()).sort()
}
const objectId=/^[a-f0-9]{40}$/
const pinned='98dd7067633dd81645cda915ef72d29be41ea3e171a8f5bd1c1893207d19ca97'
function revision(site,commit,paths,dest){
  assert.match(commit,objectId)
  // Obtain immutable Git blobs, not an edited working directory or a web thumbnail.
  const list=paths.map(p=>{
    const b=exec('git',['-C',site,'cat-file','blob',commit+':'+p],{maxBuffer:32000000})
    const destFile=p.startsWith('app/')?p:sources+p.slice(7)
    write(path.join(dest,destFile),b)
    return [p,sha(b)]
  })
  return sha(JSON.stringify(list))
}
function call(cwd,command,...args){
  const out=exec(command,args,{cwd,encoding:'utf8',maxBuffer:2000000,
    stdio:['ignore','pipe','inherit'],env:{...process.env,PYTHONDONTWRITEBYTECODE:'1'}})
  return out.trim().split(/\r?\n/)
}
function preflight(dir,version){
  const node=process.execPath
  const lines=call(dir,node,tools+'export.cjs',dir)
  const tmp=lines.find(s=>s.startsWith('Output ')).slice(7)
  const assets=files(tmp+'/Assets').map(p=>'Assets/'+p)
  assert.deepEqual(assets,[...generated].sort(),'rig: unexpected output')
  for(const p of generated)fs.copyFileSync(path.join(tmp,p),path.join(dir,p))
  const manifest=path.join(dir,prod,'package.json'),m=load(manifest)
  assert.equal(m.name,name)
  if(m.version!==version)write(manifest,JSON.stringify({...m,version},null,2)+'\n')
  const result=call(dir,'python3',tools+'verify.py')
  assert(result.some(s=>s.includes('OK Test_field')))
  const game=call(dir,node,tools+'build-fhd.cjs').find(p=>p.endsWith(name))
  assert(game&&path.isAbsolute(game)&&game.startsWith(dir+path.sep),'FHD export')
  const list=files(game)
  assert.equal(list.length,41)
  const ids=Object.fromEntries(list.map(p=>[p,blob(path.join(game,p))]))
  return {dir,game,ids,tree:gitTree(ids)}
}
function selection(status,rev){
  assert.equal(status.location,'B17')
  assert.match(rev,/^[a-f0-9]{64}$/)
  assert.equal(status.revision,rev,'conflict: published revision mismatch')
  assert(Number.isSafeInteger(status.approval)&&status.approval>=0,'conflict: approval missing')
  assert(['waiting','factory','game','blocked'].includes(status.stage),'conflict: not approved')
}
async function pixels(a,b,checkAlpha){
  const decode=f=>sharp(f).ensureAlpha().raw().toBuffer({resolveWithObject:true})
  const [before,after]=await Promise.all([decode(a),decode(b)])
  assert.equal(before.info.width,after.info.width);assert.equal(before.info.height,after.info.height)
  let changed=0,peak=0
  for(let i=0;i<before.data.length;i+=4){
    const x=before.data,y=after.data
    if(checkAlpha&&x[i+3]!==y[i+3])throw Error('rig: alpha changed')
    if(!x[i+3]&&!y[i+3])continue
    const d=Math.max(Math.abs(x[i]-y[i]),Math.abs(x[i+1]-y[i+1]),Math.abs(x[i+2]-y[i+2]))
    if(d>0){changed++;if(d>peak)peak=d}
  }
  return {changed,peak}
}
async function run(site,snap,file){
  const base=load(path.join(root,tools,'delivery.json')),state=snap.status
  const inv=read(path.join(site,'scripts/b17/inputs.json'))
  assert.equal(sha(inv),pinned,'rig: unreviewed source inventory')
  const paths=JSON.parse(inv).sort()
  assert.equal(paths.length,133)
  const old=snap.factory,game=snap.game
  assert.equal(gitTree(game),snap.tree,'conflict: incomplete game inventory')
  const temp=path.join(root,'Temp');fs.mkdirSync(temp,{recursive:true})
  const stage=fs.mkdtempSync(path.join(temp,'B17-sync-'))
  const template=Object.keys(old).filter(p=>(b17(p)&&(!p.startsWith(sources)||p===sources+'README.md')&&!generated.includes(p))||
    [prod.slice(0,-1)+'.meta',test.slice(0,-1)+'.meta','Assets/Scenes/Test_field.unity'].includes(p))
  function prepare(folder,commit){
    const dir=path.join(stage,folder)
    for(const p of [...template,...['export.cjs','verify.py','compact.cjs','build-fhd.cjs'].map(p=>tools+p)]){
      assert(!p.includes('..')&&!p.includes('\\'))
      const data=read(path.join(root,p))
      assert.equal(gitId('blob',data),old[p],'conflict: '+p);write(path.join(dir,p),data)
    }
    const rev=revision(site,commit,paths,dir)
    return {dir,rev}
  }
  const candidate=prepare('next',snap.siteCommit)
  selection(state,candidate.rev)
  const same=base.revision===candidate.rev
  if(!same)assert.equal(state.base?.tree,snap.tree,'conflict: last successful delivery')
  assert(snap.tree===base.tree||(same&&snap.tree===base.previousTree&&snap.tree===state.base?.tree),
    'conflict: game package has local changes')
  const current=same?candidate:prepare('prior',base.siteCommit)
  assert.equal(current.rev,base.revision,'conflict: old source not reproducible')
  const previous=preflight(current.dir,base.version)
  const all=Object.keys(old).filter(b17)
  for(const folder of [prod,test,sources]){
    const check=files(path.join(current.dir,folder)).map(p=>folder+p)
    assert.deepEqual(check,all.filter(p=>p.startsWith(folder)).sort(),'conflict: missing or extra Factory file')
  }
  for(const p of all)assert.equal(blob(path.join(current.dir,p)),old[p],'conflict: Factory drift in '+p)
  assert.equal(previous.tree,base.tree,'conflict: old export drift')
  assert.match(base.version,/^0\.5\.\d+$/)
  const version=same?base.version:'0.5.'+(Number(base.version.split('.')[2])+1)
  const src=all.filter(p=>p.startsWith(sources)&&blob(path.join(candidate.dir,p))!==old[p])
  if(!same){
    if(!src.length||src.some(p=>!/\.(png|webp|avif)$/i.test(p)||p.endsWith('/uv.png')))throw Error('rig: structural change')
    for(const p of src){
      const a=await sharp(path.join(previous.dir,p)).metadata(),b=await sharp(path.join(candidate.dir,p)).metadata()
      assert.deepEqual([a.width,a.height,a.format,a.hasAlpha],[b.width,b.height,b.format,b.hasAlpha],'rig: '+p)
    }
  }
  const out=same?previous:preflight(candidate.dir,version)
  assert.deepEqual(Object.keys(out.ids).sort(),Object.keys(game).sort(),'conflict: game files')
  const factoryFiles=same?[]:all.filter(p=>blob(path.join(out.dir,p))!==old[p])
  const gameFiles=Object.keys(out.ids).filter(p=>out.ids[p]!==game[p])
  for(const p of factoryFiles)assert([...src,...writable,prod+'package.json'].includes(p),'rig: '+p)
  for(const p of gameFiles)assert([...textures,'package.json'].includes(p),'rig: '+p)
  const changes={}
  if(!same){
    for(const p of textures)if(out.ids[p]!==previous.ids[p])
      changes[p]=await pixels(path.join(previous.game,p),path.join(out.game,p),true)
    if(!Object.values(changes).some(x=>x.changed&&x.peak>0))throw Error('layers: no visible RGB delta in the game')
    // An AVIF re-encode alone can change guest crops. A room retouch must affect the room.
    if(src.some(p=>/\/4k\/(vuoto\.avif|retro\.webp)$/.test(p))&&!changes['Art/Sala.png']?.changed)
      throw Error('layers: room unchanged')
    if(src.some(p=>p.endsWith('/4k/arredi.avif'))&&!['Art/Atlante0.png','Art/PrimoPiano.png'].some(p=>changes[p]?.changed))
      throw Error('layers: props unchanged')
    if(src.includes(sources+'uhd/b17.avif')&&!src.some(p=>/\/4k\/(vuoto|arredi|scena|retro)\./.test(p)))
      throw Error('layers: master only, provide the matching runtime layer')
  }
  const delivery=same?base:{revision:candidate.rev,siteCommit:snap.siteCommit,version,tree:out.tree,previousTree:base.tree}
  if(!same){
    write(path.join(out.dir,tools+'delivery.json'),JSON.stringify(delivery,null,2)+'\n')
    factoryFiles.push(tools+'delivery.json')
  }
  if(gameFiles.length)assert(gameFiles.includes('package.json')&&gameFiles.some(p=>textures.includes(p)))
  const spec=(p,f)=>({path:p,file:f,sha:blob(f),bytes:fs.statSync(f).size})
  const plan={delivery,changes,factory:factoryFiles.map(p=>spec(p,path.join(out.dir,p))),
    game:gameFiles.map(p=>spec(pkg+p,path.join(out.game,p))),packageDir:out.game}
  write(file,JSON.stringify(plan,null,2)+'\n')
  console.log(JSON.stringify({version,revision:candidate.rev,tree:out.tree,sources:src.length,changes,
    factory:factoryFiles.length,game:gameFiles.length,files:Object.keys(out.ids).length}))
}
module.exports={selection,gitTree,pixels,run}
if(require.main===module){
  const [site,snap,file]=process.argv.slice(2)
  if(!file||fs.existsSync(file))throw Error('Use an unused output path')
  run(path.resolve(site),load(snap),file).catch(e=>{console.error(e.message);process.exitCode=1})
}
