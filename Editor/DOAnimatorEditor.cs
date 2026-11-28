using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DORippleAnimator))]
public class DOAnimatorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        DORippleAnimator doAnimator = (DORippleAnimator)target;
        EditorGUILayout.Space();

        if (Application.isPlaying)
        {
            GUILayout.BeginVertical("box");
            GUILayout.Label("Ripple Effects", EditorStyles.boldLabel);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("In"))
            {
                doAnimator.PlayRippleInEffect();
            }
            if (GUILayout.Button("Out"))
            {
                doAnimator.PlayRippleOutEffect();
            }
            if (GUILayout.Button("Pulse"))
            {
                doAnimator.PlayRipplePulseEffect();
            }
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();

            GUILayout.BeginVertical("box");
            GUILayout.Label("Fade Ripple Effects", EditorStyles.boldLabel);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("In"))
            {
                doAnimator.PlayFadeInRippleEffect();
            }
            if (GUILayout.Button("Out"))
            {
                doAnimator.PlayFadeOutRippleEffect();
            }
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
        }
    }
}
