using UnityEngine;

[RequireComponent(typeof(EnemyStats))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(EnemyAgent))]
public class DeerEnemy : MonoBehaviour, IDamageable
{
    [Header("Patrol Settings")]
    public float patrolRadius = 6f;
    public float averageWaitTime = 2f;
    public float waitVariance = 1f;

    [Header("Flee Settings")]
    public float fleeDistance = 8f;
    public float safeDistance = 10f;
    public float fleeSpeedMultiplier = 1.8f;
    public float staminaDrainPerSecond = 1f;
    public float staminaRecoverPerSecond = 0.8f;

    EnemyStats stats;
    EnemyAgent agent;
    Animator animator;

    Vector2 spawnPoint;
    Transform attacker;

    float originalSpeed;

    enum State
    {
        Patrol,
        Flee,
        Dead
    }

    State currentState;

    void Awake()
    {
        stats = GetComponent<EnemyStats>();
        agent = GetComponent<EnemyAgent>();
        animator = GetComponent<Animator>();

        spawnPoint = transform.position;
    }

    void Start()
    {
        originalSpeed = agent.GetSpeed();
        ChangeState(State.Patrol);
    }

    void Update()
    {
        if (currentState == State.Dead)
            return;

        if (agent.IsHit)
            return;

        // ===== animation =====
        HandleAnimation();

        switch (currentState)
        {
            case State.Patrol:
                stats.RecoverStamina(staminaRecoverPerSecond * Time.deltaTime);
                break;

            case State.Flee:
                HandleFlee();
                break;
        }
    }

    // ================= State =================

    void ChangeState(State newState)
    {
        currentState = newState;

        switch (newState)
        {
            case State.Patrol:

                attacker = null;

                agent.SetSpeed(originalSpeed);

                agent.StartPatrol(
                    spawnPoint,
                    patrolRadius,
                    averageWaitTime,
                    waitVariance
                );

                break;

            case State.Flee:

                agent.StopPatrol();
                agent.SetSpeed(originalSpeed * fleeSpeedMultiplier);

                break;

            case State.Dead:

                agent.StopPatrol();
                agent.Stop();

                break;
        }
    }

    // ================= Damage =================

    public void TakeDamage(DamageInfo info)
    {
        if (currentState == State.Dead)
            return;
        if (agent.IsHit)
            return;

        stats.TakeDamage(info.damageAmount);

        if (stats.IsDead)
        {
            Die();
            return;
        }

        animator.SetTrigger("is_hit");

        // attacker
        if (info.attacker != null)
            attacker = info.attacker.transform;
        agent.Stop();
        // knockback
        agent.ApplyHit(
            info.hitDirection,
            info.knockbackForce,
            info.hitDuration
        );

        // หลังโดนตีให้หนี
        ChangeState(State.Flee);
    }

    void Die()
    {
        ChangeState(State.Dead);

        animator.SetBool("is_dead", true);

        Destroy(gameObject, 2f);
    }

    // ================= Flee =================

    void HandleFlee()
    {
        if (attacker == null)
        {
            ChangeState(State.Patrol);
            return;
        }

        float dist = Vector2.Distance(
            transform.position,
            attacker.position
        );

        // ===== หนีไกลพอ =====
        if (dist >= safeDistance)
        {
            ChangeState(State.Patrol);
            return;
        }

        // ===== stamina หมด =====
        if (!stats.UseStamina(
            staminaDrainPerSecond * Time.deltaTime))
        {
            ChangeState(State.Patrol);
            return;
        }

        Vector2 dir =
            (transform.position - attacker.position).normalized;

        Vector2 target =
            (Vector2)transform.position + dir * fleeDistance;

        agent.MoveTo(target);
    }

    // ================= Animation =================

    void HandleAnimation()
    {
        if (currentState == State.Dead)
            return;

        if (agent.IsHit)
        {
            animator.SetBool("is_walking", false);
            return;
        }

        animator.SetBool("is_walking", agent.IsMoving());
    }
}