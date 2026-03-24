using UnityEngine;

[RequireComponent(typeof(EnemyStats))]
[RequireComponent(typeof(EnemyAgent))]
[RequireComponent(typeof(Animator))]
public class SlimeEnemy : MonoBehaviour, IDamageable
{
    [Header("Ranges")]
    public float detectionRange = 8f;
    public float chaseRange = 12f;
    public float explodeRange = 1.2f;

    [Header("Explosion")]
    public ExplosionHitbox explosionHitbox;

    EnemyStats stats;
    EnemyAgent agent;
    Animator animator;

    Transform player;
    Vector2 spawnPoint;
    public AudioClip ExplosionSound;
    enum State
    {
        Idle,
        Chase,
        Return,
        Explode,
        Dead
    }

    State state;

    float repathTimer;
    float repathInterval = 0.25f;

    float findTimer;
    float findInterval = 1f;

    void Awake()
    {
        stats = GetComponent<EnemyStats>();
        agent = GetComponent<EnemyAgent>();
        animator = GetComponent<Animator>();

        spawnPoint = transform.position;
    }

    void Start()
    {
        ChangeState(State.Idle);
    }

    void Update()
    {
        if (state == State.Dead)
            return;

        if (agent.IsHit)
            return;

        TryFindPlayer();

        HandleAnimation();

        float distToPlayer = player != null
            ? Vector2.Distance(transform.position, player.position)
            : Mathf.Infinity;

        float distFromSpawn =
            Vector2.Distance(transform.position, spawnPoint);

        switch (state)
        {
            case State.Idle:

                agent.Stop();

                if (player != null && distToPlayer <= detectionRange)
                    ChangeState(State.Chase);

                break;

            case State.Chase:

                if (distFromSpawn > chaseRange)
                {
                    ChangeState(State.Return);
                    return;
                }

                if (distToPlayer <= explodeRange)
                {
                    ChangeState(State.Explode);
                    return;
                }

                UpdateChasePath();

                break;

            case State.Return:

                if (player != null && distToPlayer <= detectionRange)
                {
                    ChangeState(State.Chase);
                    return;
                }

                if (Vector2.Distance(transform.position, spawnPoint) < 0.2f)
                {
                    ChangeState(State.Idle);
                    return;
                }

                UpdateReturnPath();

                break;

            case State.Explode:
                agent.Stop();
                break;
        }
    }

    // ================= PATH UPDATE =================

    void UpdateChasePath()
    {
        if (player == null)
            return;

        repathTimer -= Time.deltaTime;

        if (repathTimer <= 0f)
        {
            repathTimer = repathInterval;
            agent.MoveTo(player.position);
        }
    }

    void UpdateReturnPath()
    {
        repathTimer -= Time.deltaTime;

        if (repathTimer <= 0f)
        {
            repathTimer = repathInterval;
            agent.MoveTo(spawnPoint);
        }
    }

    // ================= PLAYER FIND =================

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
        state = newState;

        switch (newState)
        {
            case State.Idle:
                agent.Stop();
                break;

            case State.Chase:
                repathTimer = 0f;
                break;

            case State.Return:
                repathTimer = 0f;
                break;

            case State.Explode:

                agent.Stop();

                animator.ResetTrigger("is_attack");
                animator.SetTrigger("is_attack");

                break;

            case State.Dead:
                agent.Stop();
                break;
        }
    }

    // ================= ANIMATION EVENTS =================

    public void Animation_Explode()
    {
        if (explosionHitbox != null)
        {
            AudioManager.Instance.PlaySFX(ExplosionSound);
            explosionHitbox.Explode(gameObject);
        }
    }


    public void Animation_Destroy()
    {
        Destroy(gameObject);
    }

    // ================= DAMAGE =================

    public void TakeDamage(DamageInfo info)
    {
        if (state == State.Dead)
            return;
        if (agent.IsHit)
            return;

        stats.TakeDamage(info.damageAmount);

        if (stats.IsDead)
        {
            state = State.Dead;
            Destroy(gameObject);
            return;
        }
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

    // ================= ANIMATION =================

    void HandleAnimation()
    {
        if (state == State.Dead)
            return;

        if (agent.IsHit)
        {
            animator.SetBool("is_walking", false);
            return;
        }

        animator.SetBool("is_walking", agent.IsMoving());
    }
}