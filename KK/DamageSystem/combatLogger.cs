using UnityEngine;

public class CombatLogger : MonoBehaviour
{
    public void LogHit(DamageInfo info)
    {
        // เช็คว่าเป็น Resource หรือ Combat Entity ผ่าน Stats
        var health = GetComponent<Health>();
        string entityType = health.stats is ResourceStatsSO ? "Resource" : "Entity";

        Debug.Log($"<color=cyan>[{entityType}]</color> {gameObject.name} took {info.damageAmount} damage of type {info.hitType}");
    }
}