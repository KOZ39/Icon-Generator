using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KOZ39.IconGenerator
{
    internal sealed class CapturePlacement
    {
        private const int SampleCount = 20000;

        private readonly Vector3 _hips;
        private readonly Vector3 _head;
        private readonly int _step;
        private int _visitedCount;
        private int _count;
        private int _leftCount;
        private int _rightCount;
        private int _behindCount;
        private double _depthSum;
        private Vector3 _sum;

        internal Vector3 Minimum { get; private set; } = Vector3.positiveInfinity;
        internal Vector3 Maximum { get; private set; } = Vector3.negativeInfinity;
        internal Vector3 Center => _sum / _count;
        internal float LeftRatio => (float)_leftCount / _count;
        internal float RightRatio => (float)_rightCount / _count;
        internal float BehindRatio => (float)_behindCount / _count;
        internal float AverageDepth => (float)(_depthSum / _count);

        internal CapturePlacement(
            IReadOnlyCollection<Renderer> renderers,
            Matrix4x4 toAvatar,
            Vector3 hips,
            Vector3 head
        )
        {
            _hips = hips;
            _head = head;
            _step = 1 + renderers.Sum(renderer => GetMesh(renderer).vertexCount) / SampleCount;
            var baked = new Mesh { hideFlags = HideFlags.HideAndDontSave };

            try
            {
                foreach (var renderer in renderers)
                {
                    var mesh = GetMesh(renderer);

                    if (renderer is SkinnedMeshRenderer skin)
                    {
                        skin.BakeMesh(baked, true);
                        mesh = baked;
                    }

                    AddMesh(mesh, toAvatar * renderer.transform.localToWorldMatrix);
                }
            }
            finally
            {
                Object.DestroyImmediate(baked);
            }
        }

        private static Mesh GetMesh(Renderer renderer) =>
            renderer is SkinnedMeshRenderer skin
                ? skin.sharedMesh
                : renderer.GetComponent<MeshFilter>().sharedMesh;

        private void AddMesh(Mesh mesh, Matrix4x4 matrix)
        {
            if (!mesh.isReadable)
            {
                var corners = new List<Vector3>(8);
                CaptureClone.AddCorners(mesh.bounds, matrix, corners);
                corners.ForEach(Add);
                return;
            }

            var vertices = mesh.vertices;
            var added = new bool[vertices.Length];

            for (var i = 0; i < mesh.subMeshCount; i++)
            {
                // MA Mesh Cutter and extracted areas keep the vertices of removed triangles.
                foreach (var index in mesh.GetIndices(i))
                {
                    if (!added[index])
                    {
                        added[index] = true;

                        if (_visitedCount++ % _step == 0)
                        {
                            Add(matrix.MultiplyPoint3x4(vertices[index]));
                        }
                    }
                }
            }
        }

        private void Add(Vector3 point)
        {
            var depth =
                point.z
                - Mathf.Lerp(_hips.z, _head.z, Mathf.InverseLerp(_hips.y, _head.y, point.y));

            _count++;
            _sum += point;
            _depthSum += depth;
            Minimum = Vector3.Min(Minimum, point);
            Maximum = Vector3.Max(Maximum, point);

            if (depth < 0)
            {
                _behindCount++;
            }

            if (point.x < 0)
            {
                _leftCount++;
            }
            else if (point.x > 0)
            {
                _rightCount++;
            }
        }
    }
}
