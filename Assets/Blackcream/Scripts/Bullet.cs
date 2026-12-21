using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public sealed class Bullet : MonoBehaviour
{
    [SerializeField, Min(0f)] private float speed = 15f;
    [SerializeField] private ParticleSystem explosionPrefab;
    [SerializeField, Min(0.1f)] private float explosionLifetime = 3f;

    private bool hasExploded;
    private int shotDamage;

    private void Awake()
    {
        // 처음 한 번만 속도를 정하고 이후에는 Rigidbody의 중력과 충돌에 맡긴다.
        GetComponent<Rigidbody>().linearVelocity = transform.forward * speed;
    }

    public void SetDamage(int damage)
    {
        // 곡사 총알은 발사 시점의 피해량을 명중할 때까지 유지한다.
        shotDamage = damage;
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

        Enemy enemy = collision.collider.GetComponentInParent<Enemy>();
        if (enemy != null && shotDamage > 0)
        {
            enemy.TakeHit(shotDamage, hitPoint);
        }

        if (explosionPrefab != null)
        {
            // 효과가 충돌 표면에 묻히지 않도록 표면 바깥에 조금 띄운다.
            Vector3 position = hitPoint + hitNormal * 0.02f;
            Quaternion rotation = collision.contactCount > 0
                ? Quaternion.FromToRotation(Vector3.back, hitNormal)
                : Quaternion.identity;

            ParticleSystem explosion = Instantiate(explosionPrefab, position, rotation);
            explosion.Play(true);
            Destroy(explosion.gameObject, explosionLifetime);
        }

        Destroy(gameObject);
    }
}
