using System.Collections.Generic;
using UnityEngine;

namespace Kings.B17
{
    internal sealed partial class B17Stage
    {
        // Keep the original material runs in painter's order. Sorting by material across
        // a different blend would change the positions of the smoke, A2 and the table.
        readonly List<Part> layersToPack = new List<Part>();
        readonly List<Batch> batches = new List<Batch>();
        public bool Packed { get; private set; }

        sealed class Part
        {
            public MeshRenderer renderer;
            public Mesh mesh;
            public int tile = -1, alpha = -1;
            public float crop;

            public int order;
            public bool separate=false;
            public Material material;
            public int[] indices;
            public Vector3[] initial;
            public Vector2[] uv;
            public Color32[] color;
            public Batch batch;
            public int firstVertex, firstIndex;
            bool visible = true;
            bool hasPose;
            B17Motion.Pose lastPose;

            public void Show(bool value)
            {
                if (batch == null) { renderer.enabled = value; return; }
                if (value == visible) return;
                visible = value;
                batch.SetVisibility(this, value);
            }

            // Compare individual floats. Vector2.operator == would suppress small movements.
            public bool NeedsCorners(B17Motion.Pose pose, float nextCrop)
            {
                if (batch == null) return true;
                if (hasPose && crop == nextCrop && lastPose.left == pose.left && lastPose.right == pose.right &&
                    lastPose.origin.x == pose.origin.x && lastPose.origin.y == pose.origin.y &&
                    lastPose.across.x == pose.across.x && lastPose.across.y == pose.across.y &&
                    lastPose.down.x == pose.down.x && lastPose.down.y == pose.down.y) return false;
                lastPose = pose;
                hasPose = true;
                return true;
            }

            public void Positions(Vector3[] values)
            {
                if (batch == null)
                {
                    mesh.vertices = values;
                    mesh.RecalculateBounds();
                    return;
                }
                // The articulated legs can remain completely still while A2's head moves.
                if (values.Length > 4)
                {
                    int i = 0;
                    for (; i < values.Length; i++)
                    {
                        var old = batch.vertices[firstVertex+i];
                        var next = values[i];
                        if (next.x != old.x || next.y != old.y || next.z != old.z) break;
                    }
                    if (i == values.Length) return;
                }
                System.Array.Copy(values, 0, batch.vertices, firstVertex, values.Length);
                batch.positionsDirty = true;
            }

            public void UVs(Vector2[] values)
            {
                if (batch == null) { mesh.uv = values; return; }
                System.Array.Copy(values, 0, batch.uv, firstVertex, values.Length);
                batch.uvDirty = true;
            }

            public void Colors(Color32[] values)
            {
                if (batch == null) { mesh.colors32 = values; return; }
                System.Array.Copy(values, 0, batch.colors, firstVertex, values.Length);
                batch.colorsDirty = true;
            }
        }

        sealed class Batch
        {
            readonly Mesh mesh;
            readonly MeshRenderer renderer;
            readonly int[] indices;
            public readonly Vector3[] vertices;
            public readonly Vector2[] uv;
            public readonly Color32[] colors;
            public bool positionsDirty = true, uvDirty = true, colorsDirty = true;
            bool indicesDirty = true;
            int visible;

            public Batch(Part target, List<Part> items, int start, int end)
            {
                mesh = target.mesh;
                mesh.MarkDynamic();
                mesh.subMeshCount = 1;
                renderer = target.renderer;
                int v = 0, t = 0;
                for (int i = start; i < end; i++)
                {
                    Part part = items[i];
                    part.firstVertex = v;
                    part.firstIndex = t;
                    v += part.initial == null ? 4 : part.initial.Length;
                    t += part.indices.Length;
                }
                vertices = new Vector3[v];
                uv = new Vector2[v];
                colors = new Color32[v];
                indices = new int[t];
                for (int i = start; i < end; i++)
                {
                    Part part = items[i];
                    part.batch = this;
                    SetVisibility(part, true);
                    if (part.initial == null) continue;
                    // Furniture and the legs are strips. Cards receive their channels in Draw.
                    System.Array.Copy(part.initial, 0, vertices, part.firstVertex, part.initial.Length);
                    part.UVs(part.uv);
                    part.Colors(part.color);
                    part.initial = null;
                    part.uv = null;
                    part.color = null;
                }
            }

            public void SetVisibility(Part part, bool show)
            {
                visible += show ? 1 : -1;
                // Hidden triangles collapse to a point. They rasterize no pixels and do
                // not disturb the offsets of the other actors or their cached poses.
                for (int i = 0; i < part.indices.Length; i++)
                    indices[part.firstIndex+i] = show ? part.firstVertex + part.indices[i] : 0;
                indicesDirty = true;
            }

            public void Flush()
            {
                if (indicesDirty) renderer.enabled = visible != 0;
                if (visible == 0)
                {
                    // The next show request marks indices dirty again.
                    indicesDirty = false;
                    return;
                }
                if (positionsDirty) mesh.vertices = vertices;
                if (uvDirty) mesh.uv = uv;
                if (colorsDirty) mesh.colors32 = colors;
                if (indicesDirty) mesh.SetIndices(indices, MeshTopology.Triangles, 0, false);
                if (positionsDirty) mesh.RecalculateBounds();
                positionsDirty = uvDirty = colorsDirty = indicesDirty = false;
            }
        }

        Part Layer(string label, Transform parent, Material material, int order)
        {
            if (!Packed) return BuildMesh(label, parent, material, order);
            var part = new Part { order = order, material = material, indices = Triangles };
            layersToPack.Add(part);
            return part;
        }

        void Pack(Transform root)
        {
            layersToPack.Sort((a,b) => a.order.CompareTo(b.order));
            for (int i = 0; i < layersToPack.Count;)
            {
                Part part = layersToPack[i];
                int end = i+1;
                while (!part.separate && end < layersToPack.Count && !layersToPack[end].separate && layersToPack[end].material == part.material) end++;
                var target = BuildMesh("B17 · strati " + part.order + "–" + layersToPack[end-1].order,
                    root, part.material, part.order);
                batches.Add(new Batch(target, layersToPack, i, end));
                i = end;
            }
            layersToPack.Clear();
        }
    }
}
