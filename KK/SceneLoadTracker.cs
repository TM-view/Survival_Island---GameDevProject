using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoadTracker : MonoBehaviour
{
    void OnEnable()
    {
        // สมัครรับเหตุการณ์เมื่อมีการโหลดฉากเสร็จสิ้น
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // พิมพ์ชื่อฉาก, โหมดการโหลด (Single/Additive) และเฟรมที่โหลดเสร็จ
        Debug.Log($"<color=cyan><b>[SCENE LOADED]</b></color> Scene: <b>{scene.name}</b> " +
                  $"| Mode: {mode} " +
                  $"| Frame: {Time.frameCount}");
    }
}