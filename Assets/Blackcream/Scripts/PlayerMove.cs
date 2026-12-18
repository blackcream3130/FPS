using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(PlayerInput))]
public sealed class PlayerMove : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Min(0f)] private float moveSpeed = 5f;

    private CharacterController characterController;
    private InputAction moveAction;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void Start()
    {
        moveAction = GetComponent<PlayerInput>().actions.FindAction("Player/Move", true);
    }

    private void LateUpdate()
    {
        Vector2 input = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);
        if (input == Vector2.zero)
        {
            return;
        }

        // 카메라가 바로 위나 아래를 보더라도 좌우 방향으로 수평 앞쪽을 계산할 수 있다.
        Vector3 right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
        Vector3 forward = Vector3.Cross(right, Vector3.up);
        Vector3 direction = right * input.x + forward * input.y;
        characterController.Move(direction * moveSpeed * Time.deltaTime);
    }
}
