using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public sealed class Bullet : MonoBehaviour
{
    [SerializeField, Min(0f)] private float speed = 15f;
    [SerializeField] private ParticleSystem explosionPrefab;
    [SerializeField, Min(0.1f)] private float explosionLifetime = 3f;

    private bool hasExploded;

    private void Awake()
    {
        // 처음 한 번만 속도를 정하고 이후에는 Rigidbody의 중력과 충돌에 맡긴다.
        GetComponent<Rigidbody>().linearVelocity = transform.forward * speed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasExploded)
        {
            return;
        }

        hasExploded = true;
        if (explosionPrefab != null)
        {
            Vector3 position = transform.position;
            Quaternion rotation = Quaternion.identity;
            if (collision.contactCount > 0)
            {
                ContactPoint contact = collision.GetContact(0);
                // 효과가 충돌 표면에 묻히지 않도록 표면 바깥에 조금 띄운다.
                position = contact.point + contact.normal * 0.02f;
                rotation = Quaternion.FromToRotation(Vector3.back, contact.normal);
            }

            ParticleSystem explosion = Instantiate(explosionPrefab, position, rotation);
            explosion.Play(true);
            Destroy(explosion.gameObject, explosionLifetime);
        }

        Destroy(gameObject);
    }
}
