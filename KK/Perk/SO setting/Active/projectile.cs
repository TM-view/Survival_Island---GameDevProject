using UnityEngine;

public class Projectile : MonoBehaviour 
{
    private float damageValue;
    private GameObject attacker;

    // แก้ไขให้รับ 2 ค่า
    public void SetDamage(float damage, GameObject owner) 
    {
        damageValue = damage;
        attacker = owner;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. อย่าให้ลูกไฟชนตัวเอง
        if (collision.gameObject == attacker) return;
        // 2. อย่าให้ชน Player (กรณีลูกไฟยิงออกจากตัวเรา)
        if (collision.CompareTag("Player")) return;

        IDamageable target = collision.GetComponent<IDamageable>();
        if (target != null)
        {
            // สร้าง DamageInfo เพื่อส่งแรงผลักและข้อมูลคนยิง
            DamageInfo info = new DamageInfo
            {
                damageAmount = damageValue,
                knockbackForce = 5f, 
                hitDuration = 0.1f,
                hitDirection = (collision.transform.position - transform.position).normalized,
                hitType = HitType.magic,
                attacker = attacker
            };

            target.TakeDamage(info);
            Destroy(gameObject);
        }
    }
}