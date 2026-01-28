using UnityEngine;

public class EnemyChaser : MonoBehaviour
{
    [Header("Target")]
    public Transform targetCar;

    [Header("Settings")]
    public float moveSpeed = 4f;
    public float attackRadius = 4f;
    public float damage = 10f;
    public float attackInterval = 3f;

    private float nextAttackTime;
    private CarHealth carHealth;
    private float attackRadiusSqr;

    private void Start()
    {
        if (targetCar != null)
            carHealth = targetCar.GetComponent<CarHealth>();

        attackRadiusSqr = attackRadius * attackRadius;
    }

    private void Update()
    {
        if (targetCar == null || carHealth == null) return;

        float distanceSqr = (transform.position - targetCar.position).sqrMagnitude;

        if (distanceSqr > attackRadiusSqr)
        {
            Vector3 direction = (targetCar.position - transform.position).normalized;
            direction.y = 0;
            transform.position += direction * moveSpeed * Time.deltaTime;
            transform.LookAt(new Vector3(targetCar.position.x, transform.position.y, targetCar.position.z));

            if (nextAttackTime > Time.time)
                nextAttackTime = Time.time;
        }
        else
        {
            if (Time.time >= nextAttackTime)
            {
                Attack();
                nextAttackTime = Time.time + attackInterval;
            }
        }
    }

    private void Attack()
    {
        if (!carHealth.isBroken)
        {
            carHealth.TakeDamage(damage);
        }
    }
}