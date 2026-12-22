using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Animator))]
public sealed class EnemyAttackAnimationEvent : MonoBehaviour
{
    public void OnAttackHit()
    {
        // Animator가 있는 모델의 이벤트를 부모 Enemy에 전달한다.
        GetComponentInParent<Enemy>()?.ResolveAttackHit();
    }
}
