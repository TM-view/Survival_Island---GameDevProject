using UnityEngine;

public class EnterDun : MonoBehaviour
{
    Generate generate;
    void Start()
    {
        generate = GameObject.FindWithTag("Generate").GetComponent<Generate>();
    }
    void OnCollisionEnter2D(Collision2D col)
    {
        if (!col.gameObject.CompareTag("Player")) return;
        if (ScenePortalManager.Instance.portalLocked) return;
        
        
        ScenePortalManager.Instance.EnterDungeon(col.transform.position, generate.GetBiomeType(col.transform.position)); // เพิ่มการเลื่อนขึ้นเล็กน้อยเพื่อไม่ให้ติดพื้น
    }
}
