'use strict'
const {test}=require('node:test')
const assert=require('node:assert/strict')
const {selection,gitTree,pixels}=require('./sync.cjs')
const initial='221fb8b14645a0c721b36722f2eab71085183f808843a30633a34a685b598c92'
const status={location:'B17',revision:initial,approval:0,stage:'waiting'}
test('An exact approved snapshot is required',()=>{
  selection(status,initial)
  for(const entry of [{location:'B03'},{stage:'review'},{approval:null},{revision:'f'.repeat(64)}]){
    assert.throws(()=>selection({...status,...entry},initial))
  }
})
test('Git tree sorting and object headers match Git',()=>{
  assert.equal(gitTree({}),'4b825dc642cb6eb9a060e54bf8d69288fbee4904')
  const map={'a/z':'1'.repeat(40),'a.meta':'2'.repeat(40),'a/z.meta':'3'.repeat(40)}
  assert.equal(gitTree(map),gitTree(Object.fromEntries(Object.entries(map).reverse())))
  assert.notEqual(gitTree(map),gitTree({...map,extra:'3'.repeat(40)}))
})
test('RGB differences are measured. Alpha changes require review.',async()=>{
  const sharp=require('sharp')
  const image=(r,a)=>sharp(Buffer.from([r,0,0,a]),{raw:{width:1,height:1,channels:4}}).png().toBuffer()
  const original=await image(0,255)
  assert.deepEqual(await pixels(original,original,true),{changed:0,peak:0})
  assert.deepEqual(await pixels(original,await image(32,255),true),{changed:1,peak:32})
  await assert.rejects(pixels(original,await image(32,0),true),/alpha/)
})
test('An inactive, unapproved or current job never reaches GitHub',async()=>{
  const vm=require('node:vm'),fs=require('node:fs')
  const fn=vm.runInNewContext(fs.readFileSync(__dirname+'/bridge.js','utf8'))
  for(const [stage,expected] of [['review','review'],['game','current']]){
    const result=await fn({mode:'deliver',readStatus:async()=>({...status,stage})})
    assert.equal(result.status,expected)
  }
})
