"""Verify the shipped source mesh and takes with Blender 4.3 in background mode."""
from pathlib import Path
import math
import bpy
import numpy as np

root = Path(__file__).resolve().parents[2] / "Assets"
fbx = root / "FactoryTests/FreeWalk/Resources/KM_Factory_MercanteA2.fbx"
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(fbx))
scene = bpy.context.scene
rig, = [o for o in scene.objects if o.type == "ARMATURE"]
mesh, = [o for o in scene.objects if o.type == "MESH"]
mesh.data.calc_loop_triangles()
assert len(mesh.data.vertices) == 10905 and len(mesh.data.loop_triangles) == 21336
assert len(mesh.data.uv_layers) == 1
assert all(1 <= len(v.groups) <= 4 for v in mesh.data.vertices)
required = ["Hips", "UpperChest", "Head"]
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
for name, frames in (("wait", 144), ("walk", 56)):
    take, = [a for a in bpy.data.actions if name in a.name]
    rig.animation_data.action = take
    begin, end = map(int, take.frame_range)
    assert end - begin == frames
    samples, pelvis = [], []
    for frame in range(begin, end + 1):
        scene.frame_set(frame)
        obj = mesh.evaluated_get(graph)
        obj.data.vertices.foreach_get("co", data)
        m = np.array(obj.matrix_world)
        samples.append(data.reshape(-1, 3) @ m[:3, :3].T + m[:3, 3])
        pelvis.append(rig.matrix_world @ rig.pose.bones["Hips"].head)
    positions = np.array(samples)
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
print("OK · Tripo source, weights, two takes, in-place loops, opaque B17 clearance")
