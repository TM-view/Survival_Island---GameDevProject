using UnityEngine;
using UnityEngine.Tilemaps;

public class playerInWater : MonoBehaviour
{
    public Transform playerPos;
    public PlayerMovement playerMovement;
    public TileBase[] AboutWaterTile;

    public bool inWater = false;
    Generate generate;
    void Start()
    {
        generate = gameObject.GetComponentInParent<Generate>();
        transform.GetChild(1).gameObject.SetActive(false);
    }
    void Update()
    {
        if (generate.GetTileSprite((int)playerPos.position.x, (int)playerPos.position.y, AboutWaterTile))
        {
            transform.GetChild(1).gameObject.SetActive(true);
            inWater = true;
        }
        else
        {
            transform.GetChild(1).gameObject.SetActive(false);
            inWater = false;
        } 
    }
}
