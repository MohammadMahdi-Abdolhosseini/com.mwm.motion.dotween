using UnityEditor;
using UnityEngine.UIElements;

namespace Mwm.Motion.DOTween.Inspectors
{
    [CustomEditor(typeof(DOZoomAnimator))]
    [CanEditMultipleObjects]
    internal sealed class DOZoomAnimatorEditor : ComponentInspector
    {
        protected override string Title => "Zoom Tween";

        protected override void AddActions(VisualElement root)
        {
            if (targets.Length != 1) return;
            var component = (DOZoomAnimator)target;
            AddAction(root, "Zoom In", () => component.ZoomIn());
            AddAction(root, "Zoom Out", () => component.ZoomOut());
        }
    }
}
