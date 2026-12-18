using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public sealed class PlayerFire : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform firePosition;

    private Collider[] playerColliders;
    private InputAction fireAction;

    private void Awake()
    {
        playerColliders = GetComponentsInChildren<Collider>();
    }

    private void Start()
    {
        fireAction = GetComponent<PlayerInput>().actions.FindAction("Player/Attack", true);
    }

    private void LateUpdate()
    {
        if (!fireAction.WasPressedThisFrame())
        {
            return;
        }

        Bullet bullet = Instantiate(bulletPrefab, firePosition.position, firePosition.rotation);
        Collider bulletCollider = bullet.GetComponent<SphereCollider>();

        // 발사한 플레이어의 충돌체만 제외한다.
        foreach (Collider playerCollider in playerColliders)
        {
            Physics.IgnoreCollision(bulletCollider, playerCollider);
        }
    }
}
