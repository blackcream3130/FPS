using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public sealed class PlayerFire : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform firePosition;
    [SerializeField] private CamRotate cameraAim;
    [SerializeField] private GunRecoil gunRecoil;
    [SerializeField] private ParticleSystem impactPrefab;
    [SerializeField] private AudioClip enemyHitSound;
    [SerializeField, Range(0.1f, 500f)] private float rayRange = 500f;
    [SerializeField, Min(0.1f)] private float impactLifetime = 2f;
    [SerializeField, Min(1)] private int normalDamage = 34;
    [SerializeField, Min(1)] private int aimedDamage = 50;
    [SerializeField, Min(1)] private int bombDamage = 50;
    [SerializeField, Min(0f)] private float bombKnockbackDistance = 1f;

    private Collider[] playerColliders;
    private InputAction rayAction;
    private InputAction projectileAction;

    private void Awake()
    {
        playerColliders = GetComponentsInChildren<Collider>();
    }

    private void Start()
    {
        InputActionAsset actions = GetComponent<PlayerInput>().actions;
        rayAction = actions.FindAction("Player/Attack", true);
        projectileAction = actions.FindAction("Player/FireProjectile", true);
    }

    private void LateUpdate()
    {
        int damage = cameraAim != null && cameraAim.IsZooming ? aimedDamage : normalDamage;
        bool firedRay = rayAction.WasPressedThisFrame();
        if (firedRay)
        {
            FireRay(damage);
        }

        if (isActiveAndEnabled && projectileAction.WasPressedThisFrame())
        {
            FireProjectile();
        }

        if (firedRay && isActiveAndEnabled)
        {
            gunRecoil?.Play();
            cameraAim?.PlayShotRecoil();
        }
    }

    private void FireRay(int damage)
    {
        // 기본 Raycast 마스크는 Player가 사용하는 Ignore Raycast 레이어를 제외한다.
        if (!Physics.Raycast(firePosition.position, firePosition.forward, out RaycastHit hit,
                rayRange, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            return;
        }

        Enemy enemy = hit.collider.GetComponentInParent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeHit(damage, hit.point);
            if (enemyHitSound != null)
            {
                // 거리에 상관없이 명중을 알아차릴 수 있도록 카메라 근처에서 재생한다.
                AudioSource.PlayClipAtPoint(enemyHitSound, firePosition.position);
            }
            return;
        }

        Vector3 position = hit.point + hit.normal * 0.02f;
        Quaternion rotation = Quaternion.FromToRotation(Vector3.forward, hit.normal);
        ParticleSystem impact = Instantiate(impactPrefab, position, rotation);
        impact.Play(true);
        Destroy(impact.gameObject, impactLifetime);
    }

    private void FireProjectile()
    {
        Bullet bullet = Instantiate(bulletPrefab, firePosition.position, firePosition.rotation);
        bullet.SetExplosionDamage(bombDamage, bombKnockbackDistance);
        Collider bulletCollider = bullet.GetComponent<SphereCollider>();

        // 발사한 플레이어의 충돌체만 제외한다.
        foreach (Collider playerCollider in playerColliders)
        {
            Physics.IgnoreCollision(bulletCollider, playerCollider);
        }
    }
}
