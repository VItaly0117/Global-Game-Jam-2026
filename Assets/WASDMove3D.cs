using UnityEngine;

public class WASDMove3D : MonoBehaviour
{
    [Header("Налаштування руху")]
    public float moveSpeed = 5f; // швидкість руху

    void Update()
    {
        // Зчитуємо введення WASD
        float moveX = Input.GetAxis("Horizontal"); // A/D
        float moveZ = Input.GetAxis("Vertical");   // W/S

        // Створюємо вектор руху (по XZ)
        Vector3 moveDirection = new Vector3(moveX, 0f, moveZ);

        // Нормалізуємо, щоб швидкість була однаковою по діагоналі
        if (moveDirection.magnitude > 0.1f)
        {
            moveDirection = moveDirection.normalized;
        }

        // Переміщення (без врахування фізики)
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.World);
    }
}
