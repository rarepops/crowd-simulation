using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SelectionBase]
public class Actor : MonoBehaviour
{
    public GridManager Manager;

    public Tile target;
    public float MaxSpeed=1;
    public float Acceleration=1;
    public float Height=0.5f;

    Vector3 lastGoodDirectionVector;

    Rigidbody rb;

    private void Start()
    {
        target = GameObject.Find("Tile (3, 4)").GetComponent<Tile>();
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        transform.position = Manager.ClampPosition(transform.position);
        Tile currentTile = Manager.GetTileFromLocalPosition(transform.localPosition);

        if (currentTile)
        {
            if (!currentTile.Obstacle)
            {
                lastGoodDirectionVector = target.VectorField[currentTile.zPos][currentTile.xPos];
                rb.AddForce(lastGoodDirectionVector * MaxSpeed);
            }
            else
            {
                rb.AddForce((-lastGoodDirectionVector + new Vector3(Random.Range(0,1),0,Random.Range(0,1))) * MaxSpeed);
            }
        }
        else
        {
            Debug.LogWarning("Where am I?");
        }
    }
}
