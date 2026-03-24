using UnityEngine;

public class UpgradeBarUI : MonoBehaviour 
{
    public StatType myStatType; 
    public GameObject[] segments;
    public PlayerStatsSO stats;
    public UpgradeManager mgr;

    void OnEnable() 
    {
        UpgradeManager.OnStatsChanged += HandleStatUpdate;
        RefreshBar(); 
    }

    void OnDisable() => UpgradeManager.OnStatsChanged -= HandleStatUpdate;

    void HandleStatUpdate(StatType type)
    {
        if (type == myStatType)
        {
            RefreshBar();
            Debug.Log(myStatType + " Bar Updated!");
        }
    }

    void RefreshBar() 
    {
        float currentValue = 0;
        float baseValue = 0;
        float stepValue = 1;

        switch (myStatType)
        {
            case StatType.Health:
                currentValue = stats.maxHealth;
                baseValue = mgr.baseHP;
                stepValue = mgr.HPperLevel;
                break;

            case StatType.Defence:
                currentValue = stats.baseDefense;
                baseValue = mgr.baseDef;
                stepValue = mgr.DefperLevel;
                break;
            
            case StatType.Speed:
                currentValue = stats.baseMovementSpeed;
                baseValue = mgr.baseSpeed;
                stepValue = mgr.SpeedperLevel;
                break;

            case StatType.Mana:
                currentValue = stats.maxMana;
                baseValue = mgr.baseMana;
                stepValue = mgr.ManaperLevel;
                break; 

            case StatType.Coruption:
                break; 
        }

        // คำนวณจำนวนขีด
        int segmentsToFill = Mathf.RoundToInt((currentValue - baseValue) / stepValue);

        for (int i = 0; i < segments.Length; i++) 
        {
            segments[i].SetActive(i < segmentsToFill);
        }
    }
}