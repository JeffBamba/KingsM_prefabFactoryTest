// Maschere nella griglia nativa del Master. Solo pixel delle tavole approvate.
const local=require('node:module').createRequire(require('node:path').resolve('Tools/B17/package.json'))
const fs=require('fs'),sharp=local('sharp'),{createCanvas,Path2D,loadImage}=local('@napi-rs/canvas')
const out='Assets/FactoryTests/Locations/B06/',src='SourceArt/B06/'
const cuts=[
[1560,1200,0,0,580,382,'M349 72 Q350 67 368 64 Q373 35 405 45 Q421 34 431 44 L434 49 421 63 Q461 77 411 87 L411 96 422 110 445 120 465 133 472 128 468 94 461 91 Q479 84 483 72 Q484 59 469 65 L471 76 Q450 81 466 61 Q485 49 492 67 Q498 83 475 91 L479 126 486 135 485 145 493 171 500 198 510 224 532 295 495 305 498 346 487 347 481 306 473 307 473 343 Q459 357 442 346 L441 337 457 323 452 290 443 274 430 285 422 286 420 340 Q395 349 369 344 L369 334 389 326 390 315 385 279 375 276 379 211 385 171 362 179 354 171 341 167 330 164 Q327 159 337 155 L342 151 344 155 359 155 374 145 377 129 391 114 393 106 383 113 372 112 377 104 374 100 380 92 379 84 Q347 83 349 72Z'],
[2100,1020,590,0,408,542,'M158 110 L305 96 337 122 313 151 229 157 228 184 259 187 Q271 193 259 203 Q272 207 260 219 Q273 231 257 241 L228 238 225 454 186 471 190 234 109 229 81 205 110 180 190 183 190 163 161 164 156 158 162 150 157 145 163 139 156 136 162 130 156 125Z'],
[210,960,0,385,406,240,'M118 33 L131 28 Q136 4 151 25 L158 29 147 32 148 40 143 44 156 72 165 68 167 48 Q175 35 182 50 L179 54 Q173 39 170 56 L166 145 163 145 165 78 151 84 158 127 148 129 148 149 155 158 139 160 136 131 128 131 124 148 129 157 114 161 116 130 106 127 114 94 107 81 115 56 127 45Z'],
[210,960,410,385,115,180,'M20 120 Q26 88 60 99 L78 99 Q87 78 101 110 L95 113 85 109 80 134 81 154 76 155 70 134 65 153 61 153 63 137 38 134 34 150 38 153 32 152 30 134 26 148 29 152 23 151 25 128Z'],
[390,1045,0,630,210,145,'M3 42 Q9 5 38 15 L52 17 Q61 3 75 31 L69 35 61 30 51 49 52 62 44 61 40 49 26 48 20 61 13 61 16 48 10 46 7 61 3 61Z M78 57 Q87 33 126 42 Q138 27 150 55 L145 58 135 55 125 73 125 88 110 87 108 73 99 68 94 73Z M24 90 Q33 47 77 60 Q93 47 104 73 L99 78 90 76 80 94 82 117 75 116 71 96 67 116 61 115 62 99 42 98 37 112 33 112 35 96 28 111 25 110 28 94Z M125 102 Q135 62 179 76 Q193 64 203 94 L198 97 188 93 180 107 182 131 176 130 173 109 165 130 161 129 164 111 144 111 141 126 136 126 137 108 130 126 126 126 129 106Z']
]
;(async()=>{
let master=await loadImage(await sharp(src+'b06.avif').png().toBuffer())
let a=createCanvas(1024,1024),g=a.getContext('2d')
for(let [x,y,l,t,w,h,path] of cuts){
 g.save();g.translate(l,t);g.clip(new Path2D(path));g.drawImage(master,-x,-y);g.restore()
}
fs.writeFileSync(out+'Figure.png',a.toBuffer('image/png'))
const faces=JSON.parse(fs.readFileSync(src+'mesh.json'));let F=870*3840/1182,C=1080-29.5*3840/1182
let data=faces.map(([name,...v])=>({name,p:v.map(([x,z,y])=>({x:x,y:y-1050/870+(1080-C)*z/F,z}))}))
fs.writeFileSync(out+'Volumi.json',JSON.stringify({faces:data}))
console.log(data.length,new Set(data.map(f=>f.name)))
const original=await sharp(src+'fondo.webp').removeAlpha().png().toBuffer()
const rgb=p=>sharp(p).removeAlpha().raw().toBuffer()
if(!(await rgb(src+'fondo.webp')).equals(await rgb(original)))throw Error('Fondo diverso')
fs.mkdirSync('Temp',{recursive:true});let bg=await loadImage(original),b=createCanvas(3840,2160),c=b.getContext('2d')
c.drawImage(bg,0,0)
for(let [x,y,l,t,w,h] of cuts)c.drawImage(a,l,t,w,h,x,y,w,h)
for(let [name,left,top,width,height] of [['dialogo',1560,1200,580,382],['gregge',210,960,406,240],['direzioni',2100,1020,408,542]])await sharp(b.toBuffer('image/png')).extract({left,top,width,height}).toFile('Temp/'+name+'.png')
})()
