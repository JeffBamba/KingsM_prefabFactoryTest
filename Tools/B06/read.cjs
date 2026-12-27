// Cache locale di decodifica per Unity Editor. Nessuna risorsa generata in Assets.
const fs=require('node:fs'),crypto=require('node:crypto'),path=require('node:path')
const sharp=require(require.resolve('sharp',{paths:[__dirname,path.resolve('Tools/B17')]}))
const original=fs.readFileSync('SourceArt/B06/fondo.webp')
if(crypto.createHash('sha256').update(original).digest('hex')!=='0ed5c455bf9e71e0b0f95ea3349366f85469b1fd0142b0af18e1ec6031de1db1')throw Error('Sorgente diversa')
;(async()=>{
 const pixels=await sharp(original).removeAlpha().raw().toBuffer()
 if(pixels.length!==3840*2160*3)throw Error('Risoluzione non valida')
 const file=await sharp(original).removeAlpha().png().toBuffer()
 if(!pixels.equals(await sharp(file).removeAlpha().raw().toBuffer()))throw Error('Pixel non coincidenti')
 fs.mkdirSync('Library/B06',{recursive:true})
 fs.writeFileSync('Library/B06/0ed5c455.png',file)
})()
