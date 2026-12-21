using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public sealed class CamRotate : MonoBehaviour
{
    [SerializeField, Min(0f)] private float rotSpeed = 0.12f;
    [SerializeField, Range(1f, 179f)] private float zoomFov = 20f;
    [SerializeField, Range(0f, 1f)] private float zoomSensitivity = 0.3f;
    [SerializeField, Min(0.01f)] private float zoomSmoothTime = 0.12f;

    private Camera viewCamera;
    private float originalFov;
    private float zoomVelocity;
    private float mx;
    private float my;
    private bool lookPaused;

    public bool IsZooming { get; private set; }

    private void Awake()
    {
        viewCamera = GetComponent<Camera>();
        originalFov = viewCamera.fieldOfView;

        // 씬에 배치한 카메라의 시작 방향을 누적 각도의 초기값으로 사용한다.
        Vector3 initialAngles = transform.localEulerAngles;
        mx = initialAngles.y;
        my = Mathf.Clamp(Mathf.DeltaAngle(0f, initialAngles.x), -90f, 90f);
        transform.localRotation = Quaternion.Euler(my, mx, 0f);
    }

    private void OnEnable()
    {
        LockCursor();
    }

    private void OnDisable()
    {
        viewCamera.fieldOfView = originalFov;
        zoomVelocity = 0f;
        IsZooming = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        if (lookPaused)
        {
            return;
        }

        Mouse mouse = Mouse.current;
        bool cursorLocked = Cursor.lockState == CursorLockMode.Locked;
        IsZooming = cursorLocked && mouse != null && mouse.rightButton.isPressed;
        UpdateFieldOfView(IsZooming);

        if (mouse == null)
        {
            return;
        }

        if (!cursorLocked)
        {
            if (mouse.leftButton.wasPressedThisFrame)
            {
                LockCursor();
            }

            return;
        }

        // 마우스 이동량은 프레임 동안 움직인 거리이므로 deltaTime을 곱하지 않는다.
        float sensitivity = IsZooming ? rotSpeed * zoomSensitivity : rotSpeed;
        Vector2 delta = mouse.delta.ReadValue() * sensitivity;
        mx += delta.x;
        my = Mathf.Clamp(my - delta.y, -90f, 90f);
        transform.localRotation = Quaternion.Euler(my, mx, 0f);
    }

    public void SetLookPaused(bool paused)
    {
        lookPaused = paused;
    }

    private void UpdateFieldOfView(bool isZooming)
    {
        float targetFov = isZooming ? Mathf.Min(zoomFov, originalFov) : originalFov;
        if (Mathf.Abs(viewCamera.fieldOfView - targetFov) < 0.01f)
        {
            viewCamera.fieldOfView = targetFov;
            zoomVelocity = 0f;
            return;
        }

        // 현재 시야각에서 목표값으로 부드럽게 이동한다.
        viewCamera.fieldOfView = Mathf.SmoothDamp(viewCamera.fieldOfView, targetFov, ref zoomVelocity, zoomSmoothTime,
            Mathf.Infinity, Time.unscaledDeltaTime);
    }

    private static void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
