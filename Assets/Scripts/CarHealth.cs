using UnityEngine;
using UnityEngine.InputSystem;
using Ezereal;

public class CarHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;
    public bool isBroken = false;

    private EzerealCarController carController;

    private void Awake()
    {
        carController = GetComponentInParent<EzerealCarController>();
        currentHealth = maxHealth;
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.yKey.wasPressedThisFrame && currentHealth < maxHealth)
        {
            Repair();
        }
    }

    public void TakeDamage(float amount)
    {
        if (currentHealth <= 0) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (currentHealth <= 0)
        {
            BreakCar();
        }
    }

    private void BreakCar()
    {
        isBroken = true;
        if (carController != null)
        {
            carController.isStarted = false;
            carController.maxForwardSpeed = 0;
        }
    }

    public void Repair()
    {
        currentHealth = maxHealth;
        isBroken = false;

        if (carController != null)
        {
            carController.isStarted = true;
            carController.maxForwardSpeed = 200;
        }
    }
}