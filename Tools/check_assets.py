"""Read-only inventory of Unity dependencies. Run manually on a full checkout."""
import re
from pathlib import Path

root = Path(__file__).resolve().parents[1]
assets = root / 'Assets'
tests = assets / 'FactoryTests'
walk = tests / 'FreeWalk'
guided = walk / 'C4'
by_guid = {}
files = {p for p in assets.rglob('*') if p.is_file() and not p.name.startswith('.')}
for meta in sorted(p for p in files if p.suffix == '.meta'):
    target = meta.with_suffix('')
    assert target.exists(), f'Orphan metadata: {meta}'
    guid = re.search(r'^guid: ([0-9a-f]{32})$', meta.read_text(encoding='utf-8-sig'), re.M)[1]
    assert guid not in by_guid, f'Duplicate GUID: {target} and {by_guid.get(guid)}'
    by_guid[guid] = target

objects = {p for p in files if p.suffix != '.meta'}
missing = objects - set(by_guid.values())
assert not missing, f'Missing metadata: {missing}'

expected = {tests/f'Locations/{code}/{code}_{mode}.prefab'
            for code in ('B05','B06','B17') for mode in ('Authoring','Runtime')}
actual = {p for p in objects if p.suffix=='.prefab'}
assert actual==expected, actual ^ expected
# The frozen Full HD package and the .NET raster tests read these directly.
entries={assets/'B17'/name for name in ('Art/Atlante0.png','Art/Sala.png',
        'Data/Movimenti.bytes','Data/Proiezione.bytes','Shaders/Sala.shader')}
rig = tests/'Locations/B06/Resources/B06/Mercante03.fbx'
entries.add(rig)
assert entries <= objects, f'Missing dynamic dependencies: {entries - objects}'
assert 'B06/Mercante03' in (walk/'B06/B06Rig.cs').read_text(encoding='utf-8')
assert 'B06/Mercante03' in (guided/'C4Stage.cs').read_text(encoding='utf-8')
menu = (walk/'Editor/C4Tools.cs').read_text(encoding='utf-8')
assert '"Kings/Factory/B17 Taverna/"' in menu
for action in ('Apri Authoring','Genera e verifica Runtime','Prova Authoring','Prova Runtime','Registra MP4 in Play'):
    assert f'[MenuItem(Menu+"{action}")]' in menu, action

# GUIDs supplied by Unity and installed packages do not live in Assets.
# Traverse local links only. Unreached files require review, never automatic deletion.
def links(p):
    for guid in re.findall(rb'guid:\s*([0-9a-f]{32})', p.read_bytes()):
        target = by_guid.get(guid.decode('ascii'))
        if target in objects:
            yield target

seen = set()
pending = list(entries) + list((root/'ProjectSettings').glob('*.asset'))
while pending:
    p = pending.pop()
    if p in seen:
        continue
    seen.add(p)
    if p.suffix in {'.unity','.prefab','.mat','.asset','.controller','.anim'}:
        pending.extend(links(p))
    if p in objects:
        pending.extend(links(Path(str(p)+'.meta')))
# Unity compiles source and assemblies independently of asset references.
review = sorted(p.relative_to(root) for p in objects - seen
                if p.suffix not in {'.cs','.asmdef','.asmref'} and p.name != 'package.json')
print(f'{len(objects)} files in Assets, {len(by_guid)} unique GUIDs, '
      f'{sum(p.suffix == ".prefab" for p in seen)} reachable prefabs.')
for p in review:
    print('Check dynamic usage:', p)
assert expected <= seen
assert not review, 'Review files outside the known benchmark dependencies.'
