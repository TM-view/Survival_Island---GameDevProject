using UnityEngine;
using System;
using TMPro;

public enum StatType { Health, Defence, Speed, Mana, Coruption }

public class UpgradeManager : MonoBehaviour
{
    public PlayerStatsSO playerStats;

    public TMP_Text jtc_amount;
    public int upgradeCost = 30;

    [Header("HP")]
    public float baseHP = 100f;
    public float maxHPLevel = 200f; 
    public float HPperLevel = 10f;

    [Header("Defence")]
    public float baseDef = 0;
    public float maxDefLevel = 10;
    public float DefperLevel = 1;

    [Header("Speed")]
    public float baseSpeed = 5;
    public float maxSpeedLevel = 7;
    public float SpeedperLevel = 0.2f;

    [Header("Max Mana")]
    public float baseMana = 100;
    public float maxManaLevel = 300;
    public float ManaperLevel = 20;

    //[Header("Corruption")]


    public static event Action<StatType> OnStatsChanged;

    void Start()
    {
        JTCUpdate();
    }

    void JTCUpdate()
    {
        jtc_amount.text = playerStats.JTC.ToString();
    }
    void Refund()
    {
        int hpUP = (int)((playerStats.maxHealth - baseHP) / HPperLevel);
        int defUP = (int)((playerStats.baseDefense - baseDef) / DefperLevel);
        int spdUP = Mathf.RoundToInt((playerStats.baseMovementSpeed - baseSpeed) / SpeedperLevel);
        int manaUP = (int)((playerStats.maxMana - baseMana) / ManaperLevel);

        int allUp = hpUP + defUP + spdUP + manaUP;
        Debug.Log(allUp);
        playerStats.JTC += allUp * upgradeCost;
        JTCUpdate();
    }

    bool enoughMoney()
    {
        return playerStats.JTC >= upgradeCost;    
    }

    void Payment()
    {
        playerStats.JTC -= upgradeCost;
        JTCUpdate();
    }

    public void UpgradeHP() 
    {
        if (playerStats.maxHealth < maxHPLevel && enoughMoney()) 
        {
            playerStats.maxHealth += HPperLevel;
            OnStatsChanged?.Invoke(StatType.Health);
            Payment();
        }
    }

    public void UpgradeDef() 
    {
        if (playerStats.baseDefense < maxDefLevel && enoughMoney()) 
        {
            playerStats.baseDefense += DefperLevel;
            OnStatsChanged?.Invoke(StatType.Defence);
            Payment();
        }
    }

    public void UpgradeSpeed() 
    {
        if (playerStats.baseMovementSpeed < maxSpeedLevel && enoughMoney()) 
        {
            playerStats.baseMovementSpeed += SpeedperLevel;
            OnStatsChanged?.Invoke(StatType.Speed); 
            Payment();
        }
    }

    public void UpgradeMana() 
    {
        if (playerStats.maxMana < maxManaLevel && enoughMoney()) 
        {
            playerStats.maxMana += ManaperLevel;
            OnStatsChanged?.Invoke(StatType.Mana);
            Payment();
        }
    }

    public void UpgradeCoruption() 
    {
        return;
    }

    public void Reset()
    {
        if(playerStats == null) return;
        Refund();
        
        playerStats.maxHealth = baseHP;
        playerStats.baseDefense = baseDef;
        playerStats.baseMovementSpeed = baseSpeed;
        playerStats.maxMana = baseMana;
        //playerStats.

        OnStatsChanged?.Invoke(StatType.Health);
        OnStatsChanged?.Invoke(StatType.Defence);
        OnStatsChanged?.Invoke(StatType.Speed);
        OnStatsChanged?.Invoke(StatType.Mana);
        //OnStatsChanged?.Invoke(StatType.Coruption);
    }
}