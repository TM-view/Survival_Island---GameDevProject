using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CorruptionManager : MonoBehaviour
{
    [Header("Perk Database")]
    [SerializeField] private List<PassivePerkSO> allAvailablePerks;

    [SerializeField] private PerkManager perkManager;


    public void AddRandomCorruption()
    {
        Debug.Log("add debuff");
        List<PassivePerkSO> potentialDebuffs = allAvailablePerks
        .Where(p => p.category == PerkCategory.Debuff)
        .ToList();

        Debug.Log(potentialDebuffs.Count);
        if (potentialDebuffs.Count > 0)
        {
            int randomIndex = UnityEngine.Random.Range(0, potentialDebuffs.Count);
            PassivePerkSO selectedDebuff = potentialDebuffs[randomIndex];
            // 2. ส่งไปให้ PerkManager เก็บ (มันจะสั่ง RefreshAllStats ให้เอง)
            Debug.Log("random perk :", selectedDebuff);
            if (perkManager != null)
            {
                perkManager.AddStatusEffect(selectedDebuff);
                Debug.Log($"<color=#FF00FF>[CORRUPTION]</color> สุ่มได้รับ {selectedDebuff.perkName} และเก็บเข้า PerkManager แล้ว");
            }
        }
        else
        {
            Debug.Log("ไม่มี Debuff ใหม่เหลือให้สุ่มแล้ว!");
        }
    }

    // ฟังก์ชันล้างค่าสำหรับ CorruptionManager (เรียกผ่าน StatHandler)
    public void ClearAllDebuffs()
    {
        if (perkManager != null)
        {
            perkManager.ClearAllDebuffs();
        }
    }
}