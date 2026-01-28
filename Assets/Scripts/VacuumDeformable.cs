using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class VacuumDeformable : MonoBehaviour
{
    [Header("Visual Settings")]
    public float maxDeformStrength = 1.0f; // ЗМЕНШИВ, щоб об'єкт не вивертало (було 3, стало 1)
    public float lerpSpeed = 10f;
    
    [Header("Shrink Settings")]
    public float shrinkDistance = 3.0f;    // З якої відстані починає зменшуватися
    public float killDistance = 0.5f;      // На якій відстані зникає назавжди
    public bool destroyOnSuck = true;      // Чи видаляти об'єкт в кінці?

    private Renderer rend;
    private MaterialPropertyBlock propBlock;
    private int strengthID;
    private int pointID;

    private Vector3 originalScale;
    private float targetStrength;
    private float currentStrength;
    private Vector3 currentSuctionPoint;
    private bool isBeingSucked = false;

    void Start()
    {
        rend = GetComponent<Renderer>();
        propBlock = new MaterialPropertyBlock();
        strengthID = Shader.PropertyToID("_Strength");
        pointID = Shader.PropertyToID("_SuctionPoint");
        
        originalScale = transform.localScale; // Запам'ятовуємо початковий розмір
    }

    void Update()
    {
        // Малюємо червону сферу там, де шейдер "думає", що знаходиться пилосмок

        // 1. Плавна зміна сили деформації
        if (!isBeingSucked) targetStrength = 0f;
        currentStrength = Mathf.Lerp(currentStrength, targetStrength, Time.deltaTime * lerpSpeed);

        // 2. Оновлення шейдера (лише якщо є зміни)
        if (currentStrength > 0.001f || targetStrength > 0.001f)
        {
            rend.GetPropertyBlock(propBlock);
            propBlock.SetFloat(strengthID, currentStrength);
            propBlock.SetVector(pointID, currentSuctionPoint);
            rend.SetPropertyBlock(propBlock);
        }

        // 3. Відновлення розміру, якщо нас перестали смоктати
        if (!isBeingSucked && transform.localScale != originalScale)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, originalScale, Time.deltaTime * 5f);
        }

        // Скидаємо статус на кінець кадру
        isBeingSucked = false;
    }

    public void ApplySuction(Vector3 suctionPoint, float distanceToGun)
    {
        isBeingSucked = true;
        currentSuctionPoint = suctionPoint;

        // --- ЛОГІКА ЗМЕНШЕННЯ (SHRINK) ---
        if (distanceToGun < shrinkDistance)
        {
            // Рахуємо прогрес зменшення (0..1)
            float shrinkFactor = Mathf.InverseLerp(killDistance, shrinkDistance, distanceToGun);
            transform.localScale = originalScale * shrinkFactor;

            // Якщо об'єкт занадто близько — "ковтаємо" його
            if (distanceToGun <= killDistance && destroyOnSuck)
            {
                Destroy(gameObject); 
                // Тут можна додати звук "чпок" або ефект частинок
            }
        }

        // --- ЛОГІКА ДЕФОРМАЦІЇ ---
        // Сила шейдера залежить від того, наскільки ми близько до зони зменшення
        // Чим менший об'єкт, тим сильніше його "тягне" візуально
        float deformFactor = 1f - Mathf.InverseLerp(0f, shrinkDistance, distanceToGun);
        targetStrength = deformFactor * maxDeformStrength;
    }
}