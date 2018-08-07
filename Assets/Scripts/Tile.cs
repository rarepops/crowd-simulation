using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tile : MonoBehaviour
{
    public GridManager Manager;
    public int xPos;
    public int zPos;

    private bool m_Obstacle;
    public bool Obstacle
    {
        get
        {
            return m_Obstacle;
        }
        set
        {
            m_Obstacle = value;
            ObstacleReference.SetActive(m_Obstacle);
        }
    }

    public bool Computed;
    public int[][] DistanceField;
    public Vector3[][] VectorField;
    public int maxDistance;
    public GameObject ObstacleReference;
    public Tile[] Neighbors = new Tile[4];
    public TileGizmo GizmoType;

    private void Awake()
    {
        ObstacleReference = transform.GetChild(0).gameObject;
    }

    private void OnEnable()
    {
        ObstacleReference.SetActive(Obstacle);
    }

    private void OnValidate()
    {
        ObstacleReference.SetActive(Obstacle);
    }

    public void OnDrawGizmosSelected()
    {
        if (Computed && GizmoType != TileGizmo.None)
        {
            var scale = Manager.Scale;
            Vector3 heightCubeVector = new Vector3(0, scale / 2, 0);
            Vector3 planeVector = new Vector3(scale, 0.001f, scale);
            float distanceHeightIncrement = 1.0f / maxDistance;
            Vector3 distanceHeightIncrementVector = new Vector3(scale, distanceHeightIncrement, scale);

            for (int i = 0; i < Manager.Length; ++i)
            {
                for (int j = 0; j < Manager.Width; ++j)
                {
                    var pos = Manager.GetWorldPosition(j, i);
                    if (Manager.Tiles[i][j].Obstacle)
                    {
                        Gizmos.color = Color.black;
                        //Gizmos.DrawCube(pos + heightCubeVector, Vector3.one * scale);
                    }
                    else if (DistanceField[i][j] == -1)
                    {
                        if (GizmoType == TileGizmo.DistanceField)
                        {
                            Gizmos.color = Color.red;
                            Gizmos.DrawCube(pos, planeVector);
                        }
                    }
                    else if (DistanceField[i][j] != 0)
                    {
                        var increment = distanceHeightIncrement * DistanceField[i][j];
                        if (GizmoType == TileGizmo.DistanceField)
                        {
                            Gizmos.color = new Color(0, 0.5f - increment / 0.5f, 1 - increment);
                            Gizmos.DrawCube(pos + new Vector3(0, 1.0f - increment, 0), distanceHeightIncrementVector);
                        }
                        else
                        {
                            Gizmos.color = Color.magenta;
                            Gizmos.DrawLine(pos + heightCubeVector / 10, pos + heightCubeVector / 10 + VectorField[i][j] / 3.5f);
                        }
                    }
                }
            }

            Gizmos.color = Color.green;
            Gizmos.DrawCube(Manager.GetWorldPosition(xPos, zPos) + heightCubeVector, Vector3.one * scale);
        }
    }
}
