using UnityEngine;

public sealed class Enemy : MonoBehaviour
{
    private enum EnemyState
    {
        Idle = 0,
        Move,
        Attack,
        Damage,
        Die
    }

    // 기본값은 Idle(0)이며 현재 상태를 Inspector에서 확인할 수 있다.
    [SerializeField] private EnemyState currentState;
}
