using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SelectionBase]
public class Tile : MonoBehaviour
{
    [HideInInspector]
    public GridManager Manager;
    public int xPos;
    public int zPos;

    [SerializeField]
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

    [HideInInspector]
    public bool Computing;
    [HideInInspector]
    public bool Computed;
    [HideInInspector]
    public int[] DistanceField;
    [HideInInspector]
    public Vector3[] VectorField;
    [HideInInspector]
    public int MaxDistance;
    [HideInInspector]
    public GameObject ObstacleReference;
    public Tile[] Neighbors = new Tile[4];

    [Space(20),Header("Debug")]
    public TileGizmo GizmoType;

    private void Awake()
    {
        ObstacleReference = transform.GetChild(0).gameObject;
    }

    private void OnEnable()
    {
        ObstacleReference.SetActive(Obstacle);
    }

    public void ComputeTile()
    {
        if (!Computed || !Computing)
        {
            Computing = true;
            Manager.ComputeFields(this);
            Computed = true;
        }
    }

    public void ResetTileFields()
    {
        Computing = false;
        Computed = false;
        DistanceField = null;
        VectorField = null;
    }

    public void ToggleBlock()
    {
        ResetTileFields();
        Obstacle = !Obstacle;
    }

    public void OnDrawGizmosSelected()
    {
        if (Computed && GizmoType != TileGizmo.None)
        {
            var scale = Manager.Scale;
            Vector3 heightCubeVector = new Vector3(0, scale / 2, 0);
            Vector3 planeVector = new Vector3(scale, 0.001f, scale);
            float distanceHeightIncrement = 1.0f / MaxDistance;
            Vector3 distanceHeightIncrementVector = new Vector3(scale, distanceHeightIncrement*scale, scale);

            for (int i = 0; i < Manager.Length; ++i)
            {
                for (int j = 0; j < Manager.Width; ++j)
                {
                    var pos = Manager.GetWorldPosition(j, i);
                    if (Manager.Tiles[i * Manager.Width + j].Obstacle)
                    {
                        Gizmos.color = Color.black;
                        //Gizmos.DrawCube(pos + heightCubeVector, Vector3.one * scale);
                    }
                    else if (DistanceField[i * Manager.Width + j] == -1)
                    {
                        if (GizmoType == TileGizmo.DistanceField)
                        {
                            Gizmos.color = Color.red;
                            Gizmos.DrawCube(pos, planeVector);
                        }
                    }
                    else if (DistanceField[i * Manager.Width + j] != 0)
                    {
                        var increment = distanceHeightIncrement * DistanceField[i * Manager.Width + j];
                        if (GizmoType == TileGizmo.DistanceField)
                        {
                            Gizmos.color = new Color(0, 0.6f - increment / 0.6f, 1 - increment);
                            Gizmos.DrawCube(pos + new Vector3(0, scale - increment*scale, 0), distanceHeightIncrementVector);
                        }
                        else
                        {
                            Gizmos.color = new Color(0.33f,0.66f,1);
                            Gizmos.DrawLine(pos + heightCubeVector / 10, pos + heightCubeVector / 10 + VectorField[i * Manager.Width + j] * scale / 2f);
                        }
                    }
                }
            }

            Gizmos.color = Color.green;
            Gizmos.DrawCube(Manager.GetWorldPosition(xPos, zPos) + heightCubeVector, Vector3.one * scale);
        }
    }
}
