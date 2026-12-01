using UnityEngine;

public class NPCMovement : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private Transform[] patrolPoints;
    private int currentPoint = 0;
    private Vector3 lastKnownPosition;
    private int direction = 1;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        Patrol();
    }
    
    void Patrol()
    {
        if (patrolPoints.Length == 0) return;

        Vector3 targetPos = patrolPoints[currentPoint].position;
        targetPos.y = rb.position.y;

        MoveTo(targetPos);

        if (Vector3.Distance(rb.position, targetPos) < 0.1f)
        {
            currentPoint += direction;

            if (currentPoint >= patrolPoints.Length)
            {
                direction = -1;
                currentPoint = patrolPoints.Length - 2;
            }
            else if (currentPoint < 0)
            {
                direction = 1;
                currentPoint = 1;
            }
        }
    }

    void MoveTo(Vector3 destination)
    {
        destination.y = rb.position.y;

        Vector3 dir = (destination - rb.position);
        dir.y = 0;
        Vector3 velocity = dir.normalized * speed;
        rb.linearVelocity = velocity;

        if (dir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir);
            rb.MoveRotation(Quaternion.Euler(0, targetRot.eulerAngles.y, 0));
        }

        if (dir.magnitude < 0.1f)
            rb.linearVelocity = Vector3.zero;
    }
}
