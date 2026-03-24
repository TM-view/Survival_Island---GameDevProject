using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerDied : MonoBehaviour
{
    public Image scoreImage;
    public Text scoreText;
    public Button NextButton;
    public PlayerStatsSO playerStatsSO;
    public Sprite[] scoreImageSprite;
    int star;

    void OnEnable()
    {
        star = GameObject.FindWithTag("ScenePortalManager").GetComponent<ScenePortalManager>().day - 1; 
        StartCoroutine(ShowPanel());
    }

    IEnumerator ShowPanel()
    {
        yield return new WaitForSeconds(3f);
        scoreImage.sprite = scoreImageSprite[star];
        scoreImage.gameObject.SetActive(true);

        int amount = 0;
        int target = ScenePortalManager.Instance.CalculateJTC();

        scoreText.text = amount.ToString();

        while (amount < target)
        {
            amount += 1; // ปรับความเร็วได้ตรงนี้

            if (amount > target)
                amount = target;

            scoreText.text = amount.ToString();

            yield return new WaitForSeconds(0.02f); // ยิ่งน้อยยิ่งขึ้นเร็ว
        }

        NextButton.gameObject.SetActive(true);
    }

    public void OnClickNext()
    {
        playerStatsSO.JTC += ScenePortalManager.Instance.CalculateJTC();
        ClearDontDestroyOnLoad();
        SceneManager.LoadScene("Start", LoadSceneMode.Single);
    }

    void ClearDontDestroyOnLoad()
    {
        GameObject temp = new GameObject();
        DontDestroyOnLoad(temp);

        Scene dontDestroyScene = temp.scene;

        Destroy(temp);

        foreach (GameObject obj in dontDestroyScene.GetRootGameObjects())
        {
            Destroy(obj);
        }
    }
}
