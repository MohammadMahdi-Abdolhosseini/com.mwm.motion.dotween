using UnityEditor;
using UnityEngine.UIElements;

namespace Mwm.Motion.DOTween.Inspectors
{
    [CustomEditor(typeof(CounterUI))]
    [CanEditMultipleObjects]
    internal sealed class CounterUIEditor : ComponentInspector
    {
        protected override string Title => "Animated Counter";
        protected override string[] RequiredReferences => new[] { "textMesh" };

        protected override void AddActions(VisualElement root)
        {
            if (targets.Length != 1) return;
            var component = (CounterUI)target;
            AddAction(root, "Preview Count", component.Test);
            AddAction(root, "Reset Count", () => component.ResetCounter());
        }
    }
}
