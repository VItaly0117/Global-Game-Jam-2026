using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SimpleFPSParentMove : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpHeight = 1.5f;
    public float gravity = -9.81f;

    [Header("Mouse Look")]
    public float mouseSensitivity = 2f;
    public float lookUpLimit = -70f;   // кут вгору
    public float lookDownLimit = 30f;  // кут вниз

    [Header("References")]
    public Transform playerCamera;  // камера
    public Transform arms;          // руки/зброя (дочірні камери)

    private CharacterController controller;
    private Vector3 velocity;
    private float xRotation = 0f; // вертикальний поворот камери/рук

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>().transform;

        if (arms == null)
            arms = playerCamera; // якщо рук немає, обертаємо саму камеру

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Look();
        Move();
    }

    void Move()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * moveSpeed * Time.deltaTime);

        // Гравітація
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        // Стрибок
        if (Input.GetButtonDown("Jump") && controller.isGrounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void Look()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * 100f * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * 100f * Time.deltaTime;

        // Вертикальний поворот
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, lookUpLimit, lookDownLimit);

        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Якщо руки присутні, повторюємо вертикальний поворот
        if (arms != null)
            arms.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Горизонтальний поворот тіла
        transform.Rotate(Vector3.up * mouseX);
    }
}
