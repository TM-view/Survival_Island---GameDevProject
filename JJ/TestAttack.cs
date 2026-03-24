using UnityEngine;

public class TestAttack : MonoBehaviour
{
    public float damage;
    public float pickaxeDamage;
    public float axeDamage;
    public float knockbackForce;
    public float hitDuration;
    HitType hitType;

    public GameObject attacker;

    public void SetupAttack(
        float damage,
        float pickaxeDamage,
        float axeDamage,
        float knockbackForce,
        float hitDuration,
        HitType hitType,
        GameObject attacker)
    {
        this.damage = damage;
        this.pickaxeDamage = pickaxeDamage;
        this.axeDamage = axeDamage;
        this.knockbackForce = knockbackForce;
        this.hitDuration = hitDuration;
        this.hitType = hitType;
        this.attacker = attacker;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        HandleHit(other.transform);
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        HandleHit(other.transform);
    }

    void HandleHit(Transform other)
    {
        if (attacker == null)
            return;

        if (other.root == attacker.transform)
            return;

        if (!other.CompareTag("Hurtbox"))
            return;

        IDamageable damageable =
            other.GetComponentInParent<IDamageable>();

        if (damageable == null)
            return;

        if (attacker.name == "Hold" 
            && other.GetComponent<EnemyAgent>() != null 
            && attacker.GetComponent<ItemHolder>().currentItemHold is WeaponSO weapon)
        {
            if (weapon.weaponType == WeaponType.Sword) attacker.transform.parent.GetComponent<PlayerStatsHandler>().ManaUpdate(weapon.weaponPower / 10f);
        }

        DamageInfo info = new DamageInfo();

        info.damageAmount = damage;
        info.pickaxeDamage = pickaxeDamage;
        info.axeDamage = axeDamage;
        info.knockbackForce = knockbackForce;
        info.hitDuration = hitDuration;

        info.hitDirection =
            (other.position - attacker.transform.position).normalized;

        info.hitType = hitType;
        info.attacker = attacker;

        damageable.TakeDamage(info);
    }
}