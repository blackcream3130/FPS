using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(PlayerInput))]
public sealed class PlayerMove : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Min(0f)] private float moveSpeed = 5f;
    [SerializeField] private float gravity = -20f;
    [SerializeField, Min(0f)] private float jumpPower = 10f;

    private CharacterController characterController;
    private InputAction moveAction;
    private InputAction jumpAction;
    private float verticalSpeed;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void Start()
    {
        InputActionAsset actions = GetComponent<PlayerInput>().actions;
        moveAction = actions.FindAction("Player/Move", true);
        jumpAction = actions.FindAction("Player/Jump", true);
    }

    private void LateUpdate()
    {
        float deltaTime = Time.deltaTime;
        if (characterController.isGrounded && verticalSpeed <= 0f)
        {
            // 점프 입력이 없으면 바닥에 닿은 상태를 유지한다.
            verticalSpeed = jumpAction.WasPressedThisFrame() ? jumpPower : -2f;
        }
        else
        {
            verticalSpeed += gravity * deltaTime;
        }

        Vector2 input = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);
        // 카메라가 바로 위나 아래를 보더라도 좌우 방향으로 수평 앞쪽을 계산할 수 있다.
        Vector3 right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
        Vector3 forward = Vector3.Cross(right, Vector3.up);
        Vector3 velocity = (right * input.x + forward * input.y) * moveSpeed;
        velocity.y = verticalSpeed;

        CollisionFlags collisions = characterController.Move(velocity * deltaTime);
        if ((collisions & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
        {
            verticalSpeed = 0f;
        }
    }
}
