using UnityEngine;

[RequireComponent(typeof(CharacterController))]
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
    [SerializeField] private Transform target;
    [SerializeField, Min(0f)] private float idleDealyTime = 2f;
    [SerializeField, Min(0f)] private float moveSpeed = 5f;
    [SerializeField, Min(0f)] private float attackRange = 2f;
    [SerializeField, Min(1)] private int hp = 100;
    [SerializeField] private float headHitHeight = 0.6f;
    [SerializeField, Min(0f)] private float damageDelayTime = 2f;

    private CharacterController characterController;
    private float idleElapsedTime;
    private float damageEndTime;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        switch (currentState)
        {
            case EnemyState.Idle:
                idleElapsedTime += Time.deltaTime;
                if (idleElapsedTime >= idleDealyTime)
                {
                    idleElapsedTime = 0f;
                    currentState = EnemyState.Move;
                }
                break;

            case EnemyState.Move:
                MoveToTarget();
                break;


            case EnemyState.Damage:
                if (Time.time >= damageEndTime)
                {
                    idleElapsedTime = 0f;
                    currentState = EnemyState.Idle;
                }
                break;
        }
    }

    public void TakeHit(int damage, Vector3 hitPoint)
    {
        if (currentState == EnemyState.Die)
        {
            return;
        }

        // 캡슐 중심에서 머리 높이 이상에 맞으면 남은 체력과 관계없이 처치한다.
        bool isHeadHit = transform.InverseTransformPoint(hitPoint).y >= headHitHeight;
        hp = isHeadHit ? 0 : Mathf.Max(0, hp - damage);
        if (hp == 0)
        {
            currentState = EnemyState.Die;
            characterController.enabled = false;
            Destroy(gameObject);
            return;
        }

        // 피격 중에 다시 맞으면 마지막 명중 시점부터 대기 시간을 센다.
        currentState = EnemyState.Damage;
        damageEndTime = Time.time + damageDelayTime;
    }

    private void MoveToTarget()
    {
        if (target == null)
        {
            return;
        }

        Vector3 offset = target.position - transform.position;
        float attackRangeSquared = attackRange * attackRange;
        if (offset.sqrMagnitude > attackRangeSquared)
        {
            // 목표가 점프해도 적의 이동 방향은 바닥과 평행하게 유지한다.
            Vector3 horizontalOffset = new Vector3(offset.x, 0f, offset.z);
            characterController.Move(Vector3.ClampMagnitude(horizontalOffset, moveSpeed * Time.deltaTime));
            offset = target.position - transform.position;
        }

        if (offset.sqrMagnitude <= attackRangeSquared)
        {
            currentState = EnemyState.Attack;
        }
    }

}
