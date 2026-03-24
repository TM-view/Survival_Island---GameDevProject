using UnityEngine;

public class MiniMapCapture : MonoBehaviour
{
    public Camera minimapCamera;

    public void OneShoot()
    {
        minimapCamera.Render(); // ถ่ายภาพครั้งเดียว
        minimapCamera.enabled = false; // ปิดกล้อง
    }
}