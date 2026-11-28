using UnityEditor;
using UnityEngine.UIElements;

namespace Mwm.Motion.DOTween.Inspectors
{
    [CustomEditor(typeof(DOFlashAnimator))]
    [CanEditMultipleObjects]
    internal sealed class DOFlashAnimatorEditor : ComponentInspector
    {
        protected override string Title => "Flash Tween";

        protected override void AddActions(VisualElement root)
        {
            if (targets.Length != 1) return;
            var component = (DOFlashAnimator)target;
            AddAction(root, "Play Flash", component.PlayFlash);
        }
    }
}
