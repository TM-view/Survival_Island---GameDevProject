using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class PlayerStatsHandler : MonoBehaviour
{
    float timer;

    [Header("Data Source")]
    public PlayerStatsSO baseStats; // นี่คือคลังข้อมูล
    private GameObject StatusUI;
    private Health healthComp;
    private PlayerMovement moveComp;

    [Header("Coruption System")]
    [SerializeField] private CorruptionManager corruptionManager;
    public float currentCorruption = 0;
    public float maxCorruption = 100f;
    public int corruptionFullCount = 0;
    public int max_corruptionFullCount = 5;
    public Action<float, float> OnCorruptionChanged;
    public Action<int> OnCorruptionLevelChanged;

    public float curHP;
    public float timeToHeal = 20f;
    public bool canheal = true;

    Image HealthBar;
    Image ManaBar;
    Image HungerBar;

    Text healthText;
    Text manaText;
    Text armorText;
    Text movementText;

    Image curCorruptionUI;
    Image prevCorruptionUI;

    [Header("Current Survival Stats")]
    public float currentMana;
    public float currentHunger;

    public float NewMaxHealth;
    public float NewMaxMana;
    public float NewMaxArmor;
    public float NewMaxMovementSpeed;

    [Header("Night Corruption")]
    [SerializeField] private float nightCorruptionPerSecond = 2f;
    [SerializeField] private float nightCorruptionInterval = 1f;

    Color[] corruptionColor = {Color.green, Color.yellow, Color.orange, Color.red, Color.purple, Color.black, Color.black};

    private Coroutine nightCorruptionRoutine;

    void Awake()
    {
        // ส่งค่า MaxHealth ให้ Health Component ที่อยู่บนตัวเดียวกัน
        StatusUI = GameObject.FindWithTag("StatusUI");
        healthComp = GetComponent<Health>();
        moveComp = GetComponent<PlayerMovement>();
        HealthBar = StatusUI.transform.Find("HealthBar").GetComponent<Image>();
        ManaBar = StatusUI.transform.Find("ManaBar").GetComponent<Image>();
        HungerBar = StatusUI.transform.Find("HungerBar").GetComponent<Image>();

        GameObject statusPanel = GameObject.FindWithTag("StatusPanel");
        healthText = statusPanel.transform.Find("Health").transform.GetChild(0).GetComponent<Text>();
        manaText = statusPanel.transform.Find("Mana").transform.GetChild(0).GetComponent<Text>();
        armorText = statusPanel.transform.Find("Armor").transform.GetChild(0).GetComponent<Text>();
        movementText = statusPanel.transform.Find("Movement").transform.GetChild(0).GetComponent<Text>();

        curCorruptionUI = StatusUI.transform.GetChild(0).GetChild(0).GetComponent<Image>();
        prevCorruptionUI = StatusUI.transform.GetChild(0).GetComponent<Image>();
        
        curCorruptionUI.color = corruptionColor[0];
        prevCorruptionUI.color = corruptionColor[1];

        RefreshAllStats();
        if (healthComp != null && baseStats != null)
        {
            healthComp.Initialize(NewMaxHealth, NewMaxArmor);
        }

        if (baseStats != null)
        {
            currentMana = NewMaxMana;
            currentHunger = baseStats.maxHunger;
        }

        nightCorruptionRoutine = StartCoroutine(NightCorruptionTick());
    }

    void Start()
    {
        curCorruptionUI.color = corruptionColor[0];
        prevCorruptionUI.color = corruptionColor[1];
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 1f)
        {
            timer = 0f;
            // ดึงค่ามาโชว์เฉยๆ
            
            if (currentHunger >= baseStats.maxHunger * 0.5f && canheal && curHP <= NewMaxHealth * 0.6f && curHP > 0) 
                UpdateStat("health", baseStats.baseHealthRecoveryRate); 
            if (currentHunger <= baseStats.maxHunger * 0.3f)
                moveComp.SetBaseSpeed(3);
            else
                moveComp.SetBaseSpeed(NewMaxMovementSpeed);
            if (currentHunger == 0)
                UpdateStat("health", -0.1f);

            UpdateStat("hunger", -baseStats.baseHungerDecreaseRate);
        }
        curHP = healthComp.GetHealth();
        UpdateStatUI();
    }

    void OnDestroy()
    {
        if (nightCorruptionRoutine != null)
            StopCoroutine(nightCorruptionRoutine);
    }

    private IEnumerator NightCorruptionTick()
    {
        while (true)
        {
            yield return new WaitForSeconds(nightCorruptionInterval);

            AddNightCorruption();
        }
    }

    private void AddNightCorruption()
    {
        if (ScenePortalManager.Instance == null)
            return;

        if (ScenePortalManager.Instance.IsNight() && ScenePortalManager.Instance.CurrentyInDun() == false)
        {
            Debug.Log("It's night time! Adding Corruption over time.");
            AddCorruption(nightCorruptionPerSecond);
        }
    }

    void UpdateStatUI()
    {
        if (curHP < 1) ScenePortalManager.Instance.ENDDING(true);
        
        HealthBar.fillAmount = curHP / NewMaxHealth;
        ManaBar.fillAmount = currentMana / NewMaxMana;
        HungerBar.fillAmount = currentHunger / baseStats.maxHunger;
     
        healthText.text = $"{NewMaxHealth}";
        manaText.text = $"{NewMaxMana}";
        armorText.text = $"{NewMaxArmor}";
        movementText.text = $"{NewMaxMovementSpeed}";

        float corruptionAmount = 1f - currentCorruption / maxCorruption;
        prevCorruptionUI.color = corruptionColor[corruptionFullCount + 1];
        curCorruptionUI.color = corruptionColor[corruptionFullCount];
        curCorruptionUI.fillAmount = corruptionAmount;
    }

    public void UpdateStat(string statType, float amount)
    {
        switch (statType)
        {
            case "health": healthComp.Heal(amount); break;
            case "mana": ManaUpdate(amount); break;
            case "hunger": HungerUpdate(amount); break;
        }
    }
    private void OnEnable()
    {
        if (EquipmentManager.Instance != null)
        {
            EquipmentManager.Instance.OnEquipmentUpdated += HandleEquipmentUpdated;
        }
    }

    private void OnDisable()
    {
        if (EquipmentManager.Instance != null)
        {
            EquipmentManager.Instance.OnEquipmentUpdated -= HandleEquipmentUpdated;
        }
    }

    private void HandleEquipmentUpdated(ArmorType type, InventorySlot slot)
    {
        RefreshAllStats();
    }

    public void RefreshAllStats()
    {
        if (baseStats == null || healthComp == null) return;

        // 1. ดึงข้อมูลโบนัสจากเกราะและเครื่องประดับ
        float gearDef = EquipmentManager.Instance.GetTotalEquipmentDefense();
        AccessoryObject acc = EquipmentManager.Instance.GetEquippedAccessory();

        // 2. คำนวณค่าโบนัสจาก Accessory (ถ้ามี)
        float accDef = (acc != null) ? acc.bonusDefense : 0;
        float accMana = (acc != null) ? acc.bonusMaxMana : 0;
        float accSpeed = (acc != null) ? acc.bonusMovementSpeed : 0;

        //--Perk--
        GetComponent<PerkManager>().GetTotalStat(out float pHP, out float pDef, out float pMana, out float pSpeed);

        float finalDefense = baseStats.baseDefense + gearDef + accDef + pDef;
        healthComp.UpdateDefense(finalDefense);
        
        float finalBonusSpeed = 0f;
        if (moveComp != null && baseStats != null)
        {
            moveComp.SetBaseSpeed(baseStats.baseMovementSpeed);
            finalBonusSpeed = accSpeed + pSpeed;
            moveComp.UpdateBonusSpeed(finalBonusSpeed); // ส่งค่า Speed ไปยัง PlayerMovement
        }

        NewMaxHealth = baseStats.maxHealth + pHP;
        healthComp.UpdateMaxHealth(NewMaxHealth);

        NewMaxMana = baseStats.maxMana + accMana + pMana;
        NewMaxArmor = finalDefense;
        Debug.Log(NewMaxArmor);
        NewMaxMovementSpeed = baseStats.baseMovementSpeed + finalBonusSpeed;
        NewMaxMovementSpeed = Mathf.Max(NewMaxMovementSpeed, 0.5f);
    }

    public void ManaUpdate(float amount)
    {
        currentMana += amount;
        currentMana = Mathf.Min(currentMana, NewMaxMana);
        currentMana = Mathf.Max(currentMana, 0f);
    }

    public void HungerUpdate(float amount)
    {
        currentHunger += amount;
        currentHunger = Mathf.Min(currentHunger, baseStats.maxHunger);
        currentHunger = Mathf.Max(currentHunger, 0f);
    }

    public void AddCorruption(float amount)
    {
        if (baseStats == null) return;

        // สูตร: ค่าที่ได้รับมา * อัตราการคอร์รัปชันของตัวละคร (Corruption Rate)
        // เช่น ถ้า Rate = 1.5 แล้วได้รับมา 10 จะเพิ่มจริง 15
        float finalAmount = amount * baseStats.corruptionRate;
        
        currentCorruption += finalAmount;
        Debug.Log($"Adding Corruption: {finalAmount} (Base: {amount}, Rate: {baseStats.corruptionRate}) | Total Before Check: {currentCorruption}");
        if (currentCorruption >= maxCorruption)
        {
            Debug.Log($"Corruption threshold reached! Current: {currentCorruption}, Threshold: {maxCorruption}");
            currentCorruption = 0; // Reset
            corruptionFullCount++;
            Debug.Log($"have manager : {corruptionManager != null}");
            if (corruptionManager != null)
            {
                corruptionManager.AddRandomCorruption();
            }
            OnCorruptionLevelChanged?.Invoke(corruptionFullCount);
        }
        if (corruptionFullCount >= max_corruptionFullCount)
        {
            healthComp.TakeDamage(new DamageInfo { damageAmount = healthComp.GetHealth(), hitDirection = Vector3.zero, knockbackForce = 0, hitDuration = 0 });
        }
        OnCorruptionChanged?.Invoke(currentCorruption, maxCorruption);
        Debug.Log($"Corruption Added: {finalAmount} (Rate: {baseStats.corruptionRate}) | Total: {currentCorruption}");
    }

    public void ResetCorruptionSystem()
    {
        // 1. รีเซ็ตตัวเลขใน StatHandler
        currentCorruption = 0;
        corruptionFullCount = 0;

        // 2. สั่งให้ Manager ล้างรายการ Debuff ออกให้หมด
        if (corruptionManager != null)
        {
            corruptionManager.ClearAllDebuffs();
        }

        // 3. แจ้งเตือน UI
        OnCorruptionChanged?.Invoke(currentCorruption, maxCorruption);
        OnCorruptionLevelChanged?.Invoke(corruptionFullCount);

        // 4. คำนวณ Stat ใหม่ (เพื่อให้ค่าที่โดนหักไปกลับมาเป็นปกติ)
        RefreshAllStats();
        
        Debug.Log("<color=green>ระบบ Corruption ถูกรีเซ็ตใหม่ทั้งหมดแล้ว</color>");
    }
}