"""Factory preflight. Run with Python 3 and PyYAML. Does not launch Unity or write to Assets."""
import hashlib
import json
import math
from pathlib import Path
import re
import struct
import yaml

root = Path(__file__).resolve().parents[2]
if not (root/'Assets/B17/Prefabs/B17_Taverna.prefab').is_file():
    import sys, atexit, shutil
    sys.path.insert(0, str(root/'Tools'))
    from legacy import stage
    root = stage('B17')
    atexit.register(shutil.rmtree, root)
prod = root / 'Assets/B17'
demo = root / 'Assets/FactoryTests/B17'
prefab = prod / 'Prefabs/B17_Taverna.prefab'
scene = demo / 'Editor/Taverna.prefab'


def check(ok, reason):
    if not ok:
        raise ValueError(reason)


def read(path):
    return path.read_text(encoding='utf-8-sig')


def documents(path):
    data = re.sub(r'^%[^\n]*\n', '', read(path), flags=re.M)
    data = re.sub(r'--- !u!(\d+) &(\d+)( stripped)?', r'---\nclass: \1\nid: \2', data)
    items = list(yaml.safe_load_all(data))
    result = {obj['id']: obj for obj in items}
    check(len(result) == len(items), f'Duplicate fileID in {path}')
    return result


def single(data, key):
    objs = [item[key] for item in data.values() if key in item]
    check(len(objs) == 1, f'Expected one {key}, found {len(objs)}')
    return objs[0]


guids = {}
for folder in [prod, demo]:
    for path in [folder, *folder.rglob('*')]:
        if path.suffix == '.meta':
            check(path.with_suffix('').exists(), f'Orphan meta {path}')
            continue
        meta = yaml.safe_load(read(Path(str(path)+'.meta')))
        guid = meta['guid']
        check(guid not in guids and len(guid) == 32, f'Duplicate or invalid GUID {guid}')
        guids[guid] = path

model = documents(prefab)
field = documents(scene)
component = single(model, 'MonoBehaviour')
instance = single(field, 'PrefabInstance')
parent = instance['m_Modification']['m_TransformParent']['fileID']
container = field[parent]['Transform']
check(container['m_Father']['fileID'] == 0, 'Invalid comparison root')
check(guids[instance['m_SourcePrefab']['guid']] == prefab, 'Wrong prefab')
check(instance['m_SourcePrefab']['fileID'] == 100100000, 'Invalid prefab main object')
check(not instance['m_Modification']['m_Modifications'], 'Unexpected instance overrides')
check(any(field[r['fileID']]['Transform'].get('m_PrefabInstance',{}).get('fileID') in field and
          field[field[r['fileID']]['Transform']['m_PrefabInstance']['fileID']].get('PrefabInstance') == instance
          for r in container['m_Children']), 'Missing nested B17 prefab')
check({obj['class'] for obj in model.values()} == {1, 4, 114}, 'Only groups and B17Location belong here')
for key, obj in model.items():
    for ref in re.findall(r"'fileID': (\d+)(?:, 'guid': '([0-9a-f]{32})')?", str(obj)):
        ident, guid = ref
        if guid:
            check(prod in guids[guid].parents, f'External dependency {guid}')
        else:
            check(int(ident) == 0 or int(ident) in model, f'Dangling reference in {key}')
    if 'GameObject' in obj:
        for item in obj['GameObject']['m_Component']:
            target = model[item['component']['fileID']]
            check(target.get('Transform', target.get('MonoBehaviour'))['m_GameObject']['fileID'] == key, 'Component owner')
    if 'Transform' in obj:
        for child in obj['Transform']['m_Children']:
            check(model[child['fileID']]['Transform']['m_Father']['fileID'] == key, 'Transform hierarchy')

for name, path, ident in [('m_Script', 'Runtime/B17Location.cs', 11500000),
                           ('room', 'Art/Sala.png', 2800000), ('atlas', 'Art/Atlante0.png', 2800000),
                           ('projector', 'Shaders/Sala.shader', 4800000), ('layers', 'Shaders/Livelli.shader', 4800000),
                           ('geometry', 'Data/Proiezione.bytes', 4900000), ('animationData', 'Data/Movimenti.bytes', 4900000)]:
    check(guids[component[name]['guid']] == prod/path and component[name]['fileID'] == ident, name)
check(component['Preview'] == 0 and component['Cast'] == 511, 'Default idle/cast')
check(component['Parallax'] == 0, 'Camera must start locked')
check('.SetLook(' not in read(demo/'B17Director.cs') and '.pKey' not in read(demo/'B17Director.cs'), 'Camera input in Factory')
check(model[component['m_GameObject']['fileID']]['GameObject']['m_Name'] == 'B17_Taverna', 'Prefab root')
director, = [v['MonoBehaviour'] for v in field.values() if 'location' in v.get('MonoBehaviour', {})]
linked = field[director['location']['fileID']]['MonoBehaviour']
check(field[linked['m_PrefabInstance']['fileID']]['PrefabInstance'] == instance, 'Wrong instance')
source = linked['m_CorrespondingSourceObject']
check(source['guid'] == instance['m_SourcePrefab']['guid'] and model[source['fileID']]['MonoBehaviour'] == component, 'Broken link')
check(linked['m_Script'] == component['m_Script'], 'Missing stripped script')
check('Camera' in field[director['eye']['fileID']], 'Missing host camera')
for name, path in [('m_Script', 'B17Director.cs'), ('master', 'Art/Master.png'),
                   ('hudMask', 'Art/MascheraHUD.png'), ('hudShader', 'Interfaccia.shader')]:
    check(guids[director[name]['guid']] == demo/path, 'Demo dependency '+name)
for script in prod.rglob('*.cs'):
    check(not re.search(r'UnityEngine\.(UI|InputSystem)|B17Hud|TavernSession|B17Director|Resources\.Load', read(script)),
          'Demo reference in '+str(script))
check(not json.loads(read(prod/'Runtime/Kings.B17.asmdef'))['references'], 'Unexpected assembly dependency')
check(json.loads(read(prod/'package.json'))['name'] == 'com.kingsmerchant.location.b17', 'Package name')
for img, dims in [(prod/'Art/Sala.png', (3840, 2160)), (prod/'Art/Atlante0.png', (4088, 2980)),
                  (demo/'Art/Master.png', (3840, 2160)), (demo/'Art/MascheraHUD.png', (3840, 2160))]:
    with img.open('rb') as f:
        check(struct.unpack('>II', f.read(24)[16:24]) == dims, f'Size {img}')
    cfg = yaml.safe_load(read(Path(str(img)+'.meta')))['TextureImporter']
    check(cfg['maxTextureSize'] >= max(dims) and cfg['nPOTScale'] == 0 and cfg['platformSettings'][0]['textureCompression'] == 0,
          f'Import {img}')

geo = (prod/'Data/Proiezione.bytes').read_bytes()
check(len(geo) == 368*4*12 and all(z > 0 and math.isfinite(x+y+z) for x,y,z in struct.iter_unpack('<fff', geo)), 'Geometry')
data = (prod/'Data/Movimenti.bytes').read_bytes()
header = struct.unpack_from('<6f', data)
check(header == (0xB170, 1, 30, 301, 97, 168), 'Motion header')
start = (6+168*5)*4
check(len(data) == start+301*97*44, 'Frame length')
for page,x,y,w,h in struct.iter_unpack('<5f', data[24:start]):
    check(page == 0 and min(x,y) >= 0 and min(w,h) > 0 and x+w <= 4088 and y+h <= 2980, 'Atlas overflow')
# The articulated rig samples these exact crops. Catch a changed export before
# a new atlas can put an unrelated piece of art on a boot or sleeve.
for track, (tile, x, y, w, h) in {
    61: (45, 2504, 1087, 168, 412), 62: (46, 2551, 1016, 119, 85),
    67: (51, 2605, 1121, 67, 80), 68: (52, 2642, 1166, 57, 39),
    69: (53, 2692, 1171, 37, 21), 82: (66, 404, 1164, 864, 565)
}.items():
    pose = struct.unpack_from('<11f', data, start + track*44)
    region = struct.unpack_from('<5f', data, 24 + tile*20)
    check(pose[0] == tile and pose[3:5] == (x, y) and region[3:] == (w, h),
          f'Recalibrate A2, track {track}')
groups = ['Camino']*2+['Lampadario']+['Banco']*2+['Arredi']*2
groups += [f'Avventore {i}' for i in range(1,5) for j in range(8)]
groups += ['Fuoco']*11+['Fumo']*8+['Bagliore']+['Tessa']*2+['Mercante A2']*2+['Pergamena']
groups += ['Tessa']*3+['Mercante A2']*3+['Menestrello']*6+['Gatto']*6+['Tavoli']+['Cameriera']*2+['Luci']*11+['Primo piano']
anchors = component['anchors']
check(len(anchors) == len(groups) == 97, 'Anchor count')
for i, transform in enumerate(anchors):
    owner = model[transform['fileID']]['Transform']['m_GameObject']['fileID']
    check(model[owner]['GameObject']['m_Name'] == groups[i], f'Anchor {i}')
for i, vals in enumerate(struct.iter_unpack('<11f', data[start:])):
    tile, screen, alpha = vals[:3]
    check(all(map(math.isfinite, vals)) and tile.is_integer() and 0 <= tile < 168 and
          screen in (0,1) and 0 <= alpha <= 1 and min(vals[-2:]) > 0, f'Sample {i}')
    if i % 97 == 82:
        check(vals == struct.unpack_from('<11f', data, start + 82*44), 'Table split requires a static track')
    if i % 97 == 83:
        check(tile == 67, 'Missing foot shadow')
    if i % 97 == 63:
        frame = i//97
        if frame <= 45 or frame >= 262:
            check(alpha == 0, 'Letter appears outside exchange')
        if frame == 159:
            check(alpha > .99, 'Letter absent at 5.3 s')
print('OK Taverna -> B17_Taverna, isolated package, 97 tracks, 301 samples, 168 regions, 368 quads')
print('Movimenti.bytes SHA256',hashlib.sha256(data).hexdigest())
