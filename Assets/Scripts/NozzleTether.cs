using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class NozzleTether : MonoBehaviour
{
    [Header("Налаштування шланга та автоповернення")]
    public Transform anchorPoint;        // Точка кріплення на колонці (NozzleHolderSocket)
    public float maxDistance = 3.0f;     // Максимальна довжина шланга (м)
    public bool returnOnDrop = true;     // Повертати на колонку, якщо пістолет впустили
    public float dropReturnDelay = 1.0f; // Затримка перед поверненням після падіння (сек)

    private Rigidbody rb;
    private XRGrabInteractable grabInteractable;
    private float droppedTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    void Update()
    {
        if (anchorPoint == null) return;

        float currentDistance = Vector3.Distance(transform.position, anchorPoint.position);

        // 1. Обмеження довжини шланга
        if (currentDistance > maxDistance)
        {
            ReturnToHolder("Досягнуто максимальної довжини шланга! Пістолет повернуто на колонку.");
            return;
        }

        // 2. Автоповернення, якщо пістолет впустили (не в руці і не в сокеті)
        if (returnOnDrop && grabInteractable != null && grabInteractable.enabled)
        {
            if (!grabInteractable.isSelected && currentDistance > 0.15f)
            {
                droppedTimer += Time.deltaTime;
                if (droppedTimer >= dropReturnDelay)
                {
                    ReturnToHolder("Пістолет впущено — автоматично повернуто на колонку.");
                }
            }
            else
            {
                droppedTimer = 0f;
            }
        }
    }

    public void ReturnToHolder(string logMessage = "Пістолет повернуто на колонку.")
    {
        droppedTimer = 0f;

        // Якщо пістолет зараз у руці — примусово відпускаємо його
        if (grabInteractable != null && grabInteractable.isSelected)
        {
            grabInteractable.enabled = false;
            Invoke(nameof(ReEnableGrab), 0.2f);
        }

        // Обнуляємо фізичну швидкість
        if (rb != null)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector3.zero;
#else
            rb.velocity = Vector3.zero;
#endif
            rb.angularVelocity = Vector3.zero;
        }

        // Повертаємо на тримач колонки
        transform.position = anchorPoint.position;
        transform.rotation = anchorPoint.rotation;

        Debug.Log(logMessage);
    }

    private void ReEnableGrab()
    {
        if (grabInteractable != null)
            grabInteractable.enabled = true;
    }
}