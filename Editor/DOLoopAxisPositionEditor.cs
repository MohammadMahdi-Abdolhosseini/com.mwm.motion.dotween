using UnityEditor;
using UnityEngine.UIElements;

namespace Mwm.Motion.DOTween.Inspectors
{
    [CustomEditor(typeof(DOLoopAxisPosition))]
    [CanEditMultipleObjects]
    internal sealed class DOLoopAxisPositionEditor : ComponentInspector
    {
        protected override string Title => "Position Loop";
        protected override string[] RequiredReferences => new[] { "tickDriver" };
    }
}
