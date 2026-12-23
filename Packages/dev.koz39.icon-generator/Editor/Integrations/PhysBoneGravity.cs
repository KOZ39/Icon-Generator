using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace KOZ39.IconGenerator
{
    internal static class PhysBoneGravity
    {
        private const float MinimumGravity = 0.5f;
        private const float MinimumRise = 0.5f;

        internal static bool TurnsUpsideDown(
            CaptureClone clone,
            Animator avatar,
            Matrix4x4 toAvatar,
            Vector3 center
        ) =>
            FindHeavyRoots(avatar)
                .Any(root =>
                    clone.OriginalRenderers.All(renderer =>
                        CaptureHierarchy.IsAttached(renderer, root)
                    )
                    && (center - toAvatar.MultiplyPoint3x4(clone.EnsureTransform(root).position))
                        .normalized
                        .y > MinimumRise
                );

        private static IEnumerable<Transform> FindHeavyRoots(Animator avatar)
        {
            foreach (var component in avatar.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (component == null || component.GetType().Name != "VRCPhysBone")
                {
                    continue;
                }

                using var physBone = new SerializedObject(component);
                // PhysBones drop gravityFalloff of their gravity in the rest pose.
                var gravity =
                    physBone.FindProperty("gravity").floatValue
                    * (1 - physBone.FindProperty("gravityFalloff").floatValue);

                if (gravity >= MinimumGravity)
                {
                    var root = physBone.FindProperty("rootTransform").objectReferenceValue;

                    yield return root != null ? (Transform)root : component.transform;
                }
            }
        }
    }
}
