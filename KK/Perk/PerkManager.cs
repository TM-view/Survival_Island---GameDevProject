using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class PerkManager : MonoBehaviour {
    private PlayerStatsHandler statsHandler;
    private float timerA, timerB;

    void Awake() => statsHandler = GetComponent<PlayerStatsHandler>();
    void Start() => RefreshPerks();

    void Update() 
    {
        if (timerA > 0) timerA -= Time.deltaTime;
        if (timerB > 0) timerB -= Time.deltaTime;
    }

    #region Buff/Debuff zone
    // เพิ่ม Buff/Debuff แบบเจาะจง
    public void AddStatusEffect(BasePerkSO effect) {
        if (effect == null) return;
        RelicDataTracker.InGameStatusEffects.Add(effect);
        RefreshPerks();
    }

    public void RemoveStatusEffectByName(string name)
    {
        int index = RelicDataTracker.InGameStatusEffects.FindIndex(p => p.perkName == name);

        if (index != -1)
        {
            RelicDataTracker.InGameStatusEffects.RemoveAt(index);
            RefreshPerks();
        }
    }

    //อันนี้แถมเผื่อใครจะใช้ บัพแบบมีเวลา
    public void AddTimedBuff(BasePerkSO buff, float duration) {
        StartCoroutine(BuffRoutine(buff, duration));
    }

    private IEnumerator BuffRoutine(BasePerkSO buff, float duration) {
        AddStatusEffect(buff);
        yield return new WaitForSeconds(duration);
        RemoveStatusEffectByName(buff.perkName);
    }

    // ฟังก์ชันสำหรับล้าง Debuff ทั้งหมดในตัว
    public void ClearAllDebuffs() 
    {
        // ตรวจสอบใน List และลบเฉพาะตัวที่ category เป็น Debuff
        // ใช้คำสั่ง RemoveAll พร้อมเงื่อนไข (Lambda Expression)
        int removedCount = RelicDataTracker.InGameStatusEffects.RemoveAll(p => 
            p is PassivePerkSO passive && passive.category == PerkCategory.Debuff);

        if (removedCount > 0) {
            Debug.Log($"<color=green>[Cleanse]</color> ล้างสถานะผิดปกติออกไป {removedCount} รายการ");
            RefreshPerks(); // สำคัญมาก! ต้องสั่งคำนวณสเตตัสใหม่ทันที
        }
    }

    public void ClearAllBuffs() 
    {
        RelicDataTracker.InGameStatusEffects.RemoveAll(p => 
            p is PassivePerkSO passive && passive.category == PerkCategory.Buff);
        
        RefreshPerks();
    }
    #endregion

    #region stat calculation
    public void RefreshPerks() {
        if (statsHandler != null) statsHandler.RefreshAllStats();
        if (RelicUIManager.Instance != null) RelicUIManager.Instance.RefreshUI();
    }

    public void GetTotalStat(out float hp, out float def, out float mana, out float speed) {
        hp = def = mana = speed = 0;
        foreach (var perk in RelicDataTracker.StarterPerks) 
        {
            ApplyStat(perk, ref hp, ref def, ref mana, ref speed);
        }

        foreach (var effect in RelicDataTracker.InGameStatusEffects) {
            ApplyStat(effect, ref hp, ref def, ref mana, ref speed);
        }
    }

    private void ApplyStat(BasePerkSO perk, ref float h, ref float d, ref float m, ref float s) {
        if (perk is PassivePerkSO p) {
            h += p.bonusMaxHP;
            d += p.bonusDefense;
            m += p.bonusMaxMana;
            s += p.bonusMovementSpeed;
        }
    }
    #endregion

    #region active skill
    public void TryUseActive(int index) 
    {
        // 1. Safety Check
        if (RelicDataTracker.StarterPerks == null || RelicDataTracker.StarterPerks.Length == 0) return;

        // ดึง Perk แรกมาใช้งานเป็น Active Perk
        ActivePerkSO active = RelicDataTracker.StarterPerks[0] as ActivePerkSO;
        if (active == null) return;

        // 2. เช็ค statsHandler (ใช้ PlayerStatsHandler ตามที่ประกาศไว้ข้างบน)
        if (statsHandler == null) statsHandler = GetComponent<PlayerStatsHandler>();

        if (index == 0) // สกิล A (Q)
        {
            if (timerA > 0) {
                Debug.Log($"<color=yellow>Skill A Cooldown: {timerA:F1}s</color>");
                return;
            }

            if (statsHandler.currentMana < active.skillAManaCost) {
                Debug.Log("<color=cyan>Mana ไม่พอ (Skill A)</color>");
                return;
            }

            ExecuteSkill(active, 0);
            timerA = active.skillACooldown;
            statsHandler.ManaUpdate(-active.skillAManaCost);
        }
        else if (index == 1) // สกิล B (E)
        {
            if (timerB > 0) {
                Debug.Log($"<color=yellow>Skill B Cooldown: {timerB:F1}s</color>");
                return;
            }

            if (statsHandler.currentMana < active.skillBManaCost) {
                Debug.Log("<color=cyan>Mana ไม่พอ (Skill B)</color>");
                return;
            }

            ExecuteSkill(active, 1);
            timerB = active.skillBCooldown;
            statsHandler.ManaUpdate(-active.skillBManaCost);
        }
    }

    private void ExecuteSkill(ActivePerkSO active, int index)
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, 10f));
        mouseWorldPos.z = 0;

        Vector2 aimDir = ((Vector2)mouseWorldPos - (Vector2)transform.position).normalized;
        active.Execute(gameObject, aimDir, index);
    }
    #endregion
}