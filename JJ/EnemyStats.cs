using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    [Header("Health")]
    public float maxHP = 50f;
    public float currentHP;

    [Header("Stamina")]
    public float maxStamina = 5f;
    public float currentStamina;

    public AudioClip takenSound;

    void Awake()
    {
        currentHP = maxHP;
        currentStamina = maxStamina;
    }

    public bool IsDead => currentHP <= 0;

    public void TakeDamage(float damage)
    {
        if (IsDead) return;

        if (takenSound != null && damage > 0) AudioManager.Instance.PlaySFX(takenSound);
        
        currentHP -= damage;
        currentHP = Mathf.Max(currentHP, 0);

        if (IsDead)
        {
            OnDeath();
        }
    }

    void OnDeath()
    {
        ResourceInteract resource = GetComponent<ResourceInteract>();

        if (resource != null)
        {
            resource.WhatDrop();
        }
    }

    public bool UseStamina(float amount)
    {
        if (currentStamina < amount)
            return false;

        currentStamina -= amount;
        return true;
    }

    public void RecoverStamina(float amount)
    {
        currentStamina = Mathf.Clamp(currentStamina + amount, 0, maxStamina);
    }
}