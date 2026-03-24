using UnityEngine;

public class CameraSettingSync : MonoBehaviour
{
    public GameSettingsSO settings;
    private Camera cam;

    void Awake() 
    {
        cam = GetComponent<Camera>();
    }

    void OnEnable() // ทำงานทุกครั้งที่ Player Prefab ถูกสร้างขึ้นมาในซีน
    {
        ApplyCameraSize();
    }

    // สร้างฟังก์ชันแยกไว้เพื่อให้เรียกใช้ซ้ำได้ง่าย
    public void ApplyCameraSize()
    {
        if (settings != null && cam != null)
        {
            // ตรวจสอบก่อนว่ากล้องเป็นโหมด Orthographic หรือไม่
            if (cam.orthographic)
            {
                // บีบค่าให้อยู่ในช่วง 5-10 ตามที่คุณต้องการ
                cam.orthographicSize = Mathf.Clamp(settings.cameraSize, 5f, 10f);
            }
        }
    }
}