using UnityEditor;
using UnityEngine.UIElements;

namespace Mwm.Motion.DOTween.Inspectors
{
    [CustomEditor(typeof(DOForwardAnimator))]
    [CanEditMultipleObjects]
    internal sealed class DOForwardAnimatorEditor : ComponentInspector
    {
        protected override string Title => "Forward Tween";

        protected override void AddActions(VisualElement root)
        {
            if (targets.Length != 1) return;
            var component = (DOForwardAnimator)target;
            AddAction(root, "Move In", () => component.MoveIn());
            AddAction(root, "Move Out", () => component.MoveOut());
        }
    }
}
