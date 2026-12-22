using UnityEngine;
using UnityEngine.Serialization;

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

    private static readonly int[] animationStates =
    {
        Animator.StringToHash("Base Layer.Idle"),
        Animator.StringToHash("Base Layer.Move"),
        Animator.StringToHash("Base Layer.Attack"),
        Animator.StringToHash("Base Layer.Damage"),
        Animator.StringToHash("Base Layer.Die")
    };
    private static readonly int attackRate = Animator.StringToHash("AttackRate");
    private static readonly int damageRate = Animator.StringToHash("DamageRate");

    // 기본값은 Idle(0)이며 현재 상태를 Inspector에서 확인할 수 있다.
    [SerializeField] private EnemyState currentState;
    [SerializeField] private Transform target;
    [FormerlySerializedAs("idleDealyTime")]
    [SerializeField, Min(0f)] private float spawnDelayTime = 2f;
    [SerializeField, Min(0f)] private float moveSpeed = 5f;
    [SerializeField] private float gravity = -20f;
    [SerializeField, Min(0f)] private float attackRange = 2f;
    [SerializeField, Min(0.01f)] private float attackDelayTime = 1f;
    [SerializeField, Min(0.01f)] private float attackWindupTime = 0.55f;
    [SerializeField, Min(1)] private int attackDamage = 10;
    [SerializeField, Min(0.01f)] private float attackExitMargin = 0.5f;
    [SerializeField, Range(0f, 180f)] private float attackHitHalfAngle = 60f;
    [SerializeField, Min(1)] private int hp = 100;
    [SerializeField] private float headHitHeight = 0.6f;
    [SerializeField, Min(0f)] private float damageDelayTime = 0.5f;
    [SerializeField] private AnimationClip attackAnimation;
    [SerializeField] private AnimationClip damageAnimation;
    [SerializeField] private AnimationClip deathAnimation;

    private CharacterController characterController;
    private Animator animator;
    private PlayerHealth targetHealth;
    private GameManager gameManager;
    private float spawnWaitEndTime;
    private float nextAttackTime;
    private float attackImpactClipTime;
    private float attackRecoveryRate;
    private float damageEndTime;
    private float verticalSpeed;
    private bool damageReactionPending;
    private bool attackHitPending;
    private Vector3 pendingKnockback;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        if (attackAnimation != null)
        {
            foreach (AnimationEvent marker in attackAnimation.events)
            {
                if (marker.functionName == nameof(EnemyAttackAnimationEvent.OnAttackHit))
                {
                    attackImpactClipTime = marker.time;
                    break;
                }
            }
        }

        if (target == null)
        {
            // 프리팹에서 생성된 적은 씬의 Player를 직접 찾는다.
            target = GameObject.FindWithTag("Player")?.transform;
        }
        targetHealth = target != null ? target.GetComponent<PlayerHealth>() : null;
    }

    private void Start()
    {
        if (currentState == EnemyState.Idle)
        {
            spawnWaitEndTime = Time.time + spawnDelayTime;
        }

        if (animator != null)
        {
            animator.Play(animationStates[(int)currentState], 0, 0f);
        }
    }

    private void Update()
    {
        if ((gameManager != null && gameManager.IsFinished) || (targetHealth != null && !targetHealth.IsAlive))
        {
            if (animator != null)
            {
                animator.speed = 0f;
            }

            return;
        }

        if (currentState == EnemyState.Die || (gameManager != null && !gameManager.IsPlaying))
        {
            return;
        }

        float deltaTime = Time.deltaTime;
        // 대기하거나 피격 중에도 바닥이 없으면 아래로 떨어진다.
        verticalSpeed = characterController.isGrounded ? -2f : verticalSpeed + gravity * deltaTime;
        Vector3 verticalMovement = Vector3.up * (verticalSpeed * deltaTime);

        switch (currentState)
        {
            case EnemyState.Idle:
                if (Time.time >= spawnWaitEndTime)
                {
                    SetState(EnemyState.Move);
                }
                break;

            case EnemyState.Move:
                MoveToTarget(verticalMovement, deltaTime);
                return;

            case EnemyState.Attack:
                UpdateAttack();
                break;

            case EnemyState.Damage:
                if (Time.time >= damageEndTime)
                {
                    SetState(EnemyState.Idle);
                }
                break;
        }

        characterController.Move(verticalMovement);
    }

    public void SetGameManager(GameManager manager)
    {
        gameManager = manager;
    }

    public void TakeHit(int damage, Vector3 hitPoint)
    {
        // 캡슐 중심에서 머리 높이 이상에 맞으면 남은 체력과 관계없이 처치한다.
        bool isHeadHit = transform.InverseTransformPoint(hitPoint).y >= headHitHeight;
        ApplyDamage(isHeadHit ? hp : damage, Vector3.zero);
    }

    public void TakeExplosionHit(int damage, Vector3 explosionPosition, Vector3 projectileForward, float distance)
    {
        Vector3 direction = Vector3.ProjectOnPlane(transform.position - explosionPosition, Vector3.up).normalized;
        if (direction == Vector3.zero)
        {
            // 폭발이 적의 바로 위나 아래에서 일어나면 투척 방향을 기준으로 밀어낸다.
            direction = Vector3.ProjectOnPlane(projectileForward, Vector3.up).normalized;
            if (direction == Vector3.zero)
            {
                direction = Vector3.forward;
            }
        }

        ApplyDamage(damage, direction * distance);
    }

    private void ApplyDamage(int damage, Vector3 knockback)
    {
        if (currentState == EnemyState.Die || (gameManager != null && !gameManager.IsPlaying))
        {
            return;
        }

        hp = Mathf.Max(0, hp - damage);
        if (hp == 0)
        {
            ApplyKnockback(knockback);
            SetState(EnemyState.Die);
            characterController.enabled = false;
            if (animator != null)
            {
                // 마지막 적이 쓰러져 결과 화면이 떠도 사망 상태를 먼저 반영한다.
                animator.Update(0f);
            }

            gameManager?.RegisterKill();
            Destroy(gameObject, animator != null && deathAnimation != null ? deathAnimation.length : 0f);
            return;
        }

        pendingKnockback += knockback;
        if (IsAttackLocked())
        {
            // 체력은 즉시 깎고 피격 자세와 넉백은 공격이 끝난 뒤 적용한다.
            damageReactionPending = true;
            return;
        }

        StartDamageReaction();
    }

    private void StartDamageReaction()
    {
        ApplyKnockback(pendingKnockback);
        pendingKnockback = Vector3.zero;
        damageReactionPending = false;

        // 피격 중에 다시 맞으면 마지막 명중 시점부터 대기 시간을 센다.
        SetCombatAnimationRate(damageRate, damageAnimation, damageDelayTime);
        SetState(EnemyState.Damage);
        damageEndTime = Time.time + damageDelayTime;
    }

    private void ApplyKnockback(Vector3 knockback)
    {
        if (knockback != Vector3.zero)
        {
            // 벽이나 장애물을 뚫지 않도록 기존 충돌 이동을 사용한다.
            characterController.Move(knockback);
        }
    }

    private void SetState(EnemyState state)
    {
        // 첫 Idle을 벗어난 뒤에는 생성 대기 시간을 다시 적용하지 않는다.
        spawnWaitEndTime = 0f;
        bool playImmediately = currentState == state || state == EnemyState.Attack || state == EnemyState.Die;
        currentState = state;
        if (animator == null)
        {
            return;
        }

        int animationState = animationStates[(int)state];
        if (playImmediately)
        {
            animator.Play(animationState, 0, 0f);
        }
        else
        {
            animator.CrossFadeInFixedTime(animationState, 0.08f, 0, 0f);
        }
    }

    private void SetCombatAnimationRate(int parameter, AnimationClip clip, float duration)
    {
        // 공격 간격과 피격 대기 시간 안에 지정된 동작을 한 번씩 보여 준다.
        if (animator != null && clip != null)
        {
            animator.SetFloat(parameter, clip.length / Mathf.Max(0.01f, duration));
        }
    }

    private bool IsAttackLocked()
    {
        if (currentState != EnemyState.Attack)
        {
            return false;
        }

        if (Time.time < nextAttackTime)
        {
            return true;
        }

        if (animator == null || attackAnimation == null)
        {
            return false;
        }

        AnimatorStateInfo motion = animator.GetCurrentAnimatorStateInfo(0);
        return motion.fullPathHash == animationStates[(int)EnemyState.Attack] && motion.normalizedTime < 1f;
    }

    private void MoveToTarget(Vector3 movement, float deltaTime)
    {
        if (target == null)
        {
            characterController.Move(movement);
            return;
        }

        Vector3 offset = target.position - transform.position;
        float attackRangeSquared = attackRange * attackRange;
        if (offset.sqrMagnitude > attackRangeSquared)
        {
            // 목표가 점프해도 적의 이동 방향은 바닥과 평행하게 유지한다.
            Vector3 horizontalOffset = new Vector3(offset.x, 0f, offset.z);
            movement += Vector3.ClampMagnitude(horizontalOffset, moveSpeed * deltaTime);
        }

        Vector3 previousPosition = transform.position;
        characterController.Move(movement);

        // 벽에 닿으면 이동 요청 방향과 실제로 미끄러진 방향이 달라질 수 있다.
        Vector3 horizontalDirection = Vector3.ProjectOnPlane(transform.position - previousPosition, Vector3.up).normalized;
        if (horizontalDirection != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(horizontalDirection, Vector3.up);
        }

        if ((target.position - transform.position).sqrMagnitude <= attackRangeSquared)
        {
            Attack();
        }
    }

    private void UpdateAttack()
    {
        if (IsAttackLocked())
        {
            return;
        }

        if (damageReactionPending)
        {
            StartDamageReaction();
            return;
        }

        // 공격 시작 거리보다 조금 더 멀어져야 다시 이동한다.
        float exitRange = attackRange + attackExitMargin;
        if (target == null || (target.position - transform.position).sqrMagnitude >= exitRange * exitRange)
        {
            SetState(EnemyState.Move);
            return;
        }

        Attack();
    }

    private void Attack()
    {
        Vector3 direction = Vector3.ProjectOnPlane(target.position - transform.position, Vector3.up).normalized;
        if (direction != Vector3.zero)
        {
            // 공격을 시작할 때 방향을 정하고 타격까지 그대로 유지한다.
            transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        }

        attackHitPending = true;
        SetAttackPlayback();
        SetState(EnemyState.Attack);
        nextAttackTime = Time.time + attackDelayTime;
        Debug.Log("공격", this);
    }

    private void SetAttackPlayback()
    {
        if (animator == null || attackAnimation == null)
        {
            return;
        }

        if (attackImpactClipTime <= 0f || attackImpactClipTime >= attackAnimation.length)
        {
            SetCombatAnimationRate(attackRate, attackAnimation, attackDelayTime);
            return;
        }

        // 타격 전에는 회피 시간을 확보하고, 이후 팔을 회수하는 자세까지 재생한다.
        float windup = Mathf.Clamp(attackWindupTime, 0.01f, Mathf.Max(0.01f, attackDelayTime - 0.01f));
        animator.SetFloat(attackRate, attackImpactClipTime / windup);
        attackRecoveryRate = (attackAnimation.length - attackImpactClipTime) / Mathf.Max(0.01f, attackDelayTime - windup);
    }

    public void ResolveAttackHit()
    {
        if (currentState != EnemyState.Attack || !attackHitPending)
        {
            return;
        }

        // 한 번의 공격은 타격 순간에 한 번만 판정한다.
        attackHitPending = false;
        if (animator != null && attackRecoveryRate > 0f)
        {
            animator.SetFloat(attackRate, attackRecoveryRate);
        }

        if (targetHealth == null || !targetHealth.IsAlive || (gameManager != null && !gameManager.IsPlaying))
        {
            return;
        }

        Vector3 targetPosition = targetHealth.transform.position;
        Vector3 offset = targetPosition - transform.position;
        Vector3 horizontalOffset = Vector3.ProjectOnPlane(offset, Vector3.up);
        if (offset.sqrMagnitude > attackRange * attackRange ||
            Vector3.Angle(transform.forward, horizontalOffset) > attackHitHalfAngle)
        {
            return;
        }

        if (Physics.Linecast(characterController.bounds.center, targetPosition, out RaycastHit obstruction,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
            obstruction.collider.GetComponentInParent<PlayerHealth>() != targetHealth)
        {
            return;
        }

        targetHealth.TakeDamage(attackDamage);
    }
}
