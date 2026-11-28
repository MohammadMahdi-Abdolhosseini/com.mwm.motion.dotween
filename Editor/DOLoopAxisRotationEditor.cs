using UnityEditor;
using UnityEngine.UIElements;

namespace Mwm.Motion.DOTween.Inspectors
{
    [CustomEditor(typeof(DOLoopAxisRotation))]
    [CanEditMultipleObjects]
    internal sealed class DOLoopAxisRotationEditor : ComponentInspector
    {
        protected override string Title => "Rotation Loop";
        protected override string[] RequiredReferences => new[] { "tickDriver" };
    }
}
