using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAgent : MonoBehaviour
{
    NavMeshAgent agent;
    SpriteRenderer sprite;

    // ===== Patrol Data =====
    Vector2 patrolCenter;
    float patrolRadius;
    float averageWaitTime;
    float waitVariance;

    float waitTimer;
    float currentWaitTime;
    bool isPatrolling;

    [Header("Flip")]
    public bool enableFlip = true;
    public float flipThreshold = 0.05f;

    public BiomeData biomeData;
    [SerializeField] private List<int> allowedBiomesList;

    // ===== Hit Reaction =====
    Vector2 hitVelocity;
    float hitTimer;

    public bool IsHit => hitTimer > 0;

    public bool ignoreBiomeCheck = false;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;

        sprite = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        HandleHit();

        if (IsHit)
            return;

        if (isPatrolling)
            PatrolUpdate();

        HandleFlip();
    }

    // ================= Movement =================

    public bool MoveTo(Vector2 target)
    {
        if (!agent.isActiveAndEnabled) return false;
        if (!agent.isOnNavMesh) return false;

        NavMeshHit hit;
        if (!NavMesh.SamplePosition(target, out hit, 1.0f, NavMesh.AllAreas))
            return false;

        agent.isStopped = false;
        agent.SetDestination(hit.position);
        return true;
    }

    public void Stop()
    {
        if (!agent.isActiveAndEnabled) return;
        if (!agent.isOnNavMesh) return;

        agent.isStopped = true;
        agent.ResetPath();
    }

    // ================= Hit Reaction =================

    public bool HandleHit()
    {
        if (hitTimer <= 0)
        {
            agent.enabled = true;
            return false;
        }
        hitTimer -= Time.deltaTime;

        transform.position += (Vector3)(hitVelocity * Time.deltaTime);
        agent.nextPosition = transform.position;
        if (hitTimer <= 0)
        {
            hitVelocity = Vector2.zero;
        }

        return true;
    }

    public void ApplyHit(Vector2 dir, float force, float duration)
    {
        agent.enabled = false;
        Stop();

        hitVelocity = dir.normalized * force;
        hitTimer = duration;
    }

    // ================= Speed =================

    public void SetSpeed(float speed)
    {
        agent.speed = speed;
    }

    public float GetSpeed()
    {
        return agent.speed;
    }

    public bool IsMoving()
    {
        return agent.velocity.sqrMagnitude > 0.01f;
    }

    bool Reached()
    {
        if (!agent.isOnNavMesh) return false;
        if (agent.pathPending) return false;

        return agent.remainingDistance <= agent.stoppingDistance &&
               (!agent.hasPath || agent.velocity.sqrMagnitude == 0f);
    }

    // ================= Patrol =================

    public void StartPatrol(Vector2 center, float radius, float avgWait, float variance)
    {
        patrolCenter = center;
        patrolRadius = radius;
        averageWaitTime = avgWait;
        waitVariance = variance;

        isPatrolling = true;
        GoToRandomPoint();
    }

    public void StopPatrol()
    {
        isPatrolling = false;
        Stop();
    }

    void PatrolUpdate()
    {
        if (!Reached()) return;

        waitTimer += Time.deltaTime;

        if (waitTimer >= currentWaitTime)
        {
            waitTimer = 0f;
            GoToRandomPoint();
        }
    }

    void GoToRandomPoint()
    {
        for (int i = 0; i < 5; i++)
        {
            Vector2 randomPoint =
                patrolCenter + Random.insideUnitCircle * patrolRadius;

            if (!IsBiomeAllowed(randomPoint))
                continue;

            if (MoveTo(randomPoint))
            {
                currentWaitTime =
                    averageWaitTime + Random.Range(-waitVariance, waitVariance);

                currentWaitTime = Mathf.Max(currentWaitTime, 0.1f);
                return;
            }
        }

        Stop();
    }

    bool IsBiomeAllowed(Vector2 worldPos)
    {
        if (ignoreBiomeCheck)
            return true;
        if (biomeData == null || biomeData.biomeArray == null)
            return true;

        int x = Mathf.FloorToInt(worldPos.x);
        int y = Mathf.FloorToInt(worldPos.y);

        if (x < 0 || y < 0 ||
            x >= biomeData.width ||
            y >= biomeData.height)
            return false;

        int index = x + y * biomeData.width;

        int biome = biomeData.biomeArray[index];

        if (allowedBiomesList == null || allowedBiomesList.Count == 0)
            return true;

        return allowedBiomesList.Contains(biome);
    }

    // ================= Flip =================

    void HandleFlip()
    {
        if (!enableFlip) return;

        Vector3 dir = agent.desiredVelocity;
        if (dir.sqrMagnitude < 0.01f) return;

        Vector3 scale = transform.localScale;

        if (dir.x > flipThreshold)
            scale.x = Mathf.Abs(scale.x);
        else if (dir.x < -flipThreshold)
            scale.x = -Mathf.Abs(scale.x);

        transform.localScale = scale;
    }
}