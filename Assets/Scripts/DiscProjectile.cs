using UnityEngine;

public class DiscProjectile : MonoBehaviour
{
    [HideInInspector] public VacuumGun gunReference;
    public float rotationSpeed = 1200f;
    public float lifetime = 5f;
    public GameObject hitEffect;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (((1 << other.gameObject.layer) & gunReference.sliceableLayers) != 0)
        {
            gunReference.CreateSlice(other.gameObject, transform.position, transform.up);
            OnHit();
            return;
        }

        if (!other.isTrigger && other.gameObject != gunReference.gameObject)
        {
            OnHit();
        }
    }

    private void OnHit()
    {
        if (hitEffect != null)
        {
            Instantiate(hitEffect, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}