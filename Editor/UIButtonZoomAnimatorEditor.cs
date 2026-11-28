using UnityEditor;
using UnityEngine.UIElements;

namespace Mwm.Motion.DOTween.Inspectors
{
    [CustomEditor(typeof(UIButtonZoomAnimator))]
    [CanEditMultipleObjects]
    internal sealed class UIButtonZoomAnimatorEditor : ComponentInspector
    {
        protected override string Title => "Button Zoom";

        protected override void AddActions(VisualElement root)
        {
            if (targets.Length != 1) return;
            var component = (UIButtonZoomAnimator)target;
            AddAction(root, "Preview Click", component.PlayClick);
        }
    }
}
