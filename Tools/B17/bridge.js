// King's Merchant. Adapter for the connected GitHub tools. No tokens or HTTP callbacks.
// Evaluate as a function expression from its pinned Git blob, after reviewing the adapter.
// Pass a fresh, restricted Site read/receipt callback. The default has no write access.
(async function b17({tools,site,readStatus,receipt,mode='check'}){
  const assert=(ok,msg)=>{if(!ok)throw Error(msg)}
  assert(['check','deliver'].includes(mode),'Unsupported mode')
  const factory='JeffBamba/KingsM_prefabFactoryTest',game='JeffBamba/kingsmarchant'
  const prefix='KingsMarchant/Packages/com.kingsmerchant.location.b17/'
  const branches={[factory]:'codex/b17-taverna',[game]:'codex/b17-integration-test'}
  const fixed={
    'build-fhd.cjs':'adfce2e50cdeafc6b6e17d2b4ee19dd1f324f670',
    'compact.cjs':'032cfacdb0cf6b486a395cb218eeade627aa8fa4',
    'export.cjs':'466aff07709d44725a416e6765d09c35c06efbb4',
    'verify.py':'6267e37c42731d7e9fff1b010d1016c979bb231d',
    'sync.cjs':'e2f93248cc38777aa7f0021aba73fcbc0f66f396'
  }
  const id=v=>{assert(/^[a-f0-9]{40}$/.test(v),'Invalid Git id');return v}
  const safe=p=>{assert(/^[A-Za-z0-9_./-]+$/.test(p)&&!p.includes('..'),'Invalid path');return p}
  const command=async(cmd,max=4000)=>{
    let res=await tools.exec_command({cmd,max_output_tokens:max,yield_time_ms:25000}),data=res.output
    while(res.session_id){
      res=await tools.write_stdin({session_id:res.session_id,chars:'',max_output_tokens:max,yield_time_ms:25000})
      data+=res.output
    }
    assert(res.exit_code===0,data.slice(-900))
    return data
  }
  const get=async(repo,url)=>{
    const data=await tools.mcp__codex_apps__github_fetch({url:'https://api.github.com/repos/'+repo+'/git/'+url})
    assert(!data.isError,'GitHub read '+url)
    return JSON.parse((data.structuredContent??JSON.parse(data.content[0].text)).content)
  }
  const tip=async repo=>id((await tools.mcp__codex_apps__github_fetch_commit({
    repo_full_name:repo,commit_sha:branches[repo]})).structuredContent?.commit?.sha)
  const tree=async(repo,sha,recursive=false)=>{
    const r=await get(repo,'trees/'+id(sha)+(recursive?'?recursive=1':''))
    assert(!r.truncated&&r.tree,'Partial Git tree')
    return r.tree
  }
  const subtree=async(root)=>{
    let sha=root
    for(const dir of prefix.split('/').filter(Boolean))
      sha=id((await tree(game,sha)).find(x=>x.type==='tree'&&x.path===dir)?.sha)
    return sha
  }
  const inventory=async(repo,root)=>{
    const out={}
    for(const entry of await tree(repo,root,true)){
      if(entry.type==='tree')continue
      if(repo===factory&&!/^(Assets\/(B17[/.]|FactoryTests\/B17[/.]|Scenes\/Test_field\.unity$)|SourceArt\/B17\/|Tools\/B17\/[^/]+$)/.test(entry.path))continue
      assert(entry.type==='blob'&&['100644','100755'].includes(entry.mode),'Unexpected Git entry')
      out[safe(entry.path)]=id(entry.sha)
    }
    return out
  }
  const latest=await readStatus()
  if(latest.location!=='B17'||latest.approval==null||latest.stage==='review')return {status:'review'}
  if(latest.stage==='game'&&mode==='deliver')return {status:'current'}
  if(latest.stage==='blocked'&&mode==='deliver'&&['rig','layers'].includes(latest.last?.issue))
    return {status:'blocked',issue:latest.last.issue}
  for(const repository_full_name of [factory,game]){
    const repo=(await tools.mcp__codex_apps__github_get_repo({repository_full_name})).structuredContent
    assert(repo?.visibility==='private'&&repo?.permissions?.push,'Check access to '+repository_full_name)
  }
  assert(site.startsWith('/'),'Use the absolute Site checkout')
  const work=safe((await command('mktemp -d "$PWD/b17-task-XXXXXXXX"')).trim())
  const siteCommit=id((await command('git -C '+safe(site)+' rev-parse HEAD')).trim())
  const [fh,gh]=await Promise.all([tip(factory),tip(game)])
  const [fr,gr]=await Promise.all([get(factory,'commits/'+fh),get(game,'commits/'+gh)])
  const gtree=await subtree(gr.tree.sha)
  const [fac,gam]=await Promise.all([inventory(factory,fr.tree.sha),inventory(game,gtree)])
  const snapshot={status:latest,tree:gtree,siteCommit,factory:fac,game:gam}
  async function materialize(values,verify=true){
    const code='import json,sys,hashlib,pathlib\nfor name,(data,oid) in json.loads(sys.stdin.read()).items():\n b=data.encode();assert not oid or hashlib.sha1(("blob %d"%len(b)).encode()+bytes([0])+b).hexdigest()==oid,name\n p=pathlib.Path(name); p.parent.mkdir(parents=True,exist_ok=True);p.write_bytes(b)'
    for(const k of Object.keys(values))assert(!safe(k).startsWith('/')&&(!verify||id(values[k][1])),'Unsafe path')
    await command('cd '+work+" && python3 -c '"+code+"' <<'B17_FILE_DATA'\n"+JSON.stringify(values)+"\nB17_FILE_DATA")
  }
  const paths=Object.keys(fac).filter(p=>
    /^(Assets\/(B17[/.]|FactoryTests\/B17[/.]|Scenes\/Test_field\.unity$)|SourceArt\/B17\/README\.md$)/.test(p)&&!/\.(png|bytes)$/.test(p))
  for(const [key,oid] of Object.entries(fixed)){
    const p='Tools/B17/'+key
    assert(fac[p]===oid,'Exporter changed. Review '+p)
    paths.push(p)
  }
  paths.push('Tools/B17/delivery.json')
  for(let i=0;i<paths.length;i+=5){
    const values={}
    await Promise.all(paths.slice(i,i+5).map(async p=>{
      const sha=id(fac[p])
      const r=await tools.mcp__codex_apps__github_fetch_blob({repository_full_name:factory,blob_sha:sha})
      const content=r.structuredContent?.content
      assert(typeof content==='string','Cannot read '+p)
      values[p]=[content,sha]
    }))
    await materialize(values)
  }
  await materialize({'snapshot.json':[JSON.stringify(snapshot),null]},false)
  const check=async(seq)=>{
    const now=await readStatus()
    assert(now.location==='B17'&&now.revision===latest.revision&&now.approval===latest.approval&&
      now.seq===seq&&now.stage!=='review','Approval or delivery changed')
  }
  let plan
  try{
    await command('cd '+work+' && node Tools/B17/sync.cjs '+site+' snapshot.json plan.json')
    plan=JSON.parse(await command('cat '+work+'/plan.json',50000))
  }catch(error){
    const issue=String(error).match(/\b(layers|rig|conflict):/)?.[1]
    if(mode==='deliver'&&issue&&latest.stage!=='factory'&&latest.last?.issue!==issue){
      await check(latest.seq)
      await receipt({revision:latest.revision,approval:latest.approval,expected:latest.seq,stage:'blocked',issue,siteCommit})
    }
    throw error
  }
  const d=plan.delivery
  assert(d.revision===latest.revision&&id(d.tree)&&/^0\.5\.\d+$/.test(d.version),'Invalid candidate')
  const summary={revision:d.revision,tree:d.tree,version:d.version,changes:plan.changes,
    factory:plan.factory.map(x=>x.path),game:plan.game.map(x=>x.path),heads:[fh,gh]}
  // 600 KiB multiples keep base64 chunks aligned within the execution transport limit.
  async function content(entry){
    const f=safe(entry.file)
    assert(f.startsWith(work+'/Temp/')&&entry.bytes>0&&entry.bytes<=32000000,'Invalid artifact')
    const chunks=[]
    for(let i=0;i*614400<entry.bytes;i++){
      const data=await command('dd if='+f+' bs=614400 skip='+i+' count=1 status=none | base64 -w0',900000)
      assert(data.length===4*Math.ceil(Math.min(614400,entry.bytes-i*614400)/3),'Transfer truncated')
      chunks.push(data)
    }
    return chunks.join('')
  }
  const allowed=(repo,p)=>repo===factory?
    /^(SourceArt\/B17\/[\w./-]+\.(avif|png|webp)|Assets\/B17\/(Art\/(Sala|Atlante0)\.png|package\.json)|Assets\/FactoryTests\/B17\/Art\/Master\.png|Tools\/B17\/delivery\.json)$/.test(p):
    p.startsWith(prefix)&&/^(Art\/(Sala|Atlante0|PrimoPiano)\.png|package\.json)$/.test(p.slice(prefix.length))
  const verify=async(repo,root,entries)=>{
    if(repo===game)assert(await subtree(root)===d.tree,'Package tree verification failed')
    else{
      const data=await inventory(factory,root)
      const want={...fac,...Object.fromEntries(entries.map(e=>[e.path,e.sha]))}
      assert(Object.keys(data).length===Object.keys(want).length&&Object.keys(want).every(p=>want[p]===data[p]),'Factory readback failed')
    }
  }
  async function publish(repo,parent,root,entries,seq,expectedFactory){
    const elements=[]
    for(const e of entries){
      assert(allowed(repo,safe(e.path)),'Out of scope')
      const data=await content(e)
      if(mode==='check')continue
      const result=await tools.mcp__codex_apps__github_create_blob({repository_full_name:repo,content:data,encoding:'base64'})
      assert(result.structuredContent?.sha===id(e.sha),'Blob mismatch '+e.path)
      elements.push({type:'blob',mode:'100644',path:e.path,sha:e.sha})
    }
    if(mode==='check')return parent
    let final=parent
    if(elements.length){
      const treeSha=id((await tools.mcp__codex_apps__github_create_tree({repository_full_name:repo,
        base_tree_sha:root,tree_elements:elements})).structuredContent?.sha)
      await verify(repo,treeSha,entries)
      const message='B17 · '+d.version+' · '+d.revision.slice(0,12)+' · '+(repo===factory?'Master e livelli Unity 4K':'pacchetto Full HD di prova')+
        '\n\nSite: '+d.siteCommit+'\nB17: '+d.revision+'\nPackage: '+d.tree+(repo===game?'\nFactory: '+expectedFactory:'')
      final=id((await tools.mcp__codex_apps__github_create_commit({repository_full_name:repo,parent_sha:parent,tree_sha:treeSha,message})).structuredContent?.sha)
      assert(await tip(factory)===expectedFactory&&await tip(game)===gh,'Branch moved')
      await check(seq)
      const result=await tools.mcp__codex_apps__github_update_ref({repository_full_name:repo,
        branch_name:branches[repo],sha:final,expected_sha:parent,force:false})
      assert(result.structuredContent?.success,'Branch lease rejected')
    }
    assert(await tip(repo)===final,'Unexpected branch head')
    await verify(repo,(await get(repo,'commits/'+final)).tree.sha,entries)
    return final
  }
  await check(latest.seq)
  let seq=latest.seq
  const f=await publish(factory,fh,fr.tree.sha,plan.factory,seq,fh)
  const shared={revision:d.revision,approval:latest.approval,siteCommit:d.siteCommit,factory:f,tree:d.tree,version:d.version}
  if(mode==='deliver'){
    assert(await tip(game)===gh,'Game moved')
    if(latest.stage!=='factory'){
      await check(seq)
      const saved=await receipt({...shared,expected:seq,stage:'factory'})
      assert(saved.stage==='factory'&&saved.last.factory===f,'Factory receipt failed')
      seq=saved.seq
    }else assert(latest.last.factory===f&&latest.last.tree===d.tree,'Check partial delivery')
    await check(seq)
    assert(await tip(factory)===f,'Factory moved')
  }
  const g=await publish(game,gh,gr.tree.sha,plan.game,seq,f)
  if(mode==='deliver'){
    await check(seq)
    assert(await tip(factory)===f&&await tip(game)===g,'Readback moved')
    const saved=await receipt({...shared,expected:seq,stage:'game',game:g})
    assert(saved.stage==='game'&&saved.base?.game===g&&saved.base?.tree===d.tree,'Game receipt failed')
  }
  return {...summary,status:mode==='check'?'checked':'game',heads:[f,g]}
})
