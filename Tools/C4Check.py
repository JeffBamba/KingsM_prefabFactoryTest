import re,struct,math
from pathlib import Path
from statistics import mean
d=Path('Assets/FactoryTests/FreeWalk/C4')
def guided(mode):
 raw=Path(f'Assets/FactoryTests/Locations/B17/B17_{mode}.prefab').read_text()
 assert '  - {fileID: 170001}\n' in raw
 stage=raw[raw.index('--- !u!1 &170000\n'):]
 assert '  m_IsActive: 0' in stage.split('--- !u!4 &170001')[0]
 assert '  cameraPoint: {fileID: 170011}' in stage
 assert '--- !u!20 ' not in stage
 return stage.replace('m_Father: {fileID: 1717000001}','m_Father: {fileID: 0}',1)
a=guided('Authoring')
runtime=guided('Runtime')
assert a==runtime
refs=set(re.findall(r'guid: (\w+)',a))
guids=[re.search('guid: (\\w+)',p.read_text())[1] for p in d.glob('*.meta')]
assert len(guids)==len(set(guids))
assert refs-set(guids)=={'85a11849f28e3c3a36e63158c79edfd6'}
# A + D. Verify the actual texture references and independent control nodes.
def texture(slot,name,w,h):
 path=d/name
 guid=re.search(r'guid: (\w+)',(d/(name+'.meta')).read_text())[1]
 assert f'{slot}: {{fileID: 2800000, guid: {guid}, type: 3}}' in a
 meta=(d/(name+'.meta')).read_text()
 assert 'nPOTScale: 0' in meta and 'textureCompression: 0' in meta
 assert min(map(int,re.findall('maxTextureSize: (\\d+)',meta)))>=max(w,h)
 with path.open('rb') as f:
  if path.suffix=='.jpg':
   assert f.read(2)==b'\xff\xd8'
   while True:
    prefix,marker,length=struct.unpack('>BBH',f.read(4))
    assert prefix==255 and length>=2 and marker not in (0xDA,0xD9)
    if marker in (0xC0,0xC1,0xC2):
     assert struct.unpack('>BHHB',f.read(6))==(8,h,w,3)
     assert all(f.read(3)[1]==0x11 for _ in range(3)), 'Expected 4:4:4'
     break
    f.seek(length-2,1)
  else:
   header=f.read(26)
   assert header[:8]==b'\x89PNG\r\n\x1a\n'
   assert struct.unpack_from('>IIBB',header,16)==(w,h,8,2)
texture('sala','SalaA_D.jpg',3840,2160)
texture('quinte','QuinteA_D.png',3840,2160)
assert 'sRGBTexture: 0' in (d/'QuinteA_D.png.meta').read_text()
texture('fondoBrindisi','FondoBrindisiA.png',224,224)
for window in ['finestraOvest','finestraEst']:
 ref=re.search(window+r': \{fileID: (\d+)\}',a)[1]
 assert '--- !u!4 &'+ref+'\n' in a and ref!='0'
for raw in [a,runtime]:
 ids=re.findall('--- !u!\\d+ &(\\d+)',raw)
 assert len(set(ids))==len(ids)==89
 assert set(re.findall(r'\{fileID: (\d+)\}',raw))==set(ids)|{'0'}
 assert len(re.findall(r'  - \{fileID:',raw.split('  clienti:')[1].split('  ampiezza:')[0]))==30
for name in ['Tavoli e sgabelli','Focolare','Mercante 03 - arrivo','Mercante 03 - banco ostessa','Luce D - finestra ovest','Luce D - finestra est']:
 p=a.index('  m_LocalPosition:',a.index('  m_Name: '+name));q=a.index('\n',p)
 change=a[:p]+'  m_LocalPosition: {x: 2, y: 1.4, z: -1}'+a[q:]
 assert change!=runtime and guided("Authoring")==a
data=(d/'WalkD.bytes').read_bytes()
n,b=struct.unpack_from('<ii',data)
assert b==690 and len(data)==8+n*252+b*20
for i in range(n):
 k=struct.unpack_from('<63f',data,8+i*252)
 assert all(map(math.isfinite,k))
 for j in range(3,63,4): assert abs(math.hypot(*k[j:j+4])-1)<1e-4
track=list(struct.iter_unpack('<5f',data[8+n*252:]))
poses={}
for f,(x,y,z,yaw,idx) in enumerate(track):
 k=max(0,min(335,int((f-24+.5)*.6)))
 assert x==292+round(k*3.92165) and 0<=idx<n
 if 5<=k<320:
  poses.setdefault(k%23,idx)
  assert poses[k%23]==idx
assert len(set(poses.values()))==23

# Reproject the saved floor path independently of the Unity player.
def marker(label):
 node=a.split('  m_Name: Mercante 03 - '+label+'\n',1)[1].split('--- !u!1 ')[0]
 def field(key):
  return tuple(map(float,re.search('m_Local'+key+r': \{x: ([^,]+), y: ([^,]+), z: ([^}]+)\}',node).groups()))
 x,y,_=field('Position')
 return 960+100*x,540-100*y,field('Scale')[0],field('EulerAnglesHint')[1]

x0,y0,_,_=marker('partenza')
x1,y1,s,face=marker('banco ostessa')
assert '  versoOstessa: 1\n' in a and '  bancoOstessa: {fileID: 170411}' in a
assert 0<s<1 and x1>x0 and y1<y0
sinPitch=math.sin(math.radians(15))
width=960+(x1-960)/s-x0
depth=(y0-y1)/sinPitch/s
radius=min(float(re.search(r'raggioSvolta: ([^\n]+)',a)[1]),depth,width)
assert radius>0
line=width-radius
arc=math.pi*radius/2
length=line+arc+depth-radius
span=track[-1][0]-track[0][0]
assert abs(length/(span*1.35)-1)<.01, 'Check projected stride against the authored walk'
previous=None
for x,_,size,yaw,pose in track:
 distance=length*(x-track[0][0])/span
 theta=min(math.pi/2,max(0,(distance-line)/radius))
 dx=min(line,distance)+radius*math.sin(theta)
 z=radius*(1-math.cos(theta))+max(0,distance-line-arc)
 factor=1/(1+(1/s-1)*z/depth)
 px=960+(x0+dx-960)*factor
 py=y0-z*sinPitch*factor
 v=min(1,max(0,(z/depth-.86)/.14))
 direction=yaw-track[0][3]*theta/(math.pi/2)+face*v*v*(3-2*v)
 assert abs(factor-(1-(1-s)*(y0-py)/(y0-y1)))<1e-5
 if previous:
  ox,oy,os,angle=previous
  assert py<=oy+1e-5 and factor<=os+1e-5
  assert math.hypot(px-ox,py-oy)<6 and abs(direction-angle)<3
 else:
  assert abs(px-x0)+abs(py-y0)+abs(factor-1)<1e-5
 previous=px,py,factor,direction
assert abs(px-x1)+abs(py-y1)+abs(factor-s)<1e-5 and -45<direction<0
print('OK 44 nodes x 2, 30 guests, %d poses, 690 frames, counter %.1f %.1f, depth %.3f, yaw %.1f'%(n,px,py,factor,direction))
