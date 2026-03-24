using UnityEngine;

[CreateAssetMenu(fileName = "ResourceSO", menuName = "Resource/ResourceSO")]
public class ResourceSO : ScriptableObject
{
    public ItemObject[] itemObjectsCanDrop;
    public int[] minItemAmount;
    public int[] maxItemAmount;
    public float[] rateDrop;
}
