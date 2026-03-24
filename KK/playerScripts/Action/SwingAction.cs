using UnityEngine;

[CreateAssetMenu(fileName = "New Swing Action", menuName = "Items/Actions/Swing")]
public class SwingAction : ItemAction
{
    [Header("Weapon Base Stats")]
    public float weaponDamage = 10f;
    public float knockbackForce = 1f;
    public float range = 1f;
    public HitType hitType = HitType.melee;
    public LayerMask targetLayer; // กำหนดเลเยอร์ที่สามารถถูกตีได้

    [Header("Scaling")]
    [Tooltip("Strength จะบวกดาเมจเพิ่มกี่ % (1.0 = 100%)")]
    public float strengthScaling = 1.0f;   // เช่น ขวานใหญ่สเกลเยอะ ดาบสั้นสเกลน้อย

    public override void Execute(ItemHolder holder, Vector3 targetPos)
    {
        holder.PlaySwingAnimation();

        // 1. ดึงค่า Stats จากตัวผู้เล่น (สมมติว่า Player มี PlayerStatsHandler เก็บ SO ไว้)
        // var pStats = holder.GetComponentInParent<PlayerStatsHandler>()?.baseStats;

        // // 2. คำนวณดาเมจและแรงกระแทกสุทธิ
        // float playerStrength = (pStats != null) ? pStats.baseStrength : 0;
        // float finalDamage = weaponDamage + (playerStrength * strengthScaling);

        // float playerBonusKB = (pStats != null) ? pStats.bonusKnockback : 0;
        // float finalKnockback = knockbackForce + playerBonusKB;

        // Collider2D[] hits = Physics2D.OverlapCircleAll(holder.transform.position, range, targetLayer);

        // foreach (var hit in hits)
        // {
        //     // ป้องกันฟันโดนตัวเอง
        //     if (hit.gameObject == holder.gameObject) continue;

        //     // 4. ส่งข้อมูลผ่าน Interface IDamageable
        //     if (hit.TryGetComponent<IDamageable>(out var target))
        //     {
        //         // คำนวณทิศทางจากตัวผู้เล่นไปยังเป้าหมาย
        //         Vector2 dir = (hit.transform.position - holder.transform.position).normalized;

                // สร้าง "จดหมายดาเมจ"
                // DamageInfo info = new DamageInfo
                // {
                //     damageAmount = finalDamage,
                //     knockbackForce = finalKnockback,
                //     hitDirection = dir,
                //     hitType = hitType,
                //     attacker = holder.gameObject
                // };

                // target.TakeDamage(info);
                // Debug.Log($"ตีโดน: {hit.name} | ดาเมจสุทธิ: {finalDamage} | แรงกระแทก: {finalKnockback}");
        //     }
        // }
    }
}