using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SelectionBase]
public class Actor : MonoBehaviour
{
    public GridManager Manager;

    public Tile Target;
    public float Speed=1;
    public float Acceleration=1;

    public Vector3 DirectionVector;

    Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        Manager.actors.Add(this);
    }

    private void OnDisable()
    {
        Manager.actors.Remove(this);
    }

    private void Start()
    {
        if (!Target)
        {
            Target = Manager.GetRandomFreeTile();
        }
        Target.ComputeTile();

    }

    private void Update()
    {
        transform.position = Manager.ClampPosition(transform.position);
        Tile currentTile = Manager.GetTileFromLocalPosition(transform.localPosition);

        if (currentTile && Target)
        {
            var currentTileDirection = Target.VectorField[Manager.Width * currentTile.zPos + currentTile.xPos].normalized;
            Debug.Log(currentTileDirection);
            Debug.Log(Mathf.Acos(currentTileDirection.x) + " " + Mathf.Asin(currentTileDirection.y));
            transform.LookAt(transform.position + currentTileDirection,Vector3.up);
        }
        else
        {
            Debug.LogWarning("Where am I?");
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        var heightVector = new Vector3(0, 0.5f, 0);
        Gizmos.DrawLine(transform.position + heightVector, transform.position + transform.forward * 3 + heightVector);
    }
}
