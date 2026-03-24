using UnityEngine;

public class GlobalZ : MonoBehaviour
{
    void Awake()
    {
        transform.position += new Vector3(0f, 0f, transform.position.y / 1000f);
    }
}
