'use strict';
// Run from the Factory. Never modify Assets, the site's source art or the game
// checkout. Produce a complete embedded package in a fresh directory under Temp.
const fs = require('node:fs');
const path = require('node:path');
const assert = require('node:assert/strict');
const sharp = require('sharp');
const {encode,contours}=require('./compact.cjs');
const shapes='Runtime/B17Contours.cs';

const root = path.resolve(__dirname, '../..');
const source = path.join(fs.existsSync(path.join(root,'Assets/B17/Prefabs/B17_Taverna.prefab')) ? root : require('../legacy.cjs')('B17'), 'Assets/B17');
const name = 'com.kingsmerchant.location.b17';
const guid = '8f941cce2a1f4fa596c75537638cf451';
const png = { compressionLevel: 9, adaptiveFiltering: true };
const size = { width: 1920, height: 960, channels: 4 };
const read = f => fs.readFileSync(path.join(source, f));
const table = read('Data/Movimenti.bytes');
const number = index => table.readFloatLE(index * 4);
const put = (index, v) => table.writeFloatLE(v, index * 4);
const pad = 2;
const foreground = 70;
const srcAtlas = 'Art/Atlante0.png', srcRoom = 'Art/Sala.png', front = 'Art/PrimoPiano.png';
const prefab = 'Prefabs/B17_Taverna.prefab';

function files(dir) {
  return fs.readdirSync(dir,{recursive:true}).filter(p => fs.statSync(path.join(dir,p)).isFile())
    .map(p => p.split(path.sep).join('/')).sort();
}

// Placement by decreasing perimeter, then highest available row and leftmost
// free space. Padding belongs to the individual tile, never to its neighbour.
function pack(tiles) {
  let free = [{x:0, y:0, w:size.width, h:size.height}];
  for (const t of tiles.sort((a,b)=>(b.dw+b.dh)-(a.dw+a.dh) || a.id-b.id)) {
    const w=t.dw+2*pad, h=t.dh+2*pad;
    const fit=free.filter(r=>r.w>=w && r.h>=h).sort((a,b)=>a.y-b.y || a.x-b.x)[0];
    assert(fit, 'Atlas overflow at tile '+t.id);
    const {x,y}=fit;
    t.dx=x+pad; t.dy=y+pad;
    const next=[];
    for (const r of free) {
      const X=r.x+r.w, Y=r.y+r.h;
      if (X<=x || Y<=y || r.x>=x+w || r.y>=y+h) { next.push(r); continue; }
      if (r.x<x) next.push({...r,w:x-r.x});
      if (r.y<y) next.push({...r,h:y-r.y});
      if (X>x+w) next.push({...r,x:x+w,w:X-x-w});
      if (Y>y+h) next.push({...r,y:y+h,h:Y-y-h});
    }
    free=next.filter((a,i)=>!next.some((b,j)=>i!==j && a.x>=b.x && a.y>=b.y &&
      a.x+a.w<=b.x+b.w && a.y+a.h<=b.y+b.h && (i>j || a.w<b.w || a.h<b.h)));
  }
}

function importSettings(file) {
  const meta=read(file+'.meta').toString('utf8');
  assert.match(meta,/enableMipMap: 0/);
  assert.match(meta,/isReadable: 0/);
  assert.match(meta,/nPOTScale: 0/);
  assert.equal((meta.match(/maxTextureSize: 4096/g)||[]).length,2);
  return meta.replaceAll('maxTextureSize: 4096','maxTextureSize: 2048');
}

async function main() {
  const args=process.argv.slice(2);
  assert(args.length===0 || (args.length===2 && args[0]==='--verify'),
    'Usage: node Tools/B17/build-fhd.cjs [--verify path-to-embedded-package]');
  assert.equal(JSON.parse(read('package.json')).name,name);
  assert.deepEqual(Array.from({length:6},(_,i)=>number(i)),[0xB170,1,30,301,97,168]);
  const start=6+168*5;
  assert.equal(table.length,4*(start+301*97*11));
  const tiles=Array.from({length:168},(_,id)=>{
    const [page,x,y,w,h]=Array.from({length:5},(_,k)=>number(6+5*id+k));
    assert(page===0 && [x,y,w,h].every(Number.isInteger) && x>=0 && y>=0 &&
      w>0 && h>0 && x+w<=4088 && y+h<=2980,'Invalid source region '+id);
    return {id,x,y,w,h,dw:Math.ceil(w/2),dh:Math.ceil(h/2),dx:0,dy:0};
  });
  assert.deepEqual([tiles[foreground].w,tiles[foreground].h],[3840,738]);
  for (let frame=0;frame<301;frame++) for (let track=0;track<97;track++) {
    const id=number(start+(frame*97+track)*11);
    assert(Number.isInteger(id) && tiles[id] && (id===foreground)===(track===96),
      'Unexpected foreground assignment '+frame+'/'+track);
  }
  pack(tiles.filter(t=>t.id!==foreground));
  const room=await sharp(read(srcRoom)).metadata();
  const atlas=await sharp(read(srcAtlas)).ensureAlpha().raw().toBuffer({resolveWithObject:true});
  assert.deepEqual([room.width,room.height,atlas.info.width,atlas.info.height],[3840,2160,4088,2980]);
  const temp=path.join(root,'Temp');
  fs.mkdirSync(temp,{recursive:true});
  const dest=path.join(fs.mkdtempSync(path.join(temp,'B17-FullHD-')),name);
  const write=(file,value)=>{
    const target=path.join(dest,file);
    fs.mkdirSync(path.dirname(target),{recursive:true});
    fs.writeFileSync(target,value);
  };
  const replaced=new Set([shapes,srcRoom,srcAtlas,srcRoom+'.meta',srcAtlas+'.meta',prefab,'Data/Movimenti.bytes']);
  for (const file of files(source)) {
    if (replaced.has(file)) continue;
    assert(/^(package\.json(\.meta)?|(Art|Data|Prefabs|Runtime|Shaders)(\.meta|\/.+))$/.test(file),file);
    assert(!/\.(png|jpe?g|psd|webp|avif|tga|exr)$/i.test(file),'Unclassified artwork: '+file);
    write(file,read(file));
  }
  write(srcRoom,await sharp(read(srcRoom)).removeAlpha().resize(1920,1080,{kernel:'lanczos3'}).png(png).toBuffer());
  write(srcRoom+'.meta',importSettings(srcRoom));
  const out=Buffer.alloc(size.width*size.height*4);
  const occupied=new Uint8Array(size.width*size.height);
  let nearPixels;
  put(1,2); // v2 uses two pages. Pose records remain in original master coordinates.
  for (const t of tiles) {
    // Crop before resizing. Sharp premultiplies alpha while resampling. A shared
    // resize of the original atlas would blur neighbouring sprites into one another.
    const raw=Buffer.allocUnsafe(t.w*t.h*4);
    for(let row=0;row<t.h;row++) {
      const offset=((t.y+row)*4088+t.x)*4;
      atlas.data.copy(raw,row*t.w*4,offset,offset+t.w*4);
    }
    const pixels=await sharp(raw,{raw:{width:t.w,height:t.h,channels:4}})
      .resize(t.dw,t.dh,{fit:'fill',kernel:'lanczos3'}).raw().toBuffer();
    const isFront=t.id===foreground;
    if (isFront) {
      nearPixels=pixels;
      write(front,await sharp(pixels,{raw:{width:t.dw,height:t.dh,channels:4}}).png(png).toBuffer());
    } else {
      assert(t.dx>=pad && t.dy>=pad && t.dx+t.dw+pad<=size.width && t.dy+t.dh+pad<=size.height);
      for(let y=t.dy-pad;y<t.dy+t.dh+pad;y++) for(let x=t.dx-pad;x<t.dx+t.dw+pad;x++) {
        const index=y*size.width+x;
        assert(!occupied[index],'Overlap on tile '+t.id);
        occupied[index]=1;
      }
      for(let row=0;row<t.dh;row++)
        pixels.copy(out,((t.dy+row)*size.width+t.dx)*4,row*t.dw*4,(row+1)*t.dw*4);
    }
    [isFront?1:0,t.dx,t.dy,t.dw,t.dh].forEach((value,k)=>put(6+5*t.id+k,value));
  }
  write(srcAtlas,await sharp(out,{raw:size}).png(png).toBuffer());
  const atlasMeta=importSettings(srcAtlas);
  write(srcAtlas+'.meta',atlasMeta);
  write(front+'.meta',atlasMeta.replace(/^guid: [0-9a-f]{32}$/m,'guid: '+guid));
  // A single set of master-space rectangles covers the original ink and
  // any new nonzero texels introduced by the export filter.
  const generated=contours(table,out,nearPixels,read('Data/Movimenti.bytes'),atlas.data);
  write(shapes,generated);
  assert.equal(read(shapes).toString('utf8').replaceAll('\r\n','\n'),generated,
    'Refresh Factory B17Contours.cs from '+path.join(dest,shapes));
  write('Data/Movimenti.bytes',encode(table));
  assert(table.subarray(start*4).equals(read('Data/Movimenti.bytes').subarray(start*4)));
  const yaml=read(prefab).toString('utf8');
  assert.equal(yaml.split('foreground: {fileID: 0}').length,2);
  write(prefab,yaml.replace('foreground: {fileID: 0}','foreground: {fileID: 2800000, guid: '+guid+', type: 3}'));
  console.log(dest);
  for(const file of [srcRoom,srcAtlas,front]) {
    const {width,height,channels}=await sharp(path.join(dest,file)).metadata();
    assert(width<=1920 && height<=1080);
    console.log(file,width,height,channels);
  }
  if (args.length) {
    const game=path.resolve(args[1]);
    assert.deepEqual(files(dest),files(game),'Package inventory mismatch');
    for(const file of files(dest))
      assert(fs.readFileSync(path.join(dest,file)).equals(fs.readFileSync(path.join(game,file))),'Mismatch: '+file);
    console.log('Verified',files(dest).length,'files against the game package.');
  }
}
main().catch(e=>{ console.error(e); process.exitCode=1; });
