using UnityEngine;

[CreateAssetMenu(fileName = "FireballSO", menuName = "Perks/Active/Fireball")]
public class FireBallSO : ActivePerkSO 
{
    [Header("Fireball Prefabs")]
    public GameObject smallFireballPrefab; 
    public float projectileSpeed = 10f;

    [Header("Shotgun Settings (Skill 1)")]
    public float shotgunSpawnScale = 0.5f;
    [Tooltip("ช่วงมุมขั้นต่ำและสูงสุดที่จะสุ่ม (เช่น -15, 15 องศา)")]
    public Vector2 shotgunSpreadRange = new Vector2(-15f, 15f);

    [Header("Big Ball Settings (Skill 2)")]
    public float bigBallSpawnScale = 2.5f;
    public Vector2 bigBallVariance = new Vector2(-2f, 2f); 

    public override void Execute(GameObject user, Vector2 direction, int skillIndex) 
    {
        if (skillIndex == 0) 
        {
            // ยิง 5 ลูก (Shotgun)
            for (int i = 0; i < 5; i++)
            {
                SpawnFireball(user, direction, shotgunSpawnScale, skillADamage, shotgunSpreadRange);
            }
            Debug.Log("<color=orange>ใช้สกิล: คาถาเพลิงนกฟินิกส์</color>");
        } 
        else 
        {
            SpawnFireball(user, direction, bigBallSpawnScale, skillBDamage, bigBallVariance);
            Debug.Log("<color=red>ใช้สกิล: คาถาเพลิงลูกบอลยักษ์</color>");
        }
    }

    private void SpawnFireball(GameObject user, Vector2 direction, float scale, float damage, Vector2 angleRange)
    {
        if (smallFireballPrefab == null) return;

        GameObject projectile = Instantiate(smallFireballPrefab, user.transform.position, Quaternion.identity);
        projectile.transform.localScale = Vector3.one * scale;

        // คำนวณมุม
        float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        float randomOffset = Random.Range(angleRange.x, angleRange.y);
        float finalAngle = baseAngle + randomOffset;

        Quaternion rotation = Quaternion.AngleAxis(finalAngle, Vector3.forward);
        projectile.transform.rotation = rotation;

        // ส่วนความเร็ว
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            Vector2 finalDirection = rotation * Vector2.right;
            rb.linearVelocity = finalDirection * projectileSpeed;
        }

        // --- จุดที่ต้องแก้: ส่ง user เข้าไปด้วย ---
        if (projectile.TryGetComponent(out Projectile projScript))
        {
            // ปรับให้ส่งทั้งความแรง และ "ใครเป็นคนยิง" (user)
            projScript.SetDamage(damage, user); 
        }
    }
}