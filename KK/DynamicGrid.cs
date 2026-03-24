using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class DynamicGrid : MonoBehaviour
{
    public int columns = 10;
    public float spacing = 5f;

    void Update()
    {
        GridLayoutGroup grid = GetComponent<GridLayoutGroup>();
        RectTransform rect = GetComponent<RectTransform>();
        
        // คำนวณความกว้างที่ใช้ได้ (หักลบ Spacing และ Padding ออก)
        float width = rect.rect.width - (grid.padding.left + grid.padding.right);
        float totalSpacing = spacing * (columns - 1);
        float cellSize = (width - totalSpacing) / columns;

        grid.cellSize = new Vector2(cellSize, cellSize);
        grid.spacing = new Vector2(spacing, spacing);
    }
}