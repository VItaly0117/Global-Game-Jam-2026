using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GhostFloat : MonoBehaviour
{
    [Header("Hovering")]
    public float hoverHeight = 2.5f;
    public float hoverForce = 20f;
    public float hoverDamp = 1f;
    public LayerMask groundLayer;

    [Header("Movement")]
    public float wanderRadius = 10f;
    public float moveSpeed = 2f;
    public float rotationSpeed = 1f;
    public float newTargetInterval = 8f;

    private Vector3 startAnchor;
    private Vector3 targetPosition;
    private float newTargetTimer;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
        rb.isKinematic = false;
        rb.linearDamping = 1f;
        rb.angularDamping = 2f;

        startAnchor = transform.position;
        FindNewTargetPosition();
    }

    void Update()
    {
        newTargetTimer -= Time.deltaTime;
        if (newTargetTimer <= 0)
        {
            FindNewTargetPosition();
            newTargetTimer = newTargetInterval;
        }
    }

    void FixedUpdate()
    {
        Hover();
        MoveToTarget();
        RotateTowardsCenter();
    }

    void Hover()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, hoverHeight * 3f, groundLayer))
        {
            float distanceToGround = hit.distance;
            float heightError = hoverHeight - distanceToGround;
            float upwardForce = heightError * hoverForce;
            float damping = -rb.linearVelocity.y * hoverDamp;

            rb.AddForce(Vector3.up * (upwardForce + damping - Physics.gravity.y), ForceMode.Acceleration);
        }
        else
        {
            float heightError = (startAnchor.y + hoverHeight) - transform.position.y;
            rb.AddForce(Vector3.up * heightError * hoverForce * 0.1f, ForceMode.Acceleration);
        }
    }

    void MoveToTarget()
    {
        Vector3 targetDirection = targetPosition - transform.position;
        targetDirection.y = 0;

        if (targetDirection.sqrMagnitude < 1f) return;

        rb.AddForce(targetDirection.normalized * moveSpeed, ForceMode.Acceleration);
    }

    void RotateTowardsCenter()
    {
        Vector3 directionToCenter = startAnchor - transform.position;
        directionToCenter.y = 0;

        if (directionToCenter.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(directionToCenter);
            rb.rotation = Quaternion.Slerp(rb.rotation, targetRotation, Time.fixedDeltaTime * rotationSpeed);
        }
    }

    void FindNewTargetPosition()
    {
        Vector2 randomCircle = Random.insideUnitCircle * wanderRadius;
        float targetX = startAnchor.x + randomCircle.x;
        float targetZ = startAnchor.z + randomCircle.y;

        Vector3 skyPoint = new Vector3(targetX, startAnchor.y + 50f, targetZ);

        RaycastHit hit;
        if (Physics.Raycast(skyPoint, Vector3.down, out hit, 200f, groundLayer))
        {
            targetPosition = hit.point;
        }
        else
        {
            targetPosition = new Vector3(targetX, startAnchor.y, targetZ);
        }
    }
}