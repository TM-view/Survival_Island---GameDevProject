using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
[RequireComponent(typeof(TestAttack))]
public class ExplosionHitbox : MonoBehaviour
{
    public float damage = 10f;
    public float knockback = 4f;
    public float hitDuration = 0.2f;

    CircleCollider2D col;
    TestAttack attack;

    void Awake()
    {
        col = GetComponent<CircleCollider2D>();
        attack = GetComponent<TestAttack>();

        col.enabled = false;
    }

    public void Explode(GameObject attacker)
    {
        // setup damage ให้ TestAttack
        attack.SetupAttack(
            damage,
            0f,
            0f,
            knockback,
            hitDuration,
            HitType.melee,
            attacker
        );

        col.enabled = true;

        Invoke(nameof(DisableHitbox), 0.1f);
    }

    void DisableHitbox()
    {
        col.enabled = false;
    }
}