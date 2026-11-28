using UnityEditor;
using UnityEngine.UIElements;

namespace Mwm.Motion.DOTween.Inspectors
{
    [CustomEditor(typeof(DOAnchorPosAnimator))]
    [CanEditMultipleObjects]
    internal sealed class DOAnchorPosAnimatorEditor : ComponentInspector
    {
        protected override string Title => "Anchored Position Tween";
        protected override string[] RequiredReferences => new[] { "rectTransform" };

        protected override void AddActions(VisualElement root)
        {
            if (targets.Length != 1) return;
            var component = (DOAnchorPosAnimator)target;
            AddAction(root, "Move In", () => component.MoveIn());
            AddAction(root, "Move Out", () => component.MoveOut());
        }
    }
}
