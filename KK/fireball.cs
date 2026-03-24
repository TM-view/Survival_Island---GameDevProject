using UnityEngine;

public class Fireball : MonoBehaviour
{
    private float damage;
    private GameObject attacker;
    public float speed = 12f;
    public float lifetime = 5f; // ทำลายตัวเองถ้าไม่ชนอะไรเลย

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    // ฟังก์ชันนี้จะถูกเรียกจาก PerkManager ทันทีที่ Instantiate
    public void Setup(float dmg, GameObject owner)
    {
        damage = dmg;
        attacker = owner;
    }

    void Update()
    {
        // วิ่งไปทางขวาของตัวเอง (ซึ่งจะหมุนตามทิศที่ยิงจาก PerkManager)
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. ป้องกันลูกไฟชนตัวผู้ยิงเอง
        if (collision.gameObject == attacker) return;

        // 2. เช็คว่าสิ่งที่ชนมี IDamageable หรือไม่
        if (collision.TryGetComponent(out IDamageable target))
        {
            DamageInfo info = new DamageInfo
            {
                damageAmount = damage,
                hitType = HitType.magic,
                attacker = attacker,
                hitDirection = transform.right, // ทิศทางแรงกระแทก
                knockbackForce = 5f,
                hitDuration = 0.1f
            };

            target.TakeDamage(info);
            
            // 3. เมื่อชนศัตรูแล้วให้ลูกไฟหายไป (หรือจะทำ Effect ระเบิดตรงนี้ก็ได้)
            Destroy(gameObject);
        }
        // 4. ถ้าชนกำแพง (Layer Obstacles) ให้หายไป
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Obstacles"))
        {
            Destroy(gameObject);
        }
    }
}