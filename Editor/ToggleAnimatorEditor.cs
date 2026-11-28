using UnityEditor;
using UnityEngine.UIElements;

namespace Mwm.Motion.DOTween.Inspectors
{
    [CustomEditor(typeof(ToggleAnimator))]
    [CanEditMultipleObjects]
    internal sealed class ToggleAnimatorEditor : ComponentInspector
    {
        protected override string Title => "Toggle Animator";
        protected override string[] RequiredReferences => new[] { "tickDriver" };

        protected override void AddActions(VisualElement root)
        {
            if (targets.Length != 1) return;
            var component = (ToggleAnimator)target;
            AddAction(root, "Refresh Targets From Children", () =>
            {
                Undo.RecordObject(component, "Refresh ToggleAnimator targets");
                component.RefreshTargetsFromChildren();
                PrefabUtility.RecordPrefabInstancePropertyModifications(component);
            }, playMode: false);
        }
    }
}
