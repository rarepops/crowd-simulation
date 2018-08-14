using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Tile)),CanEditMultipleObjects]
public class TileEditor : Editor
{
    public override void  OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (GUILayout.Button("Toggle Obstacle"))
        {
            foreach (var tile in Selection.gameObjects)
            {
                tile.GetComponent<Tile>().ToggleBlock();
            }
        }
    }
}
