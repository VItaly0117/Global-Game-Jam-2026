using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Mouse Look Settings")]
    [SerializeField] private float sensitivity = 100f;

    [Header("Shake Settings")]
    [SerializeField] private float shakeAmount = 0.05f;
    [SerializeField] private float shakeSpeed = 12f;

    private float xRotation = 0f;
    private Transform playerBody;
    private Vector2 mouseDelta;
    private Vector3 startLocalPos;

    [SerializeField] private InputAction moveAction;

    private void Awake()
    {
        playerBody = transform.parent;
        startLocalPos = transform.localPosition;
    }

    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }

    private void Update()
    {
        mouseDelta = Mouse.current.delta.ReadValue() * sensitivity * Time.deltaTime;

        xRotation -= mouseDelta.y;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseDelta.x);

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
        transform.localPosition = Vector3.Lerp(transform.localPosition, startLocalPos, Time.deltaTime * 10f);
    }
}