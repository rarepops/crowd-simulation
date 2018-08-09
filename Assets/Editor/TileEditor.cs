using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Tile))]
public class TileEditor : Editor
{
    public override void  OnInspectorGUI()
    {
        DrawDefaultInspector();

        Tile manager = (Tile)target;
        if (GUILayout.Button("Toggle Obstacle"))
        {
            manager.ToggleBlock();
        }
    }
}
