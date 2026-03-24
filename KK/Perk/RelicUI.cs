using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class RelicUIManager : MonoBehaviour {
    public static RelicUIManager Instance;
    public AudioClip clickSound;
    public Transform perkGridParent;
    public GameObject perkButtonPrefab;
    public Image[] slotImages;
    public Sprite emptySlotSprite;

    public List<BasePerkSO> allAvailablePerks;

    void Awake()
    {
        Instance = this;
    }

    void Start() {
        SpawnPerkGrid();
        RefreshUI();
    }

    void SpawnPerkGrid() 
    {
        foreach (Transform child in perkGridParent) Destroy(child.gameObject);

        foreach (var perk in allAvailablePerks) {
            GameObject btnObj = Instantiate(perkButtonPrefab, perkGridParent);
            if (btnObj.TryGetComponent(out PerkDisplayItem displayItem)) {
                displayItem.SetData(perk);
            }

            Button btn = btnObj.GetComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => SelectPerk(perk));
        }
    }

    public void SelectPerk(BasePerkSO perk) {
        // เช็คซ้ำใน StarterPerks
        foreach (var p in RelicDataTracker.StarterPerks) {
            if (p != null && p.perkName == perk.perkName) return;
        }

        if (perk is ActivePerkSO) RelicDataTracker.SetStarterPerk(0, perk);
        else {
            if (RelicDataTracker.StarterPerks[1] == null) RelicDataTracker.SetStarterPerk(1, perk);
            else if (RelicDataTracker.StarterPerks[2] == null) RelicDataTracker.SetStarterPerk(2, perk);
        }
        RefreshUI();
        AudioManager.Instance.PlaySFX(clickSound);
    }

    public void UnselectPerk(int index) 
    {
        // 1. ลบข้อมูลออกจาก Tracker (ช่องถาวร)
        RelicDataTracker.SetStarterPerk(index, null);
        
        // 2. ถ้ามี PerkManager ในฉาก (เช่น เปิดหน้าจอนี้ระหว่างเล่น) ให้สั่ง Refresh Stat ด้วย
        PerkManager perkMgr = Object.FindFirstObjectByType<PerkManager>();
        if (perkMgr != null) {
            perkMgr.RefreshPerks();
        }

        Debug.Log($"Unselected slot index: {index}");
        
        // 3. วาด UI ใหม่
        RefreshUI();
    }

    

    public void RefreshUI() 
    {
        for (int i = 0; i < slotImages.Length; i++) {
            BasePerkSO perk = RelicDataTracker.StarterPerks[i];
            if (perk != null) {
                slotImages[i].sprite = perk.perkIcon;
                slotImages[i].color = Color.white;
            } else {
                slotImages[i].sprite = emptySlotSprite;
                slotImages[i].color = new Color(1, 1, 1, 0.5f);
            }
        }
    }

}