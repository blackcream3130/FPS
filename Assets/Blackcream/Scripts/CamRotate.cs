using UnityEngine;
using UnityEngine.InputSystem;

public sealed class CamRotate : MonoBehaviour
{
    [SerializeField, Min(0f)] private float rotSpeed = 0.12f;

    private float mx;
    private float my;

    private void Awake()
    {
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
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
        {
            return;
        }

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (mouse.leftButton.wasPressedThisFrame)
            {
                LockCursor();
            }

            return;
        }

        // 마우스 이동량은 프레임 동안 움직인 거리이므로 deltaTime을 곱하지 않는다.
        Vector2 delta = mouse.delta.ReadValue() * rotSpeed;
        mx += delta.x;
        my = Mathf.Clamp(my - delta.y, -90f, 90f);
        transform.localRotation = Quaternion.Euler(my, mx, 0f);
    }

    private static void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
