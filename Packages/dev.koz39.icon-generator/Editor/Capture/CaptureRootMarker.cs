using UnityEngine;

namespace KOZ39.IconGenerator
{
    internal sealed class CaptureRootMarker : ScriptableObject
    {
        [SerializeField]
        internal GameObject root;

        internal static CaptureRootMarker Create(GameObject root)
        {
            var marker = CreateInstance<CaptureRootMarker>();

            marker.hideFlags = HideFlags.HideAndDontSave;
            marker.root = root;

            return marker;
        }
    }
}
