import re,struct,math
from pathlib import Path
from statistics import mean
d=Path('Assets/FactoryTests/FreeWalk/C4')
a=(d/'C4_Authoring.prefab').read_text()
runtime=(d/'C4_Runtime.prefab').read_text()
def export(raw):return raw.replace('m_Name: C4_Authoring','m_Name: C4_Runtime')
assert export(a)==runtime==export(a)
refs=set(re.findall(r'guid: (\w+)',a))
guids=[re.search('guid: (\\w+)',p.read_text())[1] for p in d.glob('*.meta')]
assert len(guids)==len(set(guids))
assert refs-set(guids)=={'85a11849f28e3c3a36e63158c79edfd6'}
for raw in [a,runtime]:
 ids=re.findall('--- !u!\\d+ &(\\d+)',raw)
 assert len(set(ids))==len(ids)==84
 assert set(re.findall(r'\{fileID: (\d+)\}',raw))==set(ids)|{'0'}
 assert len(re.findall(r'  - \{fileID:',raw.split('  clienti:')[1].split('  ampiezza:')[0]))==30
for name in ['Tavoli e sgabelli','Focolare','Mercante 03 - arrivo']:
 p=a.index('  m_LocalPosition:',a.index('  m_Name: '+name));q=a.index('\n',p)
 change=a[:p]+'  m_LocalPosition: {x: 2, y: 1.4, z: -1}'+a[q:]
 assert export(change)!=runtime and export(change)==export(change)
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
print('OK 41 nodes x 2, 30 guests, %d poses, 690 frames, displacement %d px, %.3f px/s'%(n,track[-1][0]-track[0][0],(track[-1][0]-track[0][0])*36/335))
