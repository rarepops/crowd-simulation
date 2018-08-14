using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SelectionBase]
public class Actor : MonoBehaviour
{
    public GridManager Manager;

    public Tile Target;
    public bool UseRaycast = true;
    public bool RandomizeSpeed=false;
    [Range(0,1)]
    public float SpeedAngleAllow=0.5f;
    public float Speed=1;
    public float RotationAngleSpeed=90;

    [Header("Vision")]
    [Range(-90,90)]
    public float VisionConeAngle = 20;
    public float VisionConeSpread = 0;
    public float SideVisionLength = 2;
    public float MainVisionLength = 5;

    Rigidbody rb;

    RaycastHit mainRaycastHit;
    RaycastHit rightRaycastHit;
    RaycastHit leftRaycastHit;

    Tile currentTile;
    public float currentSpeed;
    float timeUntilNextTile=3;
    float currentTimeUntilNextTile;
    Vector3 Velocity;
    Vector3 targetSpeed;
    Quaternion towards;
    Vector3 lastGoodPosition;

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
        if (!Target || Target.Obstacle)
        {
            Target = Manager.GetRandomFreeTile();
        }
        Target.ComputeTile();

        if (rb)
        {
            rb.velocity = Vector3.zero;
        }

        if (RandomizeSpeed)
        {
            Speed = Random.Range(Speed * 0.9f, Speed * 1.1f);
        }
    }

    private void Update()
    {
        transform.position = Manager.ClampPosition(transform.position);

        transform.localPosition = new Vector3(transform.localPosition.x, 0, transform.localPosition.z);
        currentTile = Manager.GetTileFromLocalPosition(transform.localPosition);

        //Debug.Log(currentTile,this);
        if (currentTile.Obstacle)
        {
            Debug.Log("I am inside an obstacle! Teleportin'!" + currentTile.name, this);
            transform.position = lastGoodPosition;
            return;
        }
        else
        {
            lastGoodPosition = transform.position;
        }
        if (currentTile && Target)
        {
            if (Target.DistanceField[Manager.Width * currentTile.zPos + currentTile.xPos] == -1)
            {
                Debug.Log("Tile unreachable!", this);
                Target = Manager.GetRandomFreeTile();
                Target.ComputeTile();
                return;
            }
            var currentTileDirection = Target.VectorField[Manager.Width * currentTile.zPos + currentTile.xPos].normalized;
            var Dot = Vector3.Dot(transform.forward, currentTileDirection);

            if (UseRaycast)
            {
                Ray rayMain = new Ray(transform.position, transform.forward);

                var angle = VisionConeAngle * Mathf.Deg2Rad;
                var rayRightStart = transform.position + transform.right * VisionConeSpread;
                var rayLeftStart = transform.position - transform.right * VisionConeSpread;

                Ray rayRight = new Ray(rayRightStart, (transform.forward * Mathf.Cos(angle) + transform.right * Mathf.Sin(angle)).normalized);
                Ray rayLeft = new Ray(rayLeftStart, (transform.forward * Mathf.Cos(angle) - transform.right * Mathf.Sin(angle)).normalized);


                Debug.DrawRay(transform.position, rayMain.direction * MainVisionLength, Color.cyan * 0.6f);
                Debug.DrawRay(rayRightStart, rayRight.direction * SideVisionLength, Color.cyan * 0.6f);
                Debug.DrawRay(rayLeftStart, rayLeft.direction * SideVisionLength, Color.cyan * 0.6f);


                if (Physics.Raycast(rayMain, maxDistance: MainVisionLength, hitInfo: out mainRaycastHit))
                {
                    Debug.DrawLine(transform.position, mainRaycastHit.point, Color.red);
                }
                if (Physics.Raycast(rayRight, maxDistance: SideVisionLength, hitInfo: out rightRaycastHit))
                {
                    Debug.DrawLine(rayRightStart, rightRaycastHit.point, Color.yellow);
                }
                if (Physics.Raycast(rayLeft, maxDistance: SideVisionLength, hitInfo: out leftRaycastHit))
                {
                    Debug.DrawLine(rayLeftStart, leftRaycastHit.point, Color.yellow);
                }
                var speedDampener = (mainRaycastHit.distance == 0 ? MainVisionLength : mainRaycastHit.distance) / MainVisionLength;

                var turnDelta = ((leftRaycastHit.distance == 0 ? SideVisionLength : leftRaycastHit.distance) - (rightRaycastHit.distance == 0 ? SideVisionLength : rightRaycastHit.distance));

                var sideVector = Vector3.Cross(currentTileDirection, transform.up).normalized * turnDelta;
                towards = Quaternion.LookRotation(currentTileDirection + (Dot > 0 ? sideVector : Vector3.zero), Vector3.up);

                Debug.DrawLine(transform.position + currentTileDirection * 4, transform.position + currentTileDirection * 4 + sideVector, Color.green);

                var dotTowards = Vector3.Dot(transform.forward, towards.eulerAngles);
                targetSpeed = transform.forward * (Speed * (Dot > SpeedAngleAllow ? Mathf.Sqrt(Dot * Dot) : 0) * speedDampener);
                currentSpeed = targetSpeed.magnitude;
            }
            else
            {
                towards = Quaternion.LookRotation(currentTileDirection, Vector3.up);
                targetSpeed = transform.forward * (Speed * (Dot > SpeedAngleAllow ? Mathf.Sqrt(Dot * Dot) : 0));
                currentSpeed = targetSpeed.magnitude;
            }

            if (currentTile == Target)
            {
                Debug.DrawRay(transform.position, transform.up * 2, Color.magenta);

                towards = transform.rotation;
                currentTimeUntilNextTile -= Time.deltaTime;
                if (currentTimeUntilNextTile < 0)
                {
                    timeUntilNextTile = Random.Range(3f, 5f);
                    Target = Manager.GetRandomFreeTile();
                    Target.ComputeTile();
                }
            }
            else
            {
                Debug.DrawRay(transform.position, currentTileDirection * 4, Color.magenta);

                currentTimeUntilNextTile = timeUntilNextTile;
            }
            if (currentSpeed == 0)
            {
                Velocity *= 0.9f;
            }
            else
            {
                Velocity = targetSpeed;
            }
            transform.position += Velocity * Time.deltaTime;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, towards, RotationAngleSpeed * Time.deltaTime);
        }
        else
        {
            Debug.Log("Where am I?", this);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * 4);

        Gizmos.color = new Color(1, 0.5f, 0);
        Gizmos.DrawLine(transform.position + transform.up * 2, transform.position + transform.up * 2 + new Vector3(0, ((currentTimeUntilNextTile / timeUntilNextTile)), 0));
    }
}
