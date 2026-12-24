// Connected Site adapter. Only through the Site dispatch, only to the owner's deployment.
// No visitor session. Service access is obtained at runtime and never persisted.
(async function b17Service(tools){
  const project_id="appgprj_6b2a20f6ba848191b285d474b466d9cd"
  const site=(await tools.mcp__codex_apps__sites_get_site({project_id})).structuredContent
  if(!site?.siwc_bypass_bearer_token||site.current_user_role!=="owner"||site.status!=="active"||
     site.access_mode!=="custom"||site.access_policy?.revision!==1)throw Error("Check Site access before running B17")
  const request=async(body=null)=>{
    if(site.current_live_url!=="https://kings-merchant-mvp5-workspace.ceruleandart.chatgpt.site")throw Error("site")
    const a=await tools.exec_command({cmd:`python3 -u -c 'import json,sys,urllib.request as u,urllib.error as e
class No(u.HTTPRedirectHandler):
 def redirect_request(self,*a): return None
import termios
a=termios.tcgetattr(0); a[3] &= ~termios.ECHO;termios.tcsetattr(0,termios.TCSANOW,a)
print("Ready")
v=json.loads(input());op=u.build_opener(No)
try:
 b=op.open(u.Request(v["url"],headers={"OAI-Sites-Authorization":"Bearer "+v["token"],"Content-Type":"application/json","Accept":"application/json","X-B17-Delivery":"1"},data=json.dumps(v["data"]).encode() if v["data"] else None),timeout=30)
 r=json.load(b)

 print(json.dumps(r))
except e.HTTPError as ex:print(ex.code)
'`,tty:true,yield_time_ms:1000})
    if(!a.output.includes("Ready"))throw Error("Stdin unavailable")
    let res=await tools.write_stdin({session_id:a.session_id,
      chars:JSON.stringify({url:site.current_live_url+"/api/b17-sync",token:site.siwc_bypass_bearer_token,data:body})+"\n",
      yield_time_ms:12000})
    let data=res.output
    while(res.session_id){
      res=await tools.write_stdin({session_id:res.session_id,chars:"",yield_time_ms:18000})
      data+=res.output
    }
    let r
    try{r=JSON.parse(data.trim())}catch{throw Error("B17 delivery endpoint unavailable")}
    if(r.location!=="B17")throw Error("Server B17: "+(typeof r==="number"?r:"invalid receipt"))
    return r
  }
  return {readStatus:()=>request(),receipt:entry=>request(entry)}
})
