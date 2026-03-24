using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TimeUI : MonoBehaviour
{
    public Sprite[] DayState;
    public Sprite[] Number;

    public RectTransform targetUI;

    public Vector2 startPos = Vector2.zero; // กลางจอ
    public Vector2 endPos = new Vector2(-559, -303);

    public Vector3 startScale = new Vector3(3f, 3f, 3f); // ใหญ่ก่อน
    public Vector3 endScale = new Vector3(0.6f, 0.6f, 0.6f);

    public float textMoveDuration = 1.5f;
    public float textDuration = 1.5f;

    void Start()
    {
        StartCoroutine(MoveUI());
    }

    public void TimeSetUI(int timeState, int day)
    {
        gameObject.SetActive(true);   // เปิด object ก่อน

        GetComponent<Image>().sprite = DayState[timeState];
        transform.GetChild(0).GetComponent<Image>().sprite = Number[day - 1];

        if (timeState == 0)
            StartCoroutine(MoveUI());
    }

    IEnumerator MoveUI()
    {
        float time = 0;

        targetUI.anchoredPosition = startPos;
        targetUI.localScale = startScale;

        transform.GetComponent<Image>().enabled = false;
        transform.GetChild(1).gameObject.SetActive(true);
        yield return new WaitForSeconds(textDuration);
        transform.GetChild(1).gameObject.SetActive(false);
        transform.GetComponent<Image>().enabled = true;

        while (time < textMoveDuration)
        {
            float t = time / textMoveDuration;

            targetUI.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
            targetUI.localScale = Vector3.Lerp(startScale, endScale, t);

            time += Time.deltaTime;
            yield return null;
        }
        
        targetUI.anchoredPosition = endPos;
        targetUI.localScale = endScale;
    }
}
