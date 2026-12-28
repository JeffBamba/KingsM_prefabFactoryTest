"""Controlli esterni della prova B17 A. Eseguire dalla radice con PyYAML."""
import re
import struct
from pathlib import Path
import yaml

folder = Path("Assets/FactoryTests/Locations/B17")
fw = Path("Assets/FactoryTests/FreeWalk")
def parse(path):
    source = path.read_text()
    source = re.sub(r'(slots: |requiredSlots: )([0-9a-f]+)', r'\1"\2"', source)
    parts = re.split(r'^--- !u!\d+ &(\d+)\n', source, flags=re.M)
    data = {int(i): yaml.safe_load(d) for i,d in zip(parts[1::2],parts[2::2])}
    assert len(data) == len(parts)//2, path
    for target in re.findall(r'\{fileID: (\d+)\}',source):
        assert not int(target) or int(target) in data, (path,target)
    for i,entry in data.items():
        if 'Transform' in entry:
            for child in entry['Transform']['m_Children']:
                assert data[child['fileID']]['Transform']['m_Father']['fileID']==i
    return data

def guid(path):
    return yaml.safe_load(Path(str(path)+'.meta').read_text())['guid']

a,r = [parse(folder/('B17_'+version+'.prefab')) for version in ('Authoring','Runtime')]
def component(items,key):
    return next(v['MonoBehaviour'] for v in items.values() if key in v.get('MonoBehaviour',{}))

author,runtime = (component(items,'baked' if items is r else 'tempoAnteprima') for items in (a,r))
assert not author['runtime'] and runtime['runtime'] and len(author['guida'])==8
live=component(a,'volumi')
assert live==component(r,'volumi') and len(live['clienti'])==30
assert live['m_Script']['guid']==guid(fw/'B17SalaA.cs')
def check_branch(i):
    assert a[i]==r[i]
    node=a[i]['Transform']
    go=node['m_GameObject']['fileID']
    assert a[go]==r[go]
    for link in a[go]['GameObject']['m_Component']:
        k=link['component']['fileID']
        assert a[k]==r[k]
    for child in node['m_Children']:
        check_branch(child['fileID'])

check_branch(live['volumi']['fileID'])
for v in live['clienti']+[live[k] for k in ('finestraEst','finestraOvest','boccale')]:
    check_branch(v['fileID'])
mat=folder/'ProiezioneSalaA.mat'
assert guid(mat)==live['proiezione']['guid']
volume_count=sum('MeshFilter' in e for e in a.values())
assert volume_count>=100 and volume_count==sum('MeshFilter' in e for e in r.values())
material=next(iter(parse(mat).values()))['Material']
assert material['m_Shader']['guid']==guid(fw/'C4/C4Room.shader')
textures={k:v['m_Texture']['guid'] for t in material['m_SavedProperties']['m_TexEnvs'] for k,v in t.items()}
for name,filename in [('_MainTex','SalaA_D.jpg'),('_Mask','QuinteA_D.png'),('_Hud','Miniatura.png'),
                      ('_Tray','Vassoio.png'),('_Mug','Brindisi.png'),('_Clean','FondoBrindisiA.png')]:
    assert guid(fw/'C4'/filename)==textures[name]
for scene,mode in [(fw/'Editor/Confronto03.prefab','Runtime'),
                   (Path('Assets/Scenes/Test_Runtime.unity'),'Runtime'),
                   (Path('Assets/Scenes/Test_Authoring.unity'),'Authoring')]:
    text=scene.read_text()
    assert 'm_SourcePrefab: {fileID: 100100000, guid: '+guid(folder/('B17_'+mode+'.prefab')) in text
    assert '200de2c38331afe29830fafaa64cb581' not in text
frame=author['frame']['fileID']
def point(i):
    x=y=0
    while i!=frame:
        tr=a[i]['Transform']
        p=tr['m_LocalPosition']
        x+=p['x'];y-=p['y']
        i=tr['m_Father']['fileID']
    return x,y

slots=[]
controls=[]
for item in a.values():
    e=item.get('MonoBehaviour',{})
    if 'kind' not in e:continue
    slots.extend(k[0] for k in struct.iter_unpack('<i',bytes.fromhex(e['slots'] or '')))
    tr=a[e['m_GameObject']['fileID']]['GameObject']['m_Component'][0]['component']['fileID']
    x,y=point(tr)
    assert e['origin']=={'x':x,'y':y}
    controls.append((e,x,y))
assert len(slots)==len(set(slots)) and sorted(slots)==[k[0] for k in struct.iter_unpack('<i',bytes.fromhex(author['requiredSlots']))]
plan=runtime['baked']
floor=plan['floor']
assert [(p['x'],p['back'],p['front']) for p in floor]==sorted((x,y,y+e['ampiezza']) for e,x,y in controls if e['kind']==5)
assert len(plan['lamps'])==10 and len(plan['stops'])==5
for e,x,y in controls:
    if e['kind']==2:
        lamp=plan['lamps'][e['indiceLuce']]
        assert (lamp['x'],lamp['y'],lamp['power'])==(x,y,e['potenza']*e['intensita'])
    if e['kind']!=6:continue
    p=next(p for p in plan['stops'] if p['action']==e['azione'])
    assert (p['x'],p['y'])==(x,y) and point(e['indicatore']['fileID'])==(p['mx'],p['my'])
    assert next(q for q in plan['stops'] if abs(q['mx']-p['mx'])<=q['w']/2 and abs(q['my']-p['my'])<=q['h']/2)==p
    lo,hi=next((l,h) for l,h in zip(floor,floor[1:]) if l['x']<=x<=h['x'])
    def edge(key):return lo[key]+(hi[key]-lo[key])*(x-lo['x'])/(hi['x']-lo['x'])
    assert edge('back')<=y<=edge('front'),p
assert all(l['x']<h['x'] for l,h in zip(floor,floor[1:])) and all(row['back']<row['front'] for row in floor)
print('B17 A OK · %s volumi, 30 punti, 5 interazioni, 2 scene e confronto'%volume_count)
