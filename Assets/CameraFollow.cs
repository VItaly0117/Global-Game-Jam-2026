using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Ціль камери")]
    public Transform target;

    [Header("Плавність")]
    public float positionSmooth = 5f;
    public float rotationSmooth = 5f;

    private Vector3 defaultOffset;
    private Vector3 currentOffset;
    private Vector3 targetOffset;

    private Vector3 defaultRotation;
    private Vector3 currentRotation;
    private Vector3 targetRotation;

    void Start()
    {
        if (target == null)
        {
            Debug.LogError("CameraFollow: Не вказано ціль!");
            return;
        }

        defaultOffset = transform.position - target.position;
        defaultRotation = transform.eulerAngles;

        currentOffset = defaultOffset;
        targetOffset = defaultOffset;

        currentRotation = defaultRotation;
        targetRotation = defaultRotation;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Плавно змінюємо офсет і кут камери
        currentOffset = Vector3.Lerp(currentOffset, targetOffset, positionSmooth * Time.deltaTime);
        currentRotation = Vector3.Lerp(currentRotation, targetRotation, rotationSmooth * Time.deltaTime);

        Vector3 desiredPosition = target.position + currentOffset;

        transform.position = Vector3.Lerp(transform.position, desiredPosition, positionSmooth * Time.deltaTime);
        transform.rotation = Quaternion.Euler(currentRotation);
    }

    public void ApplyZoneSettings(Vector3 offset, Vector3 rotation)
    {
        targetOffset = offset;
        targetRotation = rotation;
    }

    public void ResetToDefault()
    {
        targetOffset = defaultOffset;
        targetRotation = defaultRotation;
    }
}
