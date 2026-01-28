using UnityEngine;
using UnityEngine.InputSystem;

public class CameraShake : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputAction moveAction;

    [Header("Shake Settings")]
    [SerializeField] private float shakeAmount = 0.05f;
    [SerializeField] private float shakeSpeed = 12f;

    private Vector3 startLocalPos;

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }

    private void Start()
    {
        startLocalPos = transform.localPosition;
    }

    private void Update()
    {
        Vector2 move = moveAction.ReadValue<Vector2>();

        if (move.sqrMagnitude > 0.01f)
        {
            Shake();
        }
        else
        {
            ResetPosition();
        }
    }

    private void Shake()
    {
        float x = Mathf.Sin(Time.time * shakeSpeed) * shakeAmount;
        float y = Mathf.Cos(Time.time * shakeSpeed * 0.5f) * shakeAmount;

        transform.localPosition = startLocalPos + new Vector3(x, y, 0f);
    }

    private void ResetPosition()
    {
        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            startLocalPos,
            Time.deltaTime * 10f
        );
    }
}
