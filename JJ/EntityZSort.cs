using UnityEngine;

public class EntityZSort : MonoBehaviour
{
    void LateUpdate()
    {
        Vector3 pos = transform.position;
        pos.z = (pos.y - 0.4f) / 1000f;
        transform.position = pos;
    }
}