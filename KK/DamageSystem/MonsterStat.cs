using UnityEngine;

// บรรทัดนี้จะทำให้คุณคลิกขวาใน Unity แล้วสร้างไฟล์มอนสเตอร์ได้
[CreateAssetMenu(fileName = "NewMonsterStats", menuName = "Stats/MonsterStats")]
public class MonsterStatsSO : CombatEntityStatsSO
{
    [Header("Monster Behavior")]
    public float detectRange = 5f;        // ระยะการมองเห็น
    public float attackRange = 1.5f;     // ระยะการโจมตี
    public float experienceDrop = 20f;   // EXP ที่ดรอปเมื่อตาย
}