// Only the historical FHD tools need this snapshot. Never import it into Unity.
const {execFileSync}=require('node:child_process')
const fs=require('node:fs'),path=require('node:path')
module.exports=function stage(code){
  const root=path.resolve(__dirname,'..')
  const dir=execFileSync(process.platform==='win32'?'python':'python3',
    [path.join(__dirname,'legacy.py'),code],{cwd:root,encoding:'utf8'}).trim()
  if(path.dirname(dir)!==path.join(root,'Temp') || !path.basename(dir).startsWith(code+'-legacy-'))
    throw Error('Unexpected temporary folder')
  process.once('exit',()=>fs.rmSync(dir,{recursive:true,force:true}))
  return dir
}
