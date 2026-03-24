using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class Health : MonoBehaviour, IDamageable {
    [Header("Settings")]
    public BaseEntityStatsSO stats;

    private float currentHealth;
    private float MaxHealth;
    private float defense;
    public bool isDead = false;

    public bool immortality = false;

    [Header("Events")]
    public UnityEvent<DamageInfo> OnHit; 
    public UnityEvent OnDeath;

    public AudioClip takenSound;
    bool canPlaySound = true;

    void Awake() {
        if (stats != null) 
        {
            Initialize(stats.maxHealth, stats.baseDefense);
        }
    }

    public void Initialize(float maxHP, float def)
    {
        currentHealth = maxHP;
        defense = def;
        isDead = false;
        // Debug.Log($"{gameObject.name} Initialized with HP: {maxHP}, Def: {def}");
    }

    public float GetHealth()
    {
        return currentHealth;
    }

    public void Heal(float healPower)
    {
        currentHealth += healPower;
        currentHealth = Mathf.Min(currentHealth, MaxHealth);
        currentHealth = Mathf.Max(currentHealth, 0f);
    }

    public void TakeDamage(DamageInfo info) {
        if (isDead) return;

        KnockbackReceiver kb = GetComponent<KnockbackReceiver>();
        if (kb != null)
        {
            kb.ApplyKnockback(
                info.hitDirection,
                info.knockbackForce,
                info.hitDuration
            );
        }
        
        if (immortality) return;

        float finalDamage = Mathf.Max(0, info.damageAmount - defense);
        currentHealth -= finalDamage;

        FlashOnHit flash = GetComponent<FlashOnHit>();

        if (gameObject.tag == "Player")
        {
            StartCoroutine(DelayNaturalRecovery());
            if (takenSound != null && canPlaySound)
            {
                StartCoroutine(PlayTakenSound());
                if (flash != null) flash.Flash();
            } 
        }
        else
        {
            if (flash != null) flash.Flash();
        }

        
        if (currentHealth <= 0) {
            currentHealth = 0;
            isDead = true;

            if (gameObject.tag == "Player") ScenePortalManager.Instance.ENDDING(isDead);
            Debug.Log($"{gameObject.name} has died.");
        }
    }

    IEnumerator PlayTakenSound()
    {
        canPlaySound = false;
        AudioManager.Instance.PlaySFX(takenSound);
        yield return new WaitForSeconds(0.5f);
        canPlaySound = true;
    }

    IEnumerator DelayNaturalRecovery()
    {
        PlayerStatsHandler playerStatsHandler = gameObject.GetComponentInChildren<PlayerStatsHandler>();
        playerStatsHandler.canheal = false;
        yield return new WaitForSeconds(playerStatsHandler.timeToHeal);
        playerStatsHandler.canheal = true;
    }

    public void UpdateDefense(float newDef) 
    {
        defense = newDef; // รับค่าที่รวมเกราะแล้วมาจาก PlayerStatsHandler
        // Debug.Log($"{gameObject.name} Defense updated to: {defense}");
    }

    public void UpdateMaxHealth(float newMaxHp)
    {
        MaxHealth = newMaxHp;
    }
}