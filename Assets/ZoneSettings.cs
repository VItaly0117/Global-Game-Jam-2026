using UnityEngine;

public class ZoneSettings : MonoBehaviour
{
    [Header("Налаштування для зони")]
    public Vector3 cameraOffset = new Vector3(5f, 3f, -5f); // Новий офсет камери
    public Vector3 cameraRotation = new Vector3(15f, 90f, 0f); // Кут камери
    public Vector3 playerRotation = new Vector3(0f, 90f, 0f); // Кут персонажа
}
