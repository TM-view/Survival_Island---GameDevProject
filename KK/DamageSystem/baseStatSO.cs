using UnityEngine;

public abstract class BaseEntityStatsSO : ScriptableObject
{
    [Header("Entity Basics")]
    public string entityName;
    public float maxHealth = 20f;
    public float baseDefense = 3f;
    
    [Range(0f, 1f)] 
    public float knockbackResistance = 0.5f;
}