"""Manual outside-Unity check of the shipped benchmark data. Run from the Factory root."""
from pathlib import Path
import json
import re
import struct
import subprocess
import tempfile

import yaml


def read(path):
    text = path.read_text(encoding="utf-8-sig")
    parts = re.split(r"^--- !u!\d+ &(-?\d+)(?: stripped)?\n", text, flags=re.M)
    items = {}
    for key, body in zip(parts[1::2], parts[2::2]):
        assert key not in items, (path, key)
        items[key] = yaml.load(body, Loader=getattr(yaml, 'CBaseLoader', yaml.BaseLoader))
    assert items
    for target in re.findall(r"\{fileID: (-?\d+)\}", text):
        assert target == '0' or target in items, (target, path)
    for guid in set(re.findall("guid: ([a-f0-9]{32})", text)):
        assert guid in guids or guid.startswith('0000000000000000') or guid == 'a79441f348de89743a2939f4d699eac1', (guid, path)
    return items


def unpack(s):
    if isinstance(s, list):
        return list(map(int, s))
    return [i for i, in struct.iter_unpack("<i", bytes.fromhex(s or ''))]


def node(data, index):
    transform = data[index]['Transform']
    obj = data[transform['m_GameObject']['fileID']]['GameObject']
    components = [data[i['component']['fileID']] for i in obj['m_Component']]
    assert all(next(iter(c.values()))['m_GameObject'] == transform['m_GameObject'] for c in components)
    for child in transform['m_Children']:
        assert data[child['fileID']]['Transform']['m_Father']['fileID'] == index
    item = {"id": index, "parent": transform["m_Father"]["fileID"], "name": obj["m_Name"],
            "pos": transform["m_LocalPosition"]}
    for component in components:
        e = component.get('MonoBehaviour', {})
        if 'kind' in e:
            item['control'] = {k: v for k, v in e.items() if not k.startswith('m_') and
                               k not in ('materiale', 'texture', 'indicatore')}
            item['control']['slots'] = unpack(e.get('slots'))
            item['marker'] = e['indicatore']['fileID']
    if 'control' in item:
        item['control']['visibile'] = item['control']['visibile'] == '1'
    return item


def benchmark(code):
    path = Path("Assets/FactoryTests/Locations") / code
    src = read(path / f"{code}_Authoring.prefab")
    dst = read(path / f"{code}_Runtime.prefab")

    def layout(d):
        return next(v['MonoBehaviour'] for v in d.values() if 'id' in v.get('MonoBehaviour', {}))

    a, b = layout(src), layout(dst)
    assert a['id'] == b['id'] == code and a['runtime'] == "0" and b['runtime'] == "1"
    assert len(a['guida']) == 8 and all(g['oggetto']['fileID'] in src and g['istruzioni'] for g in a['guida'])
    for k in ('figure', 'atlanteVita', 'vita', 'figuraShader', 'sguardi', 'proiettore'):
        assert a[k] == b[k]
    items = [node(src, i) for i in src if 'Transform' in src[i]]
    channels = [s for n in items if 'control' in n for s in n['control']['slots']]
    assert len(channels) == len(set(channels)) and sorted(channels) == sorted(unpack(a['requiredSlots']))
    if code == 'B05':
        assert sum('GameObject' in v for v in dst.values()) == 1
    else:
        # Sala A keeps the projected mesh hierarchy, unlike the former flat test.
        assert not any('slots' in v.get('MonoBehaviour', {}) for v in dst.values())
        assert sum('MeshFilter' in v for v in dst.values()) == 309
        assert all(src[k] == v for k,v in dst.items() if 'MeshFilter' in v)
        assert any(len(v.get('MonoBehaviour', {}).get('clienti', [])) == 30 for v in dst.values())
    print(f"{code}: {len(items)} objects, {len(channels)} bindings, {len(a['guida'])} guide sections", flush=True)
    return {'id': code, 'items': items, 'frame': a['frame']['fileID'], 'slots': channels, 'baked': b['baked']}


guids = set()
for meta in Path('Assets').rglob('*.meta'):
    m = re.search('^guid: (\\w+)', meta.read_text(encoding="utf-8-sig"), re.M)
    if m:
        assert m[1] not in guids, meta
        guids.add(m[1])
for mode in ('Authoring', 'Runtime'):
    scene = read(Path(f"Assets/Scenes/Test_{mode}.unity"))
    assert len([o for o in scene.values() if 'PrefabInstance' in o]) == (3 if mode=='Runtime' else 2)
data = [benchmark(code) for code in ('B05', 'B17')]
with tempfile.TemporaryDirectory() as directory:
    fixture = Path(directory) / 'source.json'
    def convert(item):
        if isinstance(item, list):
            return list(map(convert, item))
        if isinstance(item, dict):
            return {k: convert(v) for k, v in item.items()}
        if isinstance(item, str) and re.fullmatch(r'-?\d+(?:\.\d+)?', item):
            return float(item) if '.' in item else int(item)
        return item
    fixture.write_text(json.dumps(convert(data)), encoding='utf8')
    subprocess.run(["dotnet", "run", "-c", "Release", "--project", "Tools/Authoring/Authoring.csproj",
                    "--", str(fixture)], check=True)
