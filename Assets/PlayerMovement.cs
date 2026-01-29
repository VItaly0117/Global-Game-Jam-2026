using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Налаштування руху")]
    public float runSpeed = 7f;
    public float airControlMultiplier = 1f;
    public float jumpForce = 5f;
    public float gravity = -9.81f;

    [Header("Плавний поворот персонажа")]
    public float rotationSpeed = 10f;

    [Header("Анімації")]
    public Animator animator;

    private CharacterController controller;
    private Vector3 velocity;

    // Мобільний контроль
    private int leftFingerId = -1;
    private Vector2 initialTouchPos;
    private Vector2 currentTouchPos;
    private Vector2 moveInputMobile;

    // Jump Buffer
    private float jumpBufferTime = 0.15f;
    private float jumpBufferCounter = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (animator == null)
        {
            Debug.LogWarning("Animator не призначений! Анімації не будуть працювати.");
        }
    }

    void Update()
    {
        bool isGrounded = controller.isGrounded;

        // Перевірка землі
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Зчитування з клавіатури та геймпада
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 inputDir = new Vector3(moveX, 0f, moveZ).normalized;

        // Обробка мобільного вводу
        HandleMobileInput();

        // Якщо мобільний ввод активний – використовуємо його
        if (moveInputMobile.magnitude > 0.1f)
        {
            inputDir = new Vector3(moveInputMobile.x, 0f, moveInputMobile.y).normalized;
        }

        // Поточна швидкість
        float currentSpeed = isGrounded ? runSpeed : runSpeed * airControlMultiplier;

        Vector3 move = Vector3.zero;

        if (inputDir.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg + Camera.main.transform.eulerAngles.y;
            Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            move = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
        }

        // Рух персонажа
        controller.Move(move * currentSpeed * Time.deltaTime);

        // Анімація бігу
        if (animator != null)
        {
            animator.SetFloat("Speed", inputDir.magnitude);
        }

        // Зчитування стрибка з клавіатури або геймпада
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetButtonDown("Jump"))
        {
            jumpBufferCounter = jumpBufferTime; // активуємо буфер
        }

        // Зменшуємо лічильник буфера
        if (jumpBufferCounter > 0)
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        // Гравітація
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // Тепер після Move перевіряємо if grounded і jump buffer
        isGrounded = controller.isGrounded;
        if (jumpBufferCounter > 0 && isGrounded)
        {
            DoJump();
            jumpBufferCounter = 0;
        }
    }

    void HandleMobileInput()
    {
        moveInputMobile = Vector2.zero;

        foreach (Touch touch in Input.touches)
        {
            if (touch.position.x < Screen.width / 2) // Ліва сторона екрану – рух
            {
                if (touch.phase == TouchPhase.Began && leftFingerId == -1)
                {
                    leftFingerId = touch.fingerId;
                    initialTouchPos = touch.position;
                }
                else if (touch.fingerId == leftFingerId)
                {
                    if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
                    {
                        currentTouchPos = touch.position;
                        Vector2 dir = currentTouchPos - initialTouchPos;
                        moveInputMobile = dir.normalized; // напрямок руху
                    }
                    else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    {
                        leftFingerId = -1;
                        moveInputMobile = Vector2.zero;
                    }
                }
            }
            else // Права сторона екрану – стрибок
            {
                if (touch.phase == TouchPhase.Began)
                {
                    jumpBufferCounter = jumpBufferTime; // активуємо буфер для миттєвого стрибка
                }
            }
        }
    }

    void DoJump()
    {
        velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        if (animator != null)
        {
            animator.SetTrigger("Jump");
        }
    }
}
