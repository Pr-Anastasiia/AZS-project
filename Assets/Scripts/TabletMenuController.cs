using UnityEngine;
using UnityEngine.InputSystem;

public class TabletMenuController : MonoBehaviour
{
    [Header("Планшет та камера гравця")]
    public GameObject tabletCanvas;
    public Transform playerCamera;
    public float distanceFromPlayer = 1.1f;

    [Header("Кнопка меню VR-контролера (опціонально)")]
    public InputActionProperty toggleMenuAction;

    void Start()
    {
        if (playerCamera == null && Camera.main != null)
            playerCamera = Camera.main.transform;

        if (tabletCanvas != null)
            tabletCanvas.SetActive(false);
    }

    void Update()
    {
        bool pressedKeyboard = Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame;
        bool pressedController = toggleMenuAction.action != null && toggleMenuAction.action.WasPressedThisFrame();

        if (pressedKeyboard || pressedController)
        {
            ToggleTablet();
        }
    }

    public void ToggleTablet()
    {
        if (tabletCanvas == null) return;

        bool newState = !tabletCanvas.activeSelf;
        tabletCanvas.SetActive(newState);

        if (newState && playerCamera != null)
        {
            Vector3 forward = playerCamera.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
            forward.Normalize();

            tabletCanvas.transform.position = playerCamera.position + forward * distanceFromPlayer;
            tabletCanvas.transform.rotation = Quaternion.LookRotation(forward);
        }
    }
}
