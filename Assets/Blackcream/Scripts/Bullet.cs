using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public sealed class Bullet : MonoBehaviour
{
    [SerializeField, Min(0f)] private float speed = 15f;

    private void Awake()
    {
        // 처음 한 번만 속도를 정하고 이후에는 Rigidbody의 중력과 충돌에 맡긴다.
        GetComponent<Rigidbody>().linearVelocity = transform.forward * speed;
    }
}
