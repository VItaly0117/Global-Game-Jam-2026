
using UnityEngine;
using System.Collections;

public class SideViewTrigger : MonoBehaviour
{
    [Header("Посилання")]
    public CameraFollow cameraFollow;
    public Transform playerModel; // Об'єкт моделі персонажа (який треба обертати)

    public float playerRotateSpeed = 3f;

    void OnTriggerEnter(Collider other)
    {
        ZoneSettings zone = other.GetComponent<ZoneSettings>();
        if (zone != null)
        {
            // Змінюємо камеру
            cameraFollow.ApplyZoneSettings(zone.cameraOffset, zone.cameraRotation);

            // Плавно обертаємо персонажа
            StopAllCoroutines();
            StartCoroutine(RotatePlayer(zone.playerRotation));
        }
    }

    void OnTriggerExit(Collider other)
    {
        ZoneSettings zone = other.GetComponent<ZoneSettings>();
        if (zone != null)
        {
            // Повертаємо камеру на стандарт
            cameraFollow.ResetToDefault();

            // Повертаємо персонажа на стандарт (0, поточний Y, 0)
            StopAllCoroutines();
            StartCoroutine(RotatePlayer(Vector3.zero));
        }
    }

    IEnumerator RotatePlayer(Vector3 targetRotation)
    {
        Quaternion startRot = playerModel.rotation;
        Quaternion endRot = Quaternion.Euler(targetRotation);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * playerRotateSpeed;
            playerModel.rotation = Quaternion.Slerp(startRot, endRot, t);
            yield return null;
        }
    }
}
