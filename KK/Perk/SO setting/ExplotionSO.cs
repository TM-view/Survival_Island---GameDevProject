using UnityEngine;

[CreateAssetMenu(fileName = "ExplosionPerk", menuName = "Perks/Active/Explosion")]
public class ExplosionPerkSO : ActivePerkSO
{
    [Header("Skill A: Repel Force (Q)")]
    public float skillARadius = 5f;
    public float skillAKnockback = 18f;
    public GameObject skillAEffectPrefab;

    [Header("Skill B: Heavy Explosion (E)")]
    public float skillBRadius = 4f;
    public float skillBKnockback = 12f;
    public GameObject skillBEffectPrefab;

    public override void Execute(GameObject user, Vector2 direction, int skillIndex)
    {
        // เลือกใช้ค่าตาม Index ที่ส่งมาจาก PerkManager
        if (skillIndex == 0)
        {
            // Skill A: ใช้ดาเมจจาก skillADamage (Class แม่)
            PerformExplosion(user, skillADamage, skillARadius, skillAKnockback, skillAEffectPrefab);
        }
        else
        {
            // Skill B: ใช้ดาเมจจาก skillBDamage (Class แม่)
            PerformExplosion(user, skillBDamage, skillBRadius, skillBKnockback, skillBEffectPrefab);
        }
    }

    private void PerformExplosion(GameObject user, float damage, float radius, float force, GameObject effect)
    {
        // 1. แสดงผล Visual Effect
        if (effect != null)
        {
            GameObject effectInstance = Instantiate(effect, user.transform.position, Quaternion.identity);
            effectInstance.transform.localScale = Vector3.one * (radius * 2f);
        }

        // 2. กวาดหา Collider ทั้งหมดในรัศมี
        Collider2D[] targets = Physics2D.OverlapCircleAll(user.transform.position, radius);

        foreach (Collider2D col in targets)
        {
            // --- เงื่อนไขสำคัญ: ไม่สนใจ Player ---
            if (col.CompareTag("Player")) continue;

            // ตรวจสอบว่าเป้าหมายมีระบบรับดาเมจหรือไม่
            if (col.TryGetComponent(out IDamageable damageable))
            {
                // คำนวณทิศทางแรงผลัก (จากจุดระเบิดพุ่งไปที่ศัตรู)
                Vector2 pushDirection = (col.transform.position - user.transform.position).normalized;

                // 3. แพ็กข้อมูลใส่ DamageInfo
                DamageInfo info = new DamageInfo
                {
                    damageAmount = damage,
                    knockbackForce = force,
                    hitDuration = 0.2f, // ระยะเวลาชะงัก
                    hitDirection = pushDirection,
                    hitType = HitType.magic,
                    attacker = user
                };

                // ส่งดาเมจและแรงผลัก
                damageable.TakeDamage(info);
            }
        }
    }
}