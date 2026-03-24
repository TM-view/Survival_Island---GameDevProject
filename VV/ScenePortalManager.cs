using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.UI;
using UnityEditor.ShaderGraph.Internal;
using UnityEditor;
using UnityEngine.AI;

public class ScenePortalManager : MonoBehaviour
{
    [Header("About Dungeon")]
    public static ScenePortalManager Instance;
    [SerializeField] GameObject overworldRoot;
    Vector3 returnPosition;
    public bool inDungeon = false;
    public bool inBossRoom = false;
    public bool isGrand = false;
    public bool portalLocked = false;
    public int biomeType; //Plains = 0, Forest = 1, Desert = 2, Rock = 3, Ocean = 4
    private ToggleLargeMap toggleLargeMap;
    private MinimapSync minimapSync;

    [Header("Other")]
    GameObject player;
    PlayerStatsSO playerStatsSO;

    [Header("Time && Light")]
    GameObject timeUIGameObj;
    Text gdn;
    bool canSetTime = false;
    Light2D globalLight;
    public float dayLengthSec = 1440f;
    public float timeOfDay = 0.25f;
    public int TimeHour = 0;
    public int day = 1;
    public float gdnTextRunTime = 2f;
    float targetIntensity;
    Color targetColor;
    bool grandOpened = false;
    public bool[] grandClear = {false, false, false};
    int whatGrandOpened = -1;
    List<int> GO = new List<int> {1, 2, 3};
    public int[] whatBossNext = {0, 1, 2};

    int lastStep = -1;
    int stepsPerDay = 144; // 24h * 6

    public AudioClip[] GrandDunSound;
    public AudioClip EnddingSound;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }

    void Start()
    {
        globalLight = GetComponent<Light2D>();
        Shuffle();
        GameObject minimap = GameObject.FindWithTag("Minimap");
        toggleLargeMap = minimap.GetComponent<ToggleLargeMap>();
        minimapSync = minimap.GetComponent<MinimapSync>();
        player = GameObject.FindGameObjectWithTag("Player");
        timeUIGameObj = GameObject.FindGameObjectWithTag("TimeUI");
        gdn = GameObject.FindGameObjectWithTag("GDN").GetComponent<Text>();
    }

    void Shuffle()
    {
        for (int i = 0; i < whatBossNext.Length; i++)
        {
            int rand = Random.Range(i, whatBossNext.Length);

            int temp = whatBossNext[i];
            whatBossNext[i] = whatBossNext[rand];
            whatBossNext[rand] = temp;
        }
    }

    public int GetBossNext()
    {
        return whatBossNext[day - 1];
    }

    void Update()
    {
        if (!inBossRoom)
        {
            if (TimeHour != 0)
                timeOfDay += Time.deltaTime / dayLengthSec;
            
            if (timeOfDay >= 1)
                timeOfDay = 0;

            TimeHour = Mathf.FloorToInt(timeOfDay * 24f);

            if (canSetTime)
            {
                timeUIGameObj.GetComponent<TimeUI>().TimeSetUI(1, day);
                canSetTime = false;
            }
            
            if (TimeHour >= 16 && whatGrandOpened == -1)
            {
                whatGrandOpened = GO[UnityEngine.Random.Range(0, GO.Count)];
                GO.Remove(whatGrandOpened);
                toggleLargeMap.isOpen[whatGrandOpened] = true;
                toggleLargeMap.RefreshMap();
            }
            else if (TimeHour >= 18 && !grandOpened)
            {
                canSetTime = true;
                grandOpened = true;
                StartCoroutine(GDNTextRun());
                GameObject[] grandDuns = GameObject.FindGameObjectsWithTag("GrandDungeon");

                foreach (GameObject grandDun in grandDuns)
                {
                    Vector2 pos = new Vector2(grandDun.transform.position.x, grandDun.transform.position.y);
                    Vector2 prev = new Vector2(minimapSync.prevPos[whatGrandOpened].x, minimapSync.prevPos[whatGrandOpened].y);
                    if (pos == prev)
                    {
                        grandDun.GetComponent<PolygonCollider2D>().enabled = true;
                        grandDun.transform.GetChild(0).gameObject.SetActive(true);
                    }
                }
            }
            
            if (!inDungeon)
            {
                UpdateLightingStep();
                SmoothLighting();
            }
            else
            {
                globalLight.color = new Color(0.3f, 0.3f, 0.3f);
                globalLight.intensity = 0.05f;
            }
        }
    }

    public bool CurrentyInDun()
    {
        return inDungeon;
    }

    public bool IsNight()
    {
        return TimeHour >= 18 || TimeHour == 0;
    }

    public int CalculateJTC()
    {
        return (day - 1) * 20;
    }

    public bool CanPlayMusicInOverWorld()
    {
        return !isGrand && !inDungeon;
    }


    public void ENDDING(bool isDead)
    {
        player.GetComponent<Health>().isDead = isDead;

        foreach (Transform child in player.transform)
        {
            if (child.tag != "MainCamera") child.gameObject.SetActive(false);
        }

        StartCoroutine(Delay());

        foreach (var comp in player.GetComponents<Component>())
        {
            if (comp is Transform || comp is Animator) continue;

            Behaviour behaviour = comp as Behaviour;
            if (behaviour != null)
                behaviour.enabled = false;
        }
        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

        if (isDead) player.GetComponent<Animator>().SetTrigger("isDead");
    }

    IEnumerator Delay()
    {
        yield return new WaitForSeconds(0.5f);
        if (!inDungeon) GameObject.FindWithTag("Generate").transform.GetChild(0).gameObject.SetActive(false);
        player.transform.Find("DeathCanvas").gameObject.SetActive(true);
        AudioManager.Instance.PlaySFX(EnddingSound);
    }


    IEnumerator GDNTextRun()
    {        
        string[] gdnText = { "Grand Dungeon Is Open", "Corruption Phase Begins" };
        Color prevColor = gdn.color;

        Color[] C = {
            new Color32(0x91, 0x00, 0x00, 0xFF),
            new Color32(0x63, 0x00, 0x91, 0xFF)
        };

        Color[] C2 = { Color.red, Color.purple };

        RectTransform rect = gdn.GetComponent<RectTransform>();
        Vector2 originalPos = rect.anchoredPosition;

        for (int i = 0; i < gdnText.Length; i++)
        {
            gdn.color = C[i];
            gdn.text = "";

            AudioManager.Instance.PlaySFX(GrandDunSound[i]);
            float delay = gdnTextRunTime / gdnText[i].Length;

            foreach (char c in gdnText[i])
            {
                gdn.text += c;

                if (i == 1)
                {
                    rect.anchoredPosition = originalPos + Random.insideUnitCircle * 3f;
                }

                yield return new WaitForSeconds(delay);
            }

            gdn.color = C2[i];

            float waitTime = 3f;
            float t = 0f;
            
            
            while (t < waitTime)
            {
                if (i == 1)
                {
                    rect.anchoredPosition = originalPos + Random.insideUnitCircle * 3f;
                }

                t += 0.05f;
                yield return new WaitForSeconds(0.05f);
            }

            for (int j = gdn.text.Length; j > 0; j--)
            {
                gdn.text = gdn.text.Substring(0, j - 1);

                if (i == 1)
                {
                    rect.anchoredPosition = originalPos + Random.insideUnitCircle * 3f;
                }

                yield return new WaitForSeconds(delay);
            }

            rect.anchoredPosition = originalPos;
            gdn.color = prevColor;

            AudioManager.Instance.StopSFX();
        }
    }

    void TimeSetDay()
    {
        timeOfDay = 0.25f;
        grandClear[day - 1] = true;
        day++;
        grandOpened = false;
        toggleLargeMap.GrandClear(whatGrandOpened);
        whatGrandOpened = -1;
        
        AudioManager.Instance.SetMusicVolume(1f);
        timeUIGameObj.SetActive(true);
        timeUIGameObj.GetComponent<TimeUI>().TimeSetUI(0, day);
    }

    void UpdateLightingStep()
    {
        int step = Mathf.FloorToInt(timeOfDay * stepsPerDay);

        if (step == lastStep) return;

        lastStep = step;

        float t = step / (float)stepsPerDay;

        float sun = Mathf.Sin(t * Mathf.PI);

        targetIntensity = Mathf.Lerp(0.1f, 1f, sun);

        Color dayColor = Color.white;
        Color nightColor = new Color(0.1f, 0.1f, 0.1f);

        targetColor = Color.Lerp(nightColor, dayColor, sun);
    }

    public void EnterDungeon(Vector3 playerPos, int biome)
    {
        if (inDungeon) return;

        SetTransformBeforeEntire(playerPos);
        biomeType = biome;
        StartCoroutine(LoadDungeon());
    }

    void SmoothLighting()
    {
        globalLight.intensity = Mathf.Lerp(globalLight.intensity, targetIntensity, Time.deltaTime * 2f);
        globalLight.color = Color.Lerp(globalLight.color, targetColor, Time.deltaTime * 2f);
    }
    // ================= ENTER DUNGEON =================

    IEnumerator LoadDungeon()
    {
        // ซ่อนโลก
        ToggleOverWorld();
        portalLocked = true;
        timeUIGameObj.SetActive(false);
        
        yield return SceneManager.LoadSceneAsync("Dungeon", LoadSceneMode.Additive);

        Scene dungeon = SceneManager.GetSceneByName("Dungeon");
        SceneManager.SetActiveScene(dungeon);
        globalLight.color = new Color(0.02f, 0.02f, 0.02f);

        // ย้าย player ไป spawn
        StartCoroutine(MovePlayerToDungeonSpawn());

        inDungeon = true;
    }

    IEnumerator MovePlayerToDungeonSpawn()
    {
        Transform spawn = null;

        // รอจนหา spawn เจอ
        while (spawn == null)
        {
            GameObject obj = GameObject.FindWithTag("DungeonSpawn");
            if (obj != null)
                spawn = obj.transform;

            yield return null;
        }

        // รอจนกว่า generator จะตั้งตำแหน่ง (ไม่ใช่ 0,0,0)
        while (spawn.position == Vector3.zero)
            yield return null;

        player.transform.position = spawn.position;
    }

    // ================= EXIT DUNGEON =================
    public void ExitDungeon()
    {
        if (!inDungeon) return;

        StartCoroutine(UnloadDungeon());
        if (isGrand)
        {
            TimeSetDay();
            if (day == 4)
            {
                AudioManager.Instance.StopMusic();
                ENDDING(false);
            } 
        }
    }
    public bool CanPlayMusicDungeon()
    {
        return inDungeon && !isGrand;
    }

    IEnumerator UnloadDungeon()
    {
        if (SceneManager.GetSceneAt(1).name != "BossRoom") yield break;
        portalLocked = false;

        yield return SceneManager.UnloadSceneAsync("BossRoom");

        // เปิดโลกกลับ
        globalLight.color = Color.white;
        ToggleOverWorld();

        player.GetComponent<Animator>().SetInteger("Direction", 0);
        player.transform.position = returnPosition;

        // ===== ลบ dungeon portal ที่ใกล้ที่สุด =====
        GameObject closest = null;
        float closestDist = Mathf.Infinity;

        string[] tags = { "BiomeDungeon", "GrandDungeon" };

        foreach (string tag in tags)
        {
            GameObject[] objs = GameObject.FindGameObjectsWithTag(tag);

            foreach (GameObject obj in objs)
            {
                float dist = Vector2.Distance(player.transform.position, obj.transform.position);

                if (dist < closestDist)
                {
                    closestDist = dist;
                    closest = obj;
                }
            }
        }

        if (closest != null)
        {
            Destroy(closest);
        }
        // =========================================

        yield return new WaitForSeconds(0.3f);

        inDungeon = false;
    }

    public void BossRoomTrigger(bool isgrand)
    {
        inDungeon = true;
        portalLocked = false;
        inBossRoom = !inBossRoom;
        isGrand = isgrand;

        timeUIGameObj.SetActive(!inBossRoom);
    }

    public bool canExitDungeon()
    {
        return !portalLocked;
    }

    public void ToggleOverWorld()
    {
        overworldRoot.SetActive(!overworldRoot.activeSelf);
    }

    public void SetTransformBeforeEntire(Vector3 playerPos)
    {
        if (playerPos == Vector3.zero)
            return;
        else 
            returnPosition = playerPos + new Vector3(0.25f, -3f, 0.0003f);
    }
}