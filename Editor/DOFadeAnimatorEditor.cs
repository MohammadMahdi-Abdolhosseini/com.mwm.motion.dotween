using UnityEditor;
using UnityEngine.UIElements;

namespace Mwm.Motion.DOTween.Inspectors
{
    [CustomEditor(typeof(DOFadeAnimator))]
    [CanEditMultipleObjects]
    internal sealed class DOFadeAnimatorEditor : ComponentInspector
    {
        protected override string Title => "Fade Tween";

        protected override void AddActions(VisualElement root)
        {
            if (targets.Length != 1) return;
            var component = (DOFadeAnimator)target;
            AddAction(root, "Fade In", () => component.FadeIn());
            AddAction(root, "Fade Out", () => component.FadeOut());
        }
    }
}
