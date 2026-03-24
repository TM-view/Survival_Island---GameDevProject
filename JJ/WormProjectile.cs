using UnityEngine;

[RequireComponent(typeof(TestAttack))]
public class WormProjectile : MonoBehaviour
{
    public float speed = 8f;
    public float damage = 10f;
    public float lifeTime = 5f;

    Animator animator;
    Rigidbody2D rb;
    Collider2D col;
    TestAttack attack;
    GameObject attacker;

    bool hasHit = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        attack = GetComponent<TestAttack>();
    }

    public void Initialize(Vector2 direction, float damage, GameObject attacker)
    {
        this.damage = damage;

        Vector2 dir = direction.normalized;
        this.attacker = attacker;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        rb.linearVelocity = dir * speed;

        // ส่งค่า damage ให้ TestAttack
        attack.SetupAttack(
            damage,
            0f,
            0f,
            2f,
            0.1f,
            HitType.melee,
            attacker
        );

        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;

        if (!other.isTrigger)
        {
            Explode();
        }
    }

    void Explode()
    {
        hasHit = true;

        rb.linearVelocity = Vector2.zero;
        col.enabled = false;

        animator.SetTrigger("explod");
    }

    // animation event
    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}