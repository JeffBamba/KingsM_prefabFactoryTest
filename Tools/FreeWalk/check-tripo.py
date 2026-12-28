"""Verify the archived A2 source mesh and takes with Blender 4.3 in background mode."""
from pathlib import Path
import math
import bpy
import numpy as np

root = Path(__file__).resolve().parents[2] / "Assets"
fbx = root.parent / "SourceArt/FreeWalk/A2/KM_Factory_MercanteA2.fbx"
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(fbx))
scene = bpy.context.scene
rig, = [o for o in scene.objects if o.type == "ARMATURE"]
mesh, = [o for o in scene.objects if o.type == "MESH"]
mesh.data.calc_loop_triangles()
assert len(mesh.data.vertices) == 11805 and len(mesh.data.loop_triangles) == 23016
assert len(mesh.data.uv_layers) == 1
assert all(1 <= len(v.groups) <= 4 for v in mesh.data.vertices)
required = ["Hips", "UpperChest", "Head", "Pouch", "Pipe"]
assert scene.render.fps == 30 and len(bpy.data.actions) == 3
assert len(rig.pose.bones) == 69 and len(mesh.vertex_groups) == 62
for side in ("Right_", "Left_"):
    required.extend(side + n for n in ("UpperArm", "LowerArm", "Hand", "MiddleProximal",
                                      "UpperLeg", "LowerLeg", "Foot", "Toes"))
assert all(n in rig.pose.bones for n in required)
wall = np.fromfile(root / "B17/Data/Proiezione.bytes", "<f4").reshape(-1, 3)[:, 2].min()
graph = bpy.context.evaluated_depsgraph_get()
data = np.empty(3 * len(mesh.data.vertices), dtype=np.float32)
sine = math.sin(math.radians(15))
cosine = math.cos(math.radians(15))
focal = 870 * 3840 / 1182
print(f"A2 · {len(rig.pose.bones)} bones, {len(mesh.vertex_groups)} groups, wall min Z {wall:.4f}")
join = None
for name, frames in (("relax", 240), ("wait", 480), ("walk", 64)):
    take, = [a for a in bpy.data.actions if name in a.name]
    rig.animation_data.action = take
    begin, end = map(int, take.frame_range)
    assert end - begin == frames
    samples, pelvis, props, feet = [], [], [], []
    for frame in range(begin, end + 1):
        scene.frame_set(frame)
        obj = mesh.evaluated_get(graph)
        obj.data.vertices.foreach_get("co", data)
        m = np.array(obj.matrix_world)
        samples.append(data.reshape(-1, 3) @ m[:3, :3].T + m[:3, 3])
        pelvis.append(rig.matrix_world @ rig.pose.bones["Hips"].head)
        props.append([rig.pose.bones[n].scale.x for n in ("Pouch","Pipe")])
        feet.append([tuple(rig.matrix_world @ rig.pose.bones[n].head) for n in ("Left_Foot","Right_Foot")])
    positions = np.array(samples)
    props = np.asarray(props)
    if name == "wait":
        assert np.max(np.abs(join - positions[0])) < .00001
        assert props[124,0] > .99 and props[238,1] > .99 and props[324,1] > .99
        assert props[0].max() < .002 and props[-1].max() < .002
    else:
        assert props.max() < .002
    if name == "relax":
        join = positions[0].copy()
    if name == "walk":
        assert abs(4 * 60 * scene.render.fps / frames - 112.5) < .001
        for i in range(4):
            support = np.array(feet)[i*16+5:i*16+12,i%2,:]
            assert np.max(np.linalg.norm(support-support[0], axis=1)) < .001
        assert np.max(np.abs(positions[:,:,2].min(axis=1))) < .001
    delta = np.array(pelvis[-1] - pelvis[0])
    assert abs(delta[1] + (1.476 if name == "walk" else 0)) < .002
    positions -= np.linspace(0, 1, frames + 1)[:, None, None] * delta
    seam = np.linalg.norm(positions[0] - positions[-1], axis=1).max()
    assert seam < .002 and np.isfinite(positions).all()
    assert np.abs(positions[:, :, 2].min(axis=1)).max() < .025
    # Max footprint in depth for any yaw, including between eight cardinal samples.
    radius = np.hypot(positions[:, :, 0], positions[:, :, 1]) + .02
    extent = (radius*cosine + np.abs(positions[:, :, 2])*sine).max()
    z = 1.65 * (1 + extent * 676 / (.992 * cosine * focal))
    assert z < wall
    print(f"{take.name} · samples {frames+1}, travel {-delta[1]:.5f}, seam {seam:.6f}, max Z {z:.4f}")
print("OK · Tripo source, weights, three takes, 112.5 steps/min, four plants, matched idles, in-place loops, opaque B17 clearance")
