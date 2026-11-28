using UnityEditor;
using UnityEngine.UIElements;

namespace Mwm.Motion.DOTween.Inspectors
{
    [CustomEditor(typeof(DOLoopAxisScale))]
    [CanEditMultipleObjects]
    internal sealed class DOLoopAxisScaleEditor : ComponentInspector
    {
        protected override string Title => "Scale Loop";
        protected override string[] RequiredReferences => new[] { "tickDriver" };
    }
}
