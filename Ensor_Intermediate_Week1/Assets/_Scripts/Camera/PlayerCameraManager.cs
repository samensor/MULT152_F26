using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public enum CameraMode
{
    FirstPerson,
    ThirdPerson,
    FocusAim,
    ShoulderAim,
    LockOn
}

public class PlayerCameraManager : MonoBehaviour
{
    [Header("Camera Objects")]
    public GameObject firstPersonCamera;
    public GameObject thirdPersonCamera;

    [Header("Input")]
    public InputActionReference toggleCameraAction;
    public InputActionReference aimAction;
    public PlayerTargeting targeting;
    public InputActionReference lockOnAction;

    [Header("Current Mode")]
    public CameraMode currentMode = CameraMode.ThirdPerson;

    private CameraMode previousMode;

    private void OnEnable()
    {
        if (toggleCameraAction != null) toggleCameraAction.action.Enable();
        if (aimAction != null) aimAction.action.Enable();
        if (lockOnAction != null) lockOnAction.action.Enable();
    }

    private void OnDisable()
    {
        if (toggleCameraAction != null) toggleCameraAction.action.Disable();
        if (aimAction != null) aimAction.action.Disable();
        if (lockOnAction != null) lockOnAction.action.Disable();
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        UpdateCameraState();
    }

    void Update()
    {
        HandleCameraToggle();
        HandleAimMode();

        if (lockOnAction != null && lockOnAction.action.triggered)
        {
            if (targeting != null) targeting.ToggleLock();
        }
    }

    void HandleCameraToggle()
    {
        if (toggleCameraAction == null || !toggleCameraAction.action.triggered)
        {
            return;
        }

        if (currentMode == CameraMode.FirstPerson)
        {
            currentMode = CameraMode.ThirdPerson;
        }
        else
        {
            currentMode = CameraMode.FirstPerson;
        }

        UpdateCameraState();
    }

    void HandleAimMode()
    {
        if (currentMode == CameraMode.FirstPerson)
        {
            return;
        }

        if (aimAction != null && aimAction.action.IsPressed())
        {
            if (currentMode != CameraMode.FocusAim)
            {
                previousMode = currentMode;
                currentMode = CameraMode.FocusAim;

                UpdateCameraState();
            }
        }
        else
        {
            if (currentMode == CameraMode.FocusAim)
            {
                currentMode = CameraMode.ThirdPerson;

                UpdateCameraState();
            }
        }
    }

    void UpdateCameraState()
    {
        if (firstPersonCamera == null || thirdPersonCamera == null) return;

        firstPersonCamera.SetActive(currentMode == CameraMode.FirstPerson);
        thirdPersonCamera.SetActive(currentMode == CameraMode.ThirdPerson || currentMode == CameraMode.FocusAim || currentMode == CameraMode.LockOn);
    }
}
