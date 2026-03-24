using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(EnemyStats))]
[RequireComponent(typeof(EnemyAgent))]
[RequireComponent(typeof(Animator))]
public class MinotaurEnemy : MonoBehaviour, IDamageable
{
    EnemyStats stats;
    EnemyAgent agent;
    Animator animator;
    List<GameObject> summonedEnemies = new List<GameObject>();
    Transform player;
    SpriteRenderer sr;
    enum State
    {
        Idle,
        Decision,
        MoveToOverhead,
        UsingSkill,
        Recovery,
        Dead
    }

    enum Skill
    {
        Overhead,
        Whirlwind,
        Summon
    }

    State currentState;
    Skill currentSkill;

    [Header("Timing")]
    public float decisionTime = 0.5f;
    public Vector2 recoveryTime = new Vector2(1f, 5f);

    float decisionTimer;
    float recoveryTimer;

    [Header("Cooldown")]
    public Vector2 overheadCooldown = new Vector2(3f, 6f);
    public Vector2 whirlwindCooldown = new Vector2(5f, 8f);
    public Vector2 summonCooldown = new Vector2(8f, 12f);

    float overheadCD;
    float whirlwindCD;
    float summonCD;

    [Header("Overhead Detection")]
    public BossAttackDetector overheadDetector;
    float overheadMoveTimer;

    [Header("Whirlwind")]
    public float whirlwindDuration = 3f;
    public bool whirlwindActive;
    public float whirlwindTimer;


    [Header("Summon")]
    public GameObject[] summonPrefabs;
    public Transform[] summonPoints;

    bool skillFinished;

    public AudioClip AxeSlashSound;
    public AudioClip SummonSound;
    public AudioClip SpinSound;

    void Awake()
    {
        stats = GetComponent<EnemyStats>();
        agent = GetComponent<EnemyAgent>();
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");

        if (p != null)
        {
            player = p.transform;
            ChangeState(State.Idle);
        }
    }

    IEnumerator FlashRed()
    {
        sr.color = Color.red;

        yield return new WaitForSeconds(0.3f);

        sr.color = Color.white;
    }

    void Update()
    {
        if (currentState == State.Dead)
            return;

        if (agent.IsHit)
            return;

        if (player == null)
            return;

        CooldownTick();

        switch (currentState)
        {
            case State.Idle:

                decisionTimer -= Time.deltaTime;

                if (decisionTimer <= 0)
                    ChangeState(State.Decision);

                break;

            case State.Decision:

                ChooseSkill();
                break;

            case State.MoveToOverhead:

                HandleOverheadMove();
                break;

            case State.UsingSkill:

                if (currentSkill == Skill.Whirlwind && whirlwindActive)
                {
                    whirlwindTimer -= Time.deltaTime;

                    if (whirlwindTimer <= 0f)
                    {
                        whirlwindActive = false;

                        animator.SetBool("whirlwind", false);

                        agent.Stop();
                    }
                }

                if (skillFinished)
                {
                    skillFinished = false;
                    ChangeState(State.Recovery);
                }

                break;

            case State.Recovery:

                recoveryTimer -= Time.deltaTime;

                if (recoveryTimer <= 0)
                    ChangeState(State.Idle);

                break;
        }

        HandleAnimation();
    }

    void CooldownTick()
    {
        overheadCD -= Time.deltaTime;
        whirlwindCD -= Time.deltaTime;
        summonCD -= Time.deltaTime;
    }

    void ChooseSkill()
    {
        List<Skill> available = new List<Skill>();

        if (overheadCD <= 0)
            available.Add(Skill.Overhead);

        if (whirlwindCD <= 0)
            available.Add(Skill.Whirlwind);

        if (summonCD <= 0)
            available.Add(Skill.Summon);

        if (available.Count == 0)
        {
            ChangeState(State.Recovery);
            return;
        }

        currentSkill = available[Random.Range(0, available.Count)];

        if (currentSkill == Skill.Overhead)
        {
            overheadMoveTimer = 3f;
            overheadDetector.playerInside = false;

            ChangeState(State.MoveToOverhead);
        }
        else
        {
            UseSkill();
        }
    }

    void HandleOverheadMove()
    {
        overheadMoveTimer -= Time.deltaTime;

        agent.MoveTo(player.position);

        if (overheadDetector.playerInside)
        {
            agent.Stop();
            UseSkill();
        }

        if (overheadMoveTimer <= 0)
        {
            agent.Stop();
            ChangeState(State.Decision);
        }
    }

    void UseSkill()
    {
        currentState = State.UsingSkill;

        switch (currentSkill)
        {
            case Skill.Overhead:

                overheadCD = Random.Range(
                    overheadCooldown.x,
                    overheadCooldown.y);

                animator.SetTrigger("overhead_slash");

                break;

            case Skill.Whirlwind:

                whirlwindCD = Random.Range(
                    whirlwindCooldown.x,
                    whirlwindCooldown.y);

                whirlwindTimer = whirlwindDuration;

                whirlwindActive = true;

                animator.SetBool("whirlwind", true);

                break;

            case Skill.Summon:

                summonCD = Random.Range(
                    summonCooldown.x,
                    summonCooldown.y);

                animator.SetTrigger("summon");

                break;
        }
    }

    void ChangeState(State newState)
    {
        currentState = newState;

        switch (newState)
        {
            case State.Idle:

                decisionTimer = decisionTime;
                break;

            case State.Recovery:

                recoveryTimer =
                    Random.Range(recoveryTime.x, recoveryTime.y);

                break;
        }
    }

    void KillSummonedEnemies()
    {
        foreach (var enemy in summonedEnemies)
        {
            if (enemy != null)
            {
                Destroy(enemy);
            }
        }

        summonedEnemies.Clear();
    }


    public void Animation_Sound(int index)
    {
        switch(index)
        {
            case 0:
                AudioManager.Instance.PlaySFX(AxeSlashSound);
                break;
            case 1:
                AudioManager.Instance.PlaySFX(SummonSound);
                break;
            case 2:
                AudioManager.Instance.PlaySFX(SpinSound);
                break;
            }
        }
    // ================= SUMMON =================

    public void Animation_Summon()
    {
        for (int i = 0; i < 2; i++)
        {
            GameObject prefab =
                summonPrefabs[Random.Range(0, summonPrefabs.Length)];

            Transform point =
                summonPoints[Random.Range(0, summonPoints.Length)];

            var obj = Instantiate(prefab, point.position, Quaternion.identity);
            obj.GetComponent<EnemyAgent>().ignoreBiomeCheck = true;
            summonedEnemies.Add(obj);
        }
    }

    // ================= WHIRLWIND =================

    public void Animation_WhirlwindStart()
    {
        StartCoroutine(WhirlwindMove());
    }

    IEnumerator WhirlwindMove()
    {
        while (whirlwindActive)
        {
            agent.MoveTo(player.position);

            yield return null;
        }

        agent.Stop();
    }

    // ================= SKILL END =================

    public void Animation_SkillFinished()
    {
        skillFinished = true;
    }

    // ================= DAMAGE =================

    public void TakeDamage(DamageInfo info)
    {
        if (currentState == State.Dead)
            return;

        if (agent.IsHit)
            return;

        stats.TakeDamage(info.damageAmount);
        StartCoroutine(FlashRed());

        if (stats.IsDead)
        {
            Die();
            return;
        }

        agent.Stop();

        agent.ApplyHit(
            info.hitDirection,
            info.knockbackForce,
            info.hitDuration
        );
    }

    void Die()
    {
        currentState = State.Dead;

        agent.Stop();

        animator.SetBool("is_dead", true);
        KillSummonedEnemies();
        Destroy(gameObject, 3f);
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