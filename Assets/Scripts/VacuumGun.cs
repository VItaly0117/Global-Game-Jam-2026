using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class VacuumGun : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public Transform pullPoint;
    public LineRenderer laserLine;

    [Header("Visual Projectile")]
    public GameObject discPrefab;
    public float discSpeed = 40f;

    [Header("Vacuum Settings (RMB)")]
    public float pullForce = 100f;
    public float maxPullDistance = 20f;
    public float killDistance = 0.8f;
    public LayerMask pullableLayers;

    [Header("Laser Charge Settings (LMB)")]
    public float chargeTime = 2.5f;
    public float laserRange = 25f;
    public LayerMask sliceableLayers;
    public Material sliceMaterial;

    [Header("Camera Shake Settings")]
    public float shakeIntensity = 0.1f;

    [Header("Particle Settings")]
    public GameObject vacuumParticle;
    public GameObject shotParticle;

    private float currentCharge = 0f;
    private bool isCharging = false;
    private Vector3 originalCamLocalPos;
    private VacuumDeformable currentDeformable;
    private GameObject activeVacuumEffect;

    private void Start()
    {
        if (laserLine) laserLine.enabled = false;
        originalCamLocalPos = playerCamera.transform.localPosition;

        if (vacuumParticle != null)
        {
            activeVacuumEffect = Instantiate(vacuumParticle, pullPoint.position, pullPoint.rotation, pullPoint);
            activeVacuumEffect.SetActive(false);
        }
    }

    private void Update()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.rightButton.isPressed)
        {
            HandleVacuum();
            if (activeVacuumEffect != null) activeVacuumEffect.SetActive(true);
        }
        else
        {
            currentDeformable = null;
            if (activeVacuumEffect != null) activeVacuumEffect.SetActive(false);
        }

        if (Mouse.current.leftButton.isPressed)
        {
            if (!isCharging) StartCharging();
            UpdateCharging();
        }
        else if (isCharging) StopCharging();
    }

    private void StartCharging()
    {
        isCharging = true;
        currentCharge = 0f;
    }

    private void UpdateCharging()
    {
        currentCharge += Time.deltaTime;
        float progress = currentCharge / chargeTime;

        ApplyCameraShake(progress * shakeIntensity);

        if (laserLine)
        {
            laserLine.enabled = true;
            laserLine.startWidth = 0.02f * progress;
            laserLine.SetPosition(0, pullPoint.position);
            laserLine.SetPosition(1, playerCamera.transform.position + playerCamera.transform.forward * 2f);
        }

        if (currentCharge >= chargeTime)
        {
            FireLaser();
            StopCharging();
        }
    }

    private void StopCharging()
    {
        isCharging = false;
        currentCharge = 0f;
        playerCamera.transform.localPosition = originalCamLocalPos;
        if (laserLine) laserLine.enabled = false;
    }

    private void FireLaser()
    {
        if (discPrefab != null)
        {
            GameObject disc = Instantiate(discPrefab, pullPoint.position, playerCamera.transform.rotation);

            if (disc.TryGetComponent<DiscProjectile>(out var projectileScript))
            {
                projectileScript.gunReference = this;
            }

            Rigidbody rb = disc.GetComponent<Rigidbody>();
            if (rb != null)
            {
#if UNITY_6000_0_OR_NEWER
                rb.linearVelocity = playerCamera.transform.forward * discSpeed;
#else
                rb.velocity = playerCamera.transform.forward * discSpeed;
#endif
            }
            Destroy(disc, 5f);
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, laserRange, sliceableLayers))
        {
            CreateSlice(hit.collider.gameObject, hit.point, playerCamera.transform.up);
        }

        StartCoroutine(RecoilShake());
    }

    private void ApplyCameraShake(float intensity)
    {
        float x = Random.Range(-1f, 1f) * intensity;
        float y = Random.Range(-1f, 1f) * intensity;
        playerCamera.transform.localPosition = originalCamLocalPos + new Vector3(x, y, 0);
    }

    private IEnumerator RecoilShake()
    {
        float elapsed = 0f;
        float duration = 0.2f;
        while (elapsed < duration)
        {
            ApplyCameraShake(shakeIntensity * 3f);
            elapsed += Time.deltaTime;
            yield return null;
        }
        playerCamera.transform.localPosition = originalCamLocalPos;
    }

    private void HandleVacuum()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, maxPullDistance, pullableLayers))
        {
            float dist = Vector3.Distance(pullPoint.position, hit.transform.position);

            if (dist < killDistance)
            {
                Destroy(hit.collider.gameObject);
                currentDeformable = null;
                return;
            }

            Rigidbody rb = hit.collider.attachedRigidbody;
            if (rb != null)
            {
                Vector3 direction = (pullPoint.position - rb.position).normalized;
                rb.AddForce(direction * pullForce, ForceMode.Force);

#if UNITY_6000_0_OR_NEWER
                rb.linearDamping = Mathf.Lerp(1f, 15f, 1f - (dist / 5f));
#else
                rb.drag = Mathf.Lerp(1f, 15f, 1f - (dist / 5f));
#endif
            }

            if (currentDeformable == null || currentDeformable.gameObject != hit.collider.gameObject)
                currentDeformable = hit.collider.GetComponentInParent<VacuumDeformable>();

            if (currentDeformable != null)
                currentDeformable.ApplySuction(pullPoint.position, dist);
        }
    }

    public void CreateSlice(GameObject target, Vector3 point, Vector3 normal)
    {
        if (shotParticle != null)
            Instantiate(shotParticle, pullPoint.transform.position, pullPoint.transform.rotation);

        GameObject part1 = Instantiate(target, target.transform.position, target.transform.rotation);
        GameObject part2 = Instantiate(target, target.transform.position, target.transform.rotation);

        part1.transform.localScale = target.transform.localScale;
        part2.transform.localScale = target.transform.localScale;

        int targetLayer = GetLayerFromMask(pullableLayers);
        part1.layer = targetLayer;
        part2.layer = targetLayer;

        if (part1.TryGetComponent<EnemyChaser>(out var chaser1)) Destroy(chaser1);
        if (part2.TryGetComponent<EnemyChaser>(out var chaser2)) Destroy(chaser2);

        part1.tag = "Untagged";
        part2.tag = "Untagged";

        SetupSliceMaterial(part1, point, normal);
        SetupSliceMaterial(part2, point, -normal);

        Rigidbody rb1 = part1.GetComponent<Rigidbody>() ?? part1.AddComponent<Rigidbody>();
        Rigidbody rb2 = part2.GetComponent<Rigidbody>() ?? part2.AddComponent<Rigidbody>();

        rb1.AddExplosionForce(100f, point, 2f);
        rb2.AddExplosionForce(100f, point, 2f);

        if (!part1.GetComponent<VacuumDeformable>()) part1.AddComponent<VacuumDeformable>();
        if (!part2.GetComponent<VacuumDeformable>()) part2.AddComponent<VacuumDeformable>();

        Destroy(target);
    }

    private void SetupSliceMaterial(GameObject obj, Vector3 point, Vector3 normal)
    {
        Renderer r = obj.GetComponent<Renderer>();
        if (r != null && sliceMaterial != null)
        {
            r.material = new Material(sliceMaterial);
            r.material.SetVector("_SlicePoint", point);
            r.material.SetVector("_SliceNormal", normal);
        }
    }

    private int GetLayerFromMask(LayerMask mask)
    {
        int val = mask.value;
        if (val == 0) return 0;
        for (int i = 0; i < 32; i++) { if ((val & (1 << i)) != 0) return i; }
        return 0;
    }
}