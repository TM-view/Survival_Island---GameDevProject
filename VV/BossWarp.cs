using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class BossWarp : MonoBehaviour
{
    GameObject player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StartCoroutine(WarpBoss(false, Vector3.zero));
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            bool grand = true;
            if (gameObject.name == "Warp") grand = false;
            StartCoroutine(WarpBoss(grand, collision.transform.position));
        }
    }

    IEnumerator WarpBoss(bool isgrand, Vector3 pos)
    {
        ScenePortalManager.Instance.BossRoomTrigger(isgrand);
        AsyncOperation loadOp = SceneManager.LoadSceneAsync("BossRoom", LoadSceneMode.Additive);
        yield return loadOp;

        player.transform.position = Vector3.zero;
        AudioManager.Instance.StopSFX();
        AudioManager.Instance.SetMusicVolume(0.1f);

        if (!isgrand)
        {
            Scene dungeonScene = SceneManager.GetActiveScene(); 
            yield return SceneManager.UnloadSceneAsync(dungeonScene);
        }
        else
        {
            ScenePortalManager.Instance.SetTransformBeforeEntire(pos);
            ScenePortalManager.Instance.ToggleOverWorld();
        }
        
    }
}
