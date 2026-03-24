using UnityEngine;

public class DontDestroy : MonoBehaviour
{
    public GameObject instance;

    void Awake()
    {
        if (instance != null && instance == null) instance = null; 

        if (instance == null) {
            instance = gameObject;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != gameObject) {
            Debug.Log("<color=orange>Destroying duplicate Player object</color>");
            Destroy(gameObject); 
        }
    }
}