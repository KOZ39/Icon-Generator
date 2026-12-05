using UnityEngine.UIElements;

namespace KOZ39.IconGenerator
{
    internal static class UIEventExtensions
    {
        internal static void PreventDefaultAction(this EventBase uiEvent)
        {
#if UNITY_2023_2_OR_NEWER
            // PreventDefault also calls StopPropagation here, and every caller already does that.
            (uiEvent.target as VisualElement)?.focusController?.IgnoreEvent(uiEvent);
#else
            uiEvent.PreventDefault();
#endif
        }
    }
}
