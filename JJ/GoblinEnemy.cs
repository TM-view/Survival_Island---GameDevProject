using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(EnemyStats))]
[RequireComponent(typeof(EnemyAgent))]
[RequireComponent(typeof(Animator))]
public class GoblinEnemy : MonoBehaviour, IDamageable
{
    [Header("Patrol")]
    public float patrolRadius = 5f;
    public float averageWaitTime = 2f;
    public float waitVariance = 1f;

    [Header("Aura Zone")]
    public CircleCollider2D auraZone;

    [Header("Movement")]
    public float moveSpeed = 3f;
    public float decisionInterval = 0.3f; // เวลาเว้นตัดสินใจ
    public float fleeDistance = 30f;       // ระยะหนี
    public float safeDistancePercent = 0.7f; // ระยะปลอดภัยเป็น % ของ aura

    [Header("Aura Damage")]
    public float auraDamage = 5f;
    public float auraTickRate = 0.5f;

    [Header("Boss Variant")]
    public bool powerCreep = false;
    public float bossScaleMultiplier = 1.4f;

    EnemyStats stats;
    EnemyAgent agent;
    Animator animator;

    Transform player;
    Vector2 spawnPoint;
    float nextDecisionTime = 0f;

    enum State { Patrol, Chase, Dead }
    State currentState;

    void Awake()
    {
        stats = GetComponent<EnemyStats>();
        agent = GetComponent<EnemyAgent>();
        animator = GetComponent<Animator>();

        spawnPoint = transform.position;

        if (auraZone == null)
            auraZone = GetComponentInChildren<CircleCollider2D>();

        auraZone.isTrigger = true;
    }

    void Start()
    {
        if (powerCreep)
        {
            Debug.Log("Boss Goblin Activated");
            transform.localScale *= bossScaleMultiplier;

            stats.maxHP *= 2;
            stats.currentHP = stats.maxHP;
        }

        ChangeState(State.Patrol);
    }

    void Update()
    {
        if (currentState == State.Dead || agent.IsHit) return;

        HandleAnimation();

        if (currentState == State.Chase && player != null)
            ChaseUpdate();
    }

    // ================= TRIGGER จาก Child =================
    public void OnPlayerEnterAura(Transform playerTransform)
    {
        player = playerTransform;
        ChangeState(State.Chase);
    }

    // ================= CHASE =================
    void ChaseUpdate()
    {
        if (player == null) return;

        float auraRadius = auraZone.radius * auraZone.transform.lossyScale.x;
        float safeDistance = auraRadius * safeDistancePercent;
        float distToPlayer = Vector2.Distance(transform.position, player.position);

        if (Time.time < nextDecisionTime) return;
        nextDecisionTime = Time.time + decisionInterval;

        // =================== กำหนดเป้าหมาย ===================
        Vector2 targetPos;

        if (distToPlayer < safeDistance)
        {
            // Player ใกล้เกิน → หาจุดหนี
            targetPos = FindEscapePoint(transform.position, player.position, 15f);
            agent.MoveTo(targetPos);
        }
        else if (distToPlayer > safeDistance)
        {
            // Player ไกลเกิน → เดินเข้าหา safe distance
            Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
            targetPos = (Vector2)player.position - dir * safeDistance;
            agent.MoveTo(targetPos);
        }
        else
        {
            // อยู่ safe distance → หยุด
            agent.Stop();
        }
    }
    // ===== ฟังก์ชันช่วย =====
    Vector2 FindEscapePoint(Vector2 origin, Vector2 playerPos, float maxDistance)
    {
        Vector2 bestPoint = origin;
        float bestScore = -Mathf.Infinity;

        Vector2 dirToPlayer = ((Vector2)playerPos - origin).normalized;
        float angleRange = 45f; // ±45 องศา
        int samples = 20; // จำนวนจุดสุ่มใน sector

        for (int i = 0; i < samples; i++)
        {
            // มุมสุ่มใน sector ±45°
            float angle = Random.Range(-angleRange, angleRange) * Mathf.Deg2Rad;
            Vector2 rotatedDir = new Vector2(
                dirToPlayer.x * Mathf.Cos(angle) - dirToPlayer.y * Mathf.Sin(angle),
                dirToPlayer.x * Mathf.Sin(angle) + dirToPlayer.y * Mathf.Cos(angle)
            );

            Vector2 sample = origin - rotatedDir * maxDistance; // -rotatedDir = หนีจาก player

            NavMeshHit hit;
            if (!NavMesh.SamplePosition(sample, out hit, 0.5f, NavMesh.AllAreas))
                continue;

            // คะแนน = ไกลจาก player มากที่สุด
            float score = Vector2.Distance(hit.position, playerPos);

            if (score > bestScore)
            {
                bestScore = score;
                bestPoint = hit.position;
            }
        }

        return bestPoint;
    }
    // ================= STATE =================
    void ChangeState(State newState)
    {
        currentState = newState;

        switch (newState)
        {
            case State.Patrol:
                agent.StartPatrol(spawnPoint, patrolRadius, averageWaitTime, waitVariance);
                break;

            case State.Chase:
                agent.StopPatrol();
                nextDecisionTime = 0f;
                break;

            case State.Dead:
                agent.StopPatrol();
                agent.Stop();
                break;
        }
    }

    // ================= DAMAGE =================
    public void TakeDamage(DamageInfo info)
    {
        if (currentState == State.Dead || agent.IsHit) return;

        stats.TakeDamage(info.damageAmount);
        if (stats.IsDead) { Die(); return; }

        animator.SetTrigger("is_hit");
        agent.Stop();
        agent.ApplyHit(info.hitDirection, info.knockbackForce, info.hitDuration);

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
        if (currentState == State.Dead) return;
        animator.SetBool("is_walking", agent.IsMoving() && !agent.IsHit);
    }
}