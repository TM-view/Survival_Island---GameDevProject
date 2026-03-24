using UnityEngine;

public class MinimapSync : MonoBehaviour
{
    public RectTransform[] locationPosIcons;
    public Vector3[] prevPos; 
    float width = 250f; //mapWidth / 2 = 500 / 2 => 250
    float scale = 0.7f; //วัดแล้วได้แบบนี้ || (minimap(canvas) width / 4 / mapWidth) => 0.7

    void Start()
    {
        prevPos = new Vector3[locationPosIcons.Length];
        width = GameObject.FindWithTag("Generate").GetComponent<Generate>().width / 2;
        scale = GetComponent<RectTransform>().sizeDelta.x / 4 / width;
    }

    void OnRectTransformDimensionsChange()
    {
        Vector2 canvasSize = GetComponent<RectTransform>().sizeDelta;
        scale = canvasSize.x / 4 / width;
        
        if (canvasSize != new Vector2(700, 700))
        {
            for (int i = 0; i < locationPosIcons.Length; i++)
            {
                locationPosIcons[i].sizeDelta = new Vector2(40, 40);
                UpdatePosInMinimap(i, prevPos[i]);
            }
        }
        else
        {
            for (int i = 0; i < locationPosIcons.Length; i++)
            {
                locationPosIcons[i].sizeDelta = new Vector2(20, 20);
                UpdatePosInMinimap(i, prevPos[i]);
            }
        }
    }

    public void UpdatePosInMinimap(int index, Vector3 pos)
    {
        if (index >= locationPosIcons.Length)
        {
            Debug.LogError("Minimap index overflow: " + index + " / " + locationPosIcons.Length);
            return;
        }

        Vector2 newPos = new Vector2((pos.x - width) * scale, (pos.y - width) * scale);
        locationPosIcons[index].anchoredPosition = newPos;
        prevPos[index] = pos;
    }

    void playerUpdatePos()
    {
        Vector3 playerPos = GameObject.FindWithTag("Player").transform.position;
        UpdatePosInMinimap(0, playerPos);
    }

    void Update()
    {
        playerUpdatePos();
    }
}
