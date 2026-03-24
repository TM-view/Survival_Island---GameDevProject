using UnityEngine;

public class destructionLogger : MonoBehaviour
{
    private void OnDestroy()
    {
        // 1. เช็คว่าเป็นการปิด Editor หรือเปล่า (ถ้าปิด Editor ไม่นับว่าเป็น Bug)
        if (!Application.isPlaying) return;

        // 2. พิมพ์ชื่อ Object ที่โดนทำลาย
        Debug.Log($"<color=red><b>[DESTRUCTION ALERT]</b></color> {gameObject.name} is being destroyed!");

        // 3. พิมพ์ Stack Trace เพื่อดูว่าลำดับคำสั่งมาจากไหน
        // มันจะบอกเลยว่ามาจาก Script ไหน บรรทัดที่เท่าไหร่
        Debug.Log("<color=yellow>Stack Trace:</color>\n" + System.Environment.StackTrace);
    }
}