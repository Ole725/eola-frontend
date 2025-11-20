using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

[CustomEditor(typeof(UIWindow),true)]
public class UIWindowDrawer : Editor
{

    UIWindow uiWindow;
    public override void OnInspectorGUI()
    {
        uiWindow = (UIWindow)target;


        base.OnInspectorGUI();

        GUILayout.Space(10);
        GUILayout.BeginVertical("Editor Buttons","window");
        if (GUILayout.Button("Open"))
        {
            uiWindow.OpenPanel();
        }
        if (GUILayout.Button("Close"))
        {
            uiWindow.ClosePanel();
        }
        GUILayout.EndVertical();
    }
}
