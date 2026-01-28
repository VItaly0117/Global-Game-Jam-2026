using UnityEngine;
using UnityEngine.InputSystem;

public class SitInCar : MonoBehaviour
{
    [Header("References")]
    public Ezereal.EzerealCarController carController;
    public Camera carCamera;
    public Camera playerCamera;
    public GameObject player;
    public Transform spawnPlayer;

    private bool inCar = false;
    private bool playerInTrigger = false;
    private CarHealth carHealth;

    private void Awake()
    {
        carHealth = GetComponentInParent<CarHealth>();
    }

    private void Start()
    {
        if (carCamera) carCamera.enabled = false;
        if (playerCamera) playerCamera.enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) playerInTrigger = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) playerInTrigger = false;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            if (playerInTrigger && !inCar) Sit();
            else if (inCar) UnSit();
        }
    }

    private void Sit()
    {
        if (carHealth != null && carHealth.currentHealth <= 0) return;

        inCar = true;
        player.SetActive(false);

        if (carController)
        {
            carController.isStarted = true;
            carController.maxForwardSpeed = 200;
        }

        if (carHealth != null) carHealth.isBroken = false;

        if (carCamera) carCamera.enabled = true;
        if (playerCamera) playerCamera.enabled = false;
    }

    private void UnSit()
    {
        inCar = false;
        player.SetActive(true);
        if (spawnPlayer) player.transform.position = spawnPlayer.position;

        if (carController)
        {
            carController.isStarted = false;
            carController.maxForwardSpeed = 0;
        }

        if (carCamera) carCamera.enabled = false;
        if (playerCamera) playerCamera.enabled = true;
    }
}