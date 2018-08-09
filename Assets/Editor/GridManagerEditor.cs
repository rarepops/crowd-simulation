using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GridManager))]
public class GridManagerEditor : Editor
{
    public override void  OnInspectorGUI()
    {
        DrawDefaultInspector();

        GridManager manager = (GridManager)target;
        if (GUILayout.Button("Generate Grid"))
        {
            manager.InitializeTiles();
        }
    }
}
