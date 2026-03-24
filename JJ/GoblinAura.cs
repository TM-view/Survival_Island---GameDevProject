using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class GoblinAura : MonoBehaviour
{
    public GoblinEnemy parentGoblin;
    public float auraCorruption = 2f;
    float timer;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        timer = 0f;

        if (parentGoblin != null)
            parentGoblin.OnPlayerEnterAura(other.transform);
    }
    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        timer -= Time.deltaTime;

        if (timer > 0)
            return;

        timer = parentGoblin.auraTickRate;

        IDamageable dmg = other.GetComponent<IDamageable>();
        PlayerStatsHandler stats = other.GetComponent<PlayerStatsHandler>();

        if (stats == null)
            return;

        // ทุกตัวทำ corruption
        stats.AddCorruption(auraCorruption);

        // ถ้าเป็น boss → ทำ damage ด้วย
        if (parentGoblin.powerCreep && dmg != null)
        {
            DamageInfo info = new DamageInfo();

            info.damageAmount = parentGoblin.auraDamage;
            info.pickaxeDamage = 0f;
            info.axeDamage = 0f;

            info.knockbackForce = 0f;
            info.hitDuration = 0f;

            info.hitType = HitType.magic;
            info.attacker = parentGoblin.gameObject;

            Vector2 dir =
                (other.transform.position - parentGoblin.transform.position).normalized;

            info.hitDirection = dir;

            dmg.TakeDamage(info);

            Debug.Log("Player takes " + info.damageAmount + " damage from Goblin Aura!");
        }
    }

}