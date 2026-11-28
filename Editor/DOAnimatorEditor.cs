using UnityEditor;
using UnityEngine.UIElements;

namespace Mwm.Motion.DOTween.Inspectors
{
    [CustomEditor(typeof(DORippleAnimator))]
    [CanEditMultipleObjects]
    internal sealed class DOAnimatorEditor : ComponentInspector
    {
        protected override string Title => "Ripple Tween";

        protected override void AddActions(VisualElement root)
        {
            if (targets.Length != 1) return;
            var component = (DORippleAnimator)target;
            AddAction(root, "Ripple In", () => component.PlayRippleInEffect());
            AddAction(root, "Ripple Out", () => component.PlayRippleOutEffect());
            AddAction(root, "Pulse", () => component.PlayRipplePulseEffect());
            AddAction(root, "Fade Ripple In", () => component.PlayFadeInRippleEffect());
            AddAction(root, "Fade Ripple Out", () => component.PlayFadeOutRippleEffect());
        }
    }
}
