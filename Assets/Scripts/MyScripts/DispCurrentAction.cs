using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class DispCurrentAction : MonoBehaviour
{
    public List<string> currentActionName;

    private void Start()
    {
        currentActionName = new List<string>();
    }

    public void StartAction (string actionName)
    {
        currentActionName.Add(actionName);
    }

    public void EndAction (string actionName)
    {
        currentActionName.Remove(actionName);
    }
}

[CustomEditor(typeof(DispCurrentAction))]
public class DispAction : Editor
{
    Vector3 dispPosition = new Vector3(-0.1f, 1.35f, 0.15f);
    void OnSceneGUI()
    {
        DispCurrentAction originScript = target as DispCurrentAction;
        if (originScript.currentActionName != null)
        {
            string names = "";
            foreach (string actionName in originScript.currentActionName)
            {
                names += actionName + "\n";
            }
            GUIStyle style = new GUIStyle();
            style.normal.textColor = Color.white;
            style.fontSize = 22;

            Handles.BeginGUI();
            Vector2 pos2D = HandleUtility.WorldToGUIPoint(dispPosition);
            GUI.Label(new Rect(pos2D.x, pos2D.y, 200, 200), names, style);
            Handles.EndGUI();
        }

    }
}