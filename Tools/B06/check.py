"""Verifiche esterne al progetto Unity. Eseguire dalla radice con PyYAML."""
import re, json, yaml, hashlib, math, struct
from pathlib import Path
art = Path('Assets/FactoryTests/Locations/B06')
source = Path('SourceArt/B06')
def verify(f, h):
    assert hashlib.sha256(f.read_bytes()).hexdigest()==h,f
verify(source/'fondo.webp','0ed5c455bf9e71e0b0f95ea3349366f85469b1fd0142b0af18e1ec6031de1db1')
verify(source/'b06.avif','100d934b1b0245437cb70ea2d6c557ad41adb1ec83e77efe2ff0b7b963dbbf05')
verify(art/'Resources/B06/Mercante03.fbx','6a203878b79e9aa0a2c0a5718aff4fb041e4194e0a2ed6d863d67e1e3c1950b8')
# Il controller muove direttamente le ossa del rig Generic condiviso con B05 e B17.
fbx=yaml.safe_load((art/'Resources/B06/Mercante03.fbx.meta').read_text())
model=fbx['ModelImporter']
assert model['animationType']==2 and model['importAnimation']==1, 'Mercante 03: richiesto rig Generic'
assert not model['animations']['optimizeGameObjects'] and not model['meshes']['optimizeBones']
assert model['meshes']['maxBonesPerVertex']==4
verify(art/'Abito.jpg','252932a806e61cd34b270da8eb86b266db5426efa3d30534bdd58918a6300869')
refs={'ded0ad923209d74a2ee0a7e6b6f72cb1','54c818a73d3e3b7b596542085ab19118'}
for folder in [art,Path('Assets/FactoryTests/FreeWalk/B06')]:
    for path in folder.rglob('*.meta'):
        guid=yaml.safe_load(path.read_text())['guid']
        assert guid not in refs and path.with_suffix('').exists(),path
        refs.add(guid)
def parse(kind):
    pf=art/('B06_'+kind+'.prefab')
    s=re.sub(r'(slots: )([0-9a-f]+)',lambda m:m[1]+chr(34)+m[2]+chr(34),pf.read_text())
    docs=re.split(r'^--- !u!\d+ &(\d+)\n',s,flags=re.M)
    objects={int(i):next(iter(yaml.safe_load(d).values())) for i,d in zip(docs[1::2],docs[2::2])}
    assert len(objects)==len(docs)//2
    for m in re.finditer(r'\{fileID: (\d+)(?:, guid: (\w+), type: \d+)?\}',s):
        v,g=m.groups()
        assert g in refs if g else int(v)==0 or int(v) in objects,m.group()
    scene=Path('Assets/Scenes/Test_B06_'+kind+'.unity').read_text()
    assert yaml.safe_load(Path(str(pf)+'.meta').read_text())['guid'] in scene
    assert 'field of view: 41.8249202' in scene
    return objects
A=parse('Authoring');R=parse('Runtime')
a=A[6060002];r=R[6060002]
bg=art/'Fondo4K.png'
assert struct.unpack('>II',bg.read_bytes()[16:24])==(3840,2160)
info=yaml.safe_load((art/'Fondo4K.png.meta').read_text())
assert info['guid']==A[6060003]['fondo']['guid']
assert info['TextureImporter']['maxTextureSize']>=3840
assert A[6060003]==R[6060003] and r['runtime'] and not a['runtime']
assert len(a['guida'])==8 and len(R)==4
def slots(x):
    return [v[0] for v in struct.iter_unpack('<I',bytes.fromhex(str(x or '')))]
bound=[i for e in A.values() for i in slots(e.get('slots'))]
assert len(bound)==len(set(bound))==188 and set(bound)==set(slots(a['requiredSlots']))
def xy(i):
    if i==a['frame']['fileID']:return (0,0)
    t=A[i];p=t['m_LocalPosition'];x,y=xy(t['m_Father']['fileID'])
    return x+p['x'],y-p['y']
floor=[]
for i,e in A.items():
    if 'kind' not in e:continue
    x,y=xy(i-1)
    assert e['origin']==dict(x=x,y=y) and e['visibile']
    if e['kind']==5:floor.append(dict(x=x,back=y,front=y+e['ampiezza']))
    if e['kind']==6:
        u,v=xy(e['indicatore']['fileID'])
        assert r['baked']['stops']==[dict(action=e['azione'],label=e['etichetta'],x=x,y=y,mx=u,my=v,r=e['raggio'],w=e['areaClic']['x'],h=e['areaClic']['y'],face=e['orientamento'])]
    if e['kind']==2:
        assert r['baked']['lamps']==[dict(x=x,y=y,r=e['raggio'],power=e['potenza'],red=1,green=1,blue=1,speed=1,phase=0,kind=0)]
assert r['baked']['floor']==floor and not r['baked']['layers']
faces=json.loads((art/'Volumi.json').read_text())['faces']
original=json.loads((source/'mesh.json').read_text())
assert len(faces)==len(original)==178
F=870*3840/1182
for face,orig in zip(faces,original):
    assert len(face['p'])==4 and face['name']==orig[0]
    for v,(x,z,y) in zip(face['p'],orig[1:]):
        assert z>0 and abs(v['z']-z)<1e-6 and abs(v['x']-x)<1e-6
        assert abs(1080-v['y']*F/z-(1080-29.5*3840/1182-(y-1050/870)*F/z))<.0001
pts=[(f['x'],f['back']+6) for f in floor[:-1]]+[(1685,1550)]
length=sum(math.dist(x,y) for x,y in zip(pts,pts[1:]))
view=Path('Assets/FactoryTests/FreeWalk/B06/B06View.cs').read_text()
rig=Path('Assets/FactoryTests/FreeWalk/B06/B06Rig.cs').read_text()
motion=Path('Assets/FactoryTests/FreeWalk/TripoMotion.cs').read_text()
assert 'StepRatio=.292f' in motion and 'StepsPerMinute=186f' in motion
assert 'speed=stride*TripoMotion.StepsPerMinute/60f' in view and 'TripoMotion.StepRatio*292f*owner.scalaA2' in view
assert 'elapsed-brake*u*u*u*(1-.5f*u)' in view and 'distance/stride+Merchant03Rig.MidContact' in view
assert 'float k=Repeat(step+i,2);' in rig
steps=round(length/(.292*292))
stride=length/steps
assert steps==22
speed=stride*186/60
brake=.42
assert 'Mathf.Min(.42f,total/speed)' in view
assert 'Contact=1.04f, SwingTime=2-Contact' in rig and 'MidContact=Contact*.5f' in rig
assert 'MidContact-k+2*Gate(q,.024f,.98f)' in rig
contact=1.04
def foot(k):
    q=max(0,min(1,(k-contact)/(2-contact)))
    g=max(0,min(1,(q-.024)/(.98-.024)))
    return contact/2-k+2*g*g*(3-2*g)
assert abs(foot(0)-foot(2))<1e-8
assert abs(foot(contact-1e-6)-foot(contact+1e-6))<3e-6
duration=length/speed+brake/2
def travel(t):
    if t>=duration:return length
    u=max(0,1+(t-duration)/brake)
    return min(length,speed*(t-brake*u**3*(1-.5*u)))
assert 7.30<duration<7.32 and abs(speed*60/stride-186)<.001
assert travel(duration)-travel(duration-.001)<.00001
for hz in (24,30,60,120,165):
    for mult in (.5,1,1.5):
        d=[travel(t*mult/hz) for t in range(math.ceil(duration/mult*hz)+3)]
        assert d[-1]==length and d[0]==0
        assert all(0<=b-a<=speed*mult/hz+1e-6 for a,b in zip(d,d[1:]))
        assert abs(d[hz]-speed*mult)<.001
        assert abs(d.index(length)/hz-duration/mult)<1/hz
        for offset in (0,1):
            contacts={}
            for x in d:
                cycle=x/stride+contact/2+offset
                k=cycle%2
                if k<contact and x<travel(duration-brake):
                    contacts.setdefault(int(cycle//2),[]).append(x+stride*foot(k))
            assert all(max(v)-min(v)<1e-6 for v in contacts.values())
print('OK · 178 superfici, 188 canali, 8 sezioni, percorsi e riferimenti. Ingresso %.2f s, %.1f passi/min.'%(duration,speed*60/stride))
