using UnityEditor;
using UnityEngine.UIElements;

namespace Mwm.Motion.DOTween.Inspectors
{
    [CustomEditor(typeof(DOLoadingRotation))]
    [CanEditMultipleObjects]
    internal sealed class DOLoadingRotationEditor : ComponentInspector
    {
        protected override string Title => "Loading Rotation";
    }
}
