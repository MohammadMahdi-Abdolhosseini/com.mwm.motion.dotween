using UnityEditor;
using UnityEngine.UIElements;

namespace Mwm.Motion.DOTween.Inspectors
{
    [CustomEditor(typeof(DOMoveAnimator))]
    [CanEditMultipleObjects]
    internal sealed class DOMoveAnimatorEditor : ComponentInspector
    {
        protected override string Title => "Move Tween";

        protected override void AddActions(VisualElement root)
        {
            if (targets.Length != 1) return;
            var component = (DOMoveAnimator)target;
            AddAction(root, "Move In", () => component.MoveIn());
            AddAction(root, "Move Out", () => component.MoveOut());
        }
    }
}
