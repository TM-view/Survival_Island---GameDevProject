using UnityEngine;

[CreateAssetMenu(menuName = "World/Biome Data")]
public class BiomeData : ScriptableObject
{
    public int width;
    public int height;

    public int[] biomeArray; // แทน 2D ด้วย 1D
}