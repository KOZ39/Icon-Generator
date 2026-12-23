using System.Linq;
using UnityEngine;

namespace KOZ39.IconGenerator
{
    internal static class CaptureDirection
    {
        private const float BehindRatio = 0.8f;
        private const float BehindDistance = 0.15f;
        private const float AboveHeadDistance = 0.1f;
        private const float TailTopRatio = 0.5f;
        private const float OneSideRatio = 0.95f;
        private const float FlatRatio = 0.2f;

        internal static Vector3 Choose(CaptureClone clone)
        {
            var avatars = clone.OriginalRenderers.Select(FindAvatar).Distinct().Take(2).ToArray();

            if (avatars.Length != 1 || avatars[0] == null)
            {
                return IconGeneratorSettings.GetCameraPreset("Front");
            }

            var animator = avatars[0];
            var (item, size) = clone.FindLargestItem();

            if (size.z < Mathf.Min(size.x, size.y) * FlatRatio && IsHeld(clone, animator))
            {
                return (
                    item.rotation * Quaternion.Euler(IconGeneratorSettings.GetCameraPreset("Front"))
                ).eulerAngles;
            }

            var root = clone.EnsureTransform(animator.transform);
            var toAvatar = Matrix4x4.TRS(root.position, root.rotation, Vector3.one).inverse;
            var hips = BonePosition(HumanBodyBones.Hips);
            var head = BonePosition(HumanBodyBones.Head);
            var placement = new CapturePlacement(clone.Renderers, toAvatar, hips, head);

            var preset = ChoosePreset(
                placement,
                hips,
                head,
                BonePosition(HumanBodyBones.LeftLowerLeg).y
            );
            var angles = IconGeneratorSettings.GetCameraPreset(preset);

            if (PhysBoneGravity.TurnsUpsideDown(clone, animator, toAvatar, placement.Center))
            {
                angles = new Vector3(-angles.x, angles.y, 180);
            }

            return (root.rotation * Quaternion.Euler(angles)).eulerAngles;

            Vector3 BonePosition(HumanBodyBones bone) =>
                toAvatar.MultiplyPoint3x4(
                    clone.EnsureTransform(animator.GetBoneTransform(bone)).position
                );
        }

        private static bool IsHeld(CaptureClone clone, Animator avatar)
        {
            var hands = new[] { HumanBodyBones.LeftHand, HumanBodyBones.RightHand };

            return hands
                .Select(avatar.GetBoneTransform)
                .Any(hand =>
                    hand != null
                    && clone.OriginalRenderers.All(renderer =>
                        CaptureHierarchy.IsAttached(renderer, hand)
                    )
                );
        }

        private static string ChoosePreset(
            CapturePlacement placement,
            Vector3 hips,
            Vector3 head,
            float kneeHeight
        )
        {
            var torsoHeight = head.y - hips.y;
            var top = placement.Maximum.y;
            var belowKnees = top < kneeHeight;
            var aboveHead = placement.Minimum.y > head.y + torsoHeight * AboveHeadDistance;

            if (
                !belowKnees
                && !aboveHead
                && placement.BehindRatio >= BehindRatio
                && placement.AverageDepth <= -torsoHeight * BehindDistance
            )
            {
                var size = placement.Maximum - placement.Minimum;

                return size.z > size.x && top < hips.y + torsoHeight * TailTopRatio
                    ? "Right"
                    : "Back";
            }

            if (placement.LeftRatio >= OneSideRatio)
            {
                return "DiagonalLeft";
            }

            return belowKnees || placement.RightRatio >= OneSideRatio ? "DiagonalRight" : "Front";
        }

        private static Animator FindAvatar(Renderer renderer) =>
            renderer
                .GetComponentsInParent<Animator>(true)
                .LastOrDefault(animator =>
                    animator.isHuman
                    && animator.GetBoneTransform(HumanBodyBones.Hips) != null
                    && animator.GetBoneTransform(HumanBodyBones.Head) != null
                    && animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg) != null
                );
    }
}
