using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

[CustomEditor(typeof(UINavigationButton), true)]
public class UINavigationButtonDrawer : ButtonEditor
{
    SerializedProperty openPanelOnClick;
    SerializedProperty closeOpenWindows;
    protected override void OnEnable()
    {
        base.OnEnable();
        openPanelOnClick = serializedObject.FindProperty("OpenPanelOnClick");
        closeOpenWindows = serializedObject.FindProperty("CloseOpenWindows");
    }
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        EditorGUILayout.PropertyField(openPanelOnClick);
        EditorGUILayout.PropertyField(closeOpenWindows);
        serializedObject.ApplyModifiedProperties();
        base.OnInspectorGUI();
    }
}
