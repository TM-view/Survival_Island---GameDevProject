using UnityEngine;
using System.Collections;
[RequireComponent(typeof(EnemyStats))]
[RequireComponent(typeof(EnemyAgent))]
[RequireComponent(typeof(Animator))]
public class WormEnemy : MonoBehaviour, IDamageable
{
    [Header("Patrol")]
    public float patrolRadius = 5f;
    public float averageWaitTime = 2f;
    public float waitVariance = 1f;

    [Header("Detection")]
    public float detectionRange = 8f;
    public float chaseRange = 10f;
    public float attackRange = 6f;

    [Header("Attack")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float attackCooldown = 2f;
    public float spreadAngle = 15f;

    [Header("Boss Variant")]
    public bool powerCreep = false;
    public float bossScaleMultiplier = 1.4f;

    EnemyStats stats;
    EnemyAgent agent;
    Animator animator;

    Transform player;
    Vector2 spawnPoint;

    float attackTimer;
    [SerializeField] float damage = 10f;
    float findTimer;
    float findInterval = 1f;

    public AudioClip FireballSound;

    enum State
    {
        Patrol,
        Chase,
        Attack,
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
        if (powerCreep)
        {
            Debug.Log("Boss Worm Activated");
            transform.localScale *= bossScaleMultiplier;

            stats.maxHP *= 2;
            stats.currentHP = stats.maxHP;
        }

        ChangeState(State.Patrol);
    }

    void Update()
    {
        if (currentState == State.Dead)
            return;

        if (agent.IsHit)
            return;

        TryFindPlayer();

        HandleAnimation();

        if (player == null)
            return;

        float distToPlayer =
            Vector2.Distance(transform.position, player.position);

        float distFromSpawn =
            Vector2.Distance(transform.position, spawnPoint);

        attackTimer -= Time.deltaTime;

        switch (currentState)
        {
            case State.Patrol:

                if (distToPlayer <= detectionRange)
                    ChangeState(State.Chase);

                break;

            case State.Chase:

                if (distFromSpawn > chaseRange)
                {
                    ChangeState(State.Patrol);
                    return;
                }

                if (distToPlayer <= attackRange)
                {
                    ChangeState(State.Attack);
                    return;
                }

                agent.MoveTo(player.position);
                break;

            case State.Attack:

                agent.Stop();

                if (distToPlayer > attackRange + 0.5f)
                {
                    ChangeState(State.Chase);
                    return;
                }

                if (attackTimer <= 0f)
                {
                    attackTimer = attackCooldown;

                    animator.ResetTrigger("is_attack");
                    animator.SetTrigger("is_attack");
                }

                break;
        }
    }

    // ================= FIND PLAYER =================

    void TryFindPlayer()
    {
        if (player != null)
            return;

        findTimer -= Time.deltaTime;

        if (findTimer <= 0f)
        {
            findTimer = findInterval;

            GameObject p = GameObject.FindGameObjectWithTag("Player");

            if (p != null)
                player = p.transform;
        }
    }

    // ================= STATE =================

    void ChangeState(State newState)
    {
        currentState = newState;

        switch (newState)
        {
            case State.Patrol:

                agent.StartPatrol(
                    spawnPoint,
                    patrolRadius,
                    averageWaitTime,
                    waitVariance
                );

                break;

            case State.Chase:

                agent.StopPatrol();
                break;

            case State.Attack:

                agent.StopPatrol();
                break;

            case State.Dead:

                agent.StopPatrol();
                agent.Stop();
                break;
        }
    }

    // ================= ATTACK =================

    public void Animation_Shoot()
    {
        if (player == null)
            return;

        Vector2 baseDir =
            (player.position - firePoint.position).normalized;

        if (!powerCreep)
        {
            FireProjectile(baseDir);

            Vector2 left = Quaternion.Euler(0, 0, spreadAngle) * baseDir;
            Vector2 right = Quaternion.Euler(0, 0, -spreadAngle) * baseDir;

            FireProjectile(left);
            FireProjectile(right);
        }
        else
        {
            StartCoroutine(BossShoot(baseDir));
        }
    }
    IEnumerator BossShoot(Vector2 baseDir)
    {
        // wave 1
        ShootFive(baseDir, 0f);

        yield return new WaitForSeconds(0.2f);

        // wave 2 (ฟันปลา)
        ShootFive(baseDir, spreadAngle * 0.5f);
    }
    void ShootFive(Vector2 baseDir, float offset)
    {
        FireProjectile(Quaternion.Euler(0, 0, offset) * baseDir);

        FireProjectile(Quaternion.Euler(0, 0, spreadAngle + offset) * baseDir);
        FireProjectile(Quaternion.Euler(0, 0, -spreadAngle + offset) * baseDir);

        FireProjectile(Quaternion.Euler(0, 0, spreadAngle * 2 + offset) * baseDir);
        FireProjectile(Quaternion.Euler(0, 0, -spreadAngle * 2 + offset) * baseDir);
    }

    void FireProjectile(Vector2 dir)
    {
        if (projectilePrefab == null || firePoint == null)
            return;
        AudioManager.Instance.PlaySFX(FireballSound);
        GameObject proj =
            Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        // ⭐ ignore collision กับตัวคนยิง
        Collider2D projCol = proj.GetComponent<Collider2D>();
        Collider2D[] attackerCols = GetComponentsInChildren<Collider2D>();

        foreach (var c in attackerCols)
        {
            Physics2D.IgnoreCollision(projCol, c);
        }

        WormProjectile wp = proj.GetComponent<WormProjectile>();

        if (wp != null)
            wp.Initialize(dir, damage, gameObject);
    }

    // ================= DAMAGE =================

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
        agent.Stop();
        agent.ApplyHit(
            info.hitDirection,
            info.knockbackForce,
            info.hitDuration
        );

        if (info.attacker != null)
            player = info.attacker.transform;

        ChangeState(State.Chase);
    }

    void Die()
    {
        ChangeState(State.Dead);

        animator.SetBool("is_dead", true);

        Destroy(gameObject, 2f);
    }

    // ================= ANIMATION =================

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