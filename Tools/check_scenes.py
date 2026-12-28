"""Read-only Factory check. Run manually with Python 3 and PyYAML."""
import re
from pathlib import Path
import yaml

root = Path(__file__).resolve().parents[1]
assets = root / 'Assets'
tests = assets / 'FactoryTests'
scenes = assets / 'Scenes'
locations = tests / 'Locations'
targets = ['Test_Runtime', 'Test_B06_Runtime', 'Test_Authoring', 'Test_B06_Authoring']
expected = [scenes / (name + '.unity') for name in targets]
assert set(assets.rglob('*.unity')) == set(expected), 'Unexpected or missing Factory scene'
assert set(assets.rglob('*.unity.meta')) == {Path(str(p)+'.meta') for p in expected}
guids = {}
for meta in assets.rglob('*.meta'):
    guid = re.search(r'^guid: (\w+)', meta.read_text(encoding='utf-8-sig'), re.M)
    if guid:
        assert guid[1] not in guids, meta
        guids[guid[1]] = meta.with_suffix('')

def data(path):
    text = path.read_text(encoding='utf-8-sig')
    body = re.split(r'^--- !u!\d+ &(-?\d+)(?: stripped)?\n', text, flags=re.M)
    docs = {int(i): yaml.safe_load(d) for i,d in zip(body[1::2],body[2::2])}
    assert docs and len(docs) == len(body)//2, path
    for target in re.findall(r'\{fileID: (-?\d+)\}',text):
        assert int(target)==0 or int(target) in docs, (path,target)
    return docs

build = data(root/'ProjectSettings/EditorBuildSettings.asset')[1]['EditorBuildSettings']['m_Scenes']
assert [root / item['path'] for item in build] == expected
assert [guids[item['guid']] for item in build] == expected
assert [item['enabled'] for item in build] == [1,0,0,0]
assert 'templateDefaultScene: Assets/Scenes/Test_Runtime.unity' in (root/'ProjectSettings/ProjectSettings.asset').read_text()

def check(path,prefabs):
    docs = data(path)
    def items(kind):
        return {k:v[kind] for k,v in docs.items() if kind in v}
    instances = items('PrefabInstance')
    assert [guids[p['m_SourcePrefab']['guid']] for p in instances.values()] == prefabs, path
    assert len(items('Camera')) == len(items('AudioListener')) == 1, path
    scripts = items('MonoBehaviour')
    controllers = [o for o in scripts.values() if 'eye' in o]
    if path.name.startswith('Test_B06_'):
        assert not controllers and len(instances)==1
    else:
        controller, = controllers
        assert controller['eye']['fileID'] in items('Camera')
        fields = ['street','room'] if len(prefabs)>=2 else ['location']
        for field,prefab in zip(fields,prefabs):
            component = scripts[controller[field]['fileID']]
            link = component['m_CorrespondingSourceObject']
            assert guids[link['guid']] == prefab
            instance = instances[component['m_PrefabInstance']['fileID']]
            assert instance['m_SourcePrefab']['guid'] == link['guid']
            source = prefab.read_text()
            assert f"--- !u!114 &{link['fileID']}\n" in source
            assert component['m_Script']['guid'] in source
        for key,value in controller.items():
            if isinstance(value,dict) and 'guid' in value:
                assert value['guid'] in guids,(path,key)
    if path.name=='Test_Runtime.unity':
        tour, = [o for o in scripts.values() if 'gates' in o]
        assert tour['automatic'] and tour['m_Enabled'] and not controller['m_Enabled']
        assert scripts[tour['walk']['fileID']]==controller
        gates=scripts[tour['gates']['fileID']]
        field=instances[gates['m_PrefabInstance']['fileID']]
        target=field['m_SourcePrefab']['guid']
        assert guids[target]==prefabs[2] and gates['m_CorrespondingSourceObject']['guid']==target
        assert gates['m_CorrespondingSourceObject']['fileID']==6060003
        assert any(o['propertyPath']=='m_IsActive' and o['value']==0 for o in field['m_Modification']['m_Modifications'])
        assert guids[tour['m_Script']['guid']]==tests/'FreeWalk/FactoryTour.cs'
        assert guids[gates['m_Script']['guid']]==tests/'FreeWalk/B06/B06View.cs'
    print(path.name, 'OK', ', '.join(p.name for p in prefabs))

for scene in expected:
    mode=scene.stem.split('_')[-1]
    ids=['B06'] if '_B06_' in scene.name else ['B05','B17']
    if scene.name=="Test_Runtime.unity": ids.append("B06")
    check(scene, [locations/i/f'{i}_{mode}.prefab' for i in ids])
