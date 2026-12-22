using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public sealed class Bullet : MonoBehaviour
{
    [SerializeField, Min(0f)] private float speed = 15f;
    [SerializeField] private ParticleSystem explosionPrefab;
    [SerializeField, Min(0.1f)] private float explosionLifetime = 3f;

    private bool hasExploded;
    private int explosionDamage;
    private float knockbackDistance;

    private void Awake()
    {
        // 처음 한 번만 속도를 정하고 이후에는 Rigidbody의 중력과 충돌에 맡긴다.
        GetComponent<Rigidbody>().linearVelocity = transform.forward * speed;
    }

    public void SetExplosionDamage(int damage, float distance)
    {
        explosionDamage = damage;
        knockbackDistance = distance;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasExploded)
        {
            return;
        }

        hasExploded = true;
        Vector3 hitPoint = transform.position;
        Vector3 hitNormal = Vector3.zero;
        if (collision.contactCount > 0)
        {
            ContactPoint contact = collision.GetContact(0);
            hitPoint = contact.point;
            hitNormal = contact.normal;
        }

        // 폭발 효과와 넉백에 같은 위치를 사용한다.
        Vector3 explosionPosition = hitPoint + hitNormal * 0.02f;
        Enemy enemy = collision.collider.GetComponentInParent<Enemy>();
        if (enemy != null && explosionDamage > 0)
        {
            enemy.TakeExplosionHit(explosionDamage, explosionPosition, transform.forward, knockbackDistance);
        }

        if (explosionPrefab != null)
        {
            Quaternion rotation = collision.contactCount > 0
                ? Quaternion.FromToRotation(Vector3.back, hitNormal)
                : Quaternion.identity;

            ParticleSystem explosion = Instantiate(explosionPrefab, explosionPosition, rotation);
            explosion.Play(true);
            Destroy(explosion.gameObject, explosionLifetime);
        }

        Destroy(gameObject);
    }
}
