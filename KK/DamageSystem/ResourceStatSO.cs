using UnityEngine;

[CreateAssetMenu(fileName = "NewResourceStats", menuName = "Stats/ResourceStats")]
public class ResourceStatsSO : BaseEntityStatsSO
{
    [Header("Resource Specific")]
    public HitType effectiveTool; // เช่น Chop สำหรับต้นไม้, Pick สำหรับแร่
}