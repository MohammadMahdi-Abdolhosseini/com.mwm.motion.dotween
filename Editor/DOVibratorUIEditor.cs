using UnityEditor;
using UnityEngine.UIElements;

namespace Mwm.Motion.DOTween.Inspectors
{
    [CustomEditor(typeof(DOVibratorUI))]
    [CanEditMultipleObjects]
    internal sealed class DOVibratorUIEditor : ComponentInspector
    {
        protected override string Title => "UI Vibration";
        protected override string[] RequiredReferences => new[] { "target" };

        protected override void AddActions(VisualElement root)
        {
            if (targets.Length != 1) return;
            var component = (DOVibratorUI)target;
            AddAction(root, "Vibrate", component.Vibrate);
            AddAction(root, "Stop", component.Stop);
        }
    }
}
