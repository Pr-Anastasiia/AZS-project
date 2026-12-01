using UnityEngine;

public class EquipmentTooltip : MonoBehaviour
{
    [Header("Спливаюча картка (World-Space Canvas)")]
    public GameObject tooltipCanvas;
    public bool faceCamera = true;

    private Transform mainCam;

    void Start()
    {
        if (Camera.main != null)
            mainCam = Camera.main.transform;

        if (tooltipCanvas != null)
            tooltipCanvas.SetActive(false);
    }

    void LateUpdate()
    {
        if (faceCamera && tooltipCanvas != null && tooltipCanvas.activeSelf && mainCam != null)
        {
            Vector3 direction = tooltipCanvas.transform.position - mainCam.position;
            if (direction.sqrMagnitude > 0.001f)
                tooltipCanvas.transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    public void ShowTooltip()
    {
        if (tooltipCanvas != null)
            tooltipCanvas.SetActive(true);
    }

    public void HideTooltip()
    {
        if (tooltipCanvas != null)
            tooltipCanvas.SetActive(false);
    }
}