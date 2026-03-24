using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class GenBossRoom : MonoBehaviour
{
    public Tilemap[] bossRooms;
    public NavMeshData[] preBakedNavMeshes;

    public GameObject[] bossPrefabs;
    public GameObject[] biomeBossPrefabs;
    public Transform[] bossSpawnPoints;      // จุด spawn 4 จุด
    [Header("Necromancer Warp Points")]
    public Transform[] necromancerWarpPoints;
    int biome;
    bool isGrand;
    int index;
    EnemyStats bossHealth;
    bool bossDead = false;
    public int boss_current_hp;

    NavMeshDataInstance currentNavMesh;
    GameObject currentBoss;

    public TraitWindowUI traitWindowUI;

    public Slider Healthbar;
    public GameObject Healthbar_panel;

    public AudioClip NormalMusic;
    public AudioClip GolemMusic;
    public AudioClip NecromancerMusic;
    public AudioClip MinotourSound;

    void Start()
    {
        if (ScenePortalManager.Instance == null)
        {
            Debug.LogWarning("ScenePortalManager Instance is null");
            return;
        }
        biome = ScenePortalManager.Instance.biomeType;
        isGrand = ScenePortalManager.Instance.isGrand;

        index = 0;

        if (!isGrand)
        {
            index = 3;
        }
        else
        {
            index = ScenePortalManager.Instance.GetBossNext();
        }

        // เปิดห้อง
        for (int i = 0; i < bossRooms.Length; i++)
        {
            bossRooms[i].gameObject.SetActive(i == index);
        }

        // โหลด NavMesh
        if (currentNavMesh.valid)
            currentNavMesh.Remove();

        currentNavMesh = NavMesh.AddNavMeshData(preBakedNavMeshes[index]);

        // Spawn boss
        SpawnBoss();
    }

    void Update()
    {
        if (bossDead)
            return;

        // หา slime ทั้งหมดก่อน
        SlimeEnemy[] slimes = FindObjectsByType<SlimeEnemy>(FindObjectsSortMode.None);

        // ====== กรณีมี slime หลายตัว ======
        if (slimes.Length > 0)
        {
            float totalHP = 0f;
            float totalMaxHP = 0f;

            foreach (var slime in slimes)
            {
                EnemyStats s = slime.GetComponent<EnemyStats>();
                if (s != null)
                {
                    totalHP += s.currentHP;
                    totalMaxHP += s.maxHP;
                }
            }

            boss_current_hp = Mathf.CeilToInt(totalHP);
            Healthbar.value = totalHP / totalMaxHP;

            if (totalHP <= 0)
            {
                BossDie();
            }

            return;
        }

        // ====== กรณี boss ปกติ ======

        // ถ้า object ถูก destroy ไปแล้ว
        if (bossHealth == null)
        {
            BossDie();
            return;
        }

        boss_current_hp = Mathf.CeilToInt(bossHealth.currentHP);
        Healthbar.value = bossHealth.currentHP / bossHealth.maxHP;

        if (bossHealth.currentHP <= 0)
        {
            BossDie();
        }
    }

    void BossDie()
    {
        Healthbar_panel.SetActive(false);
        bossDead = true;
        OnBossDead();
    }

    void SpawnBoss()
    {
        if (isGrand)
        {
            if (bossPrefabs[index] == null) return;

            Transform spawnPoint = bossSpawnPoints[index];

            currentBoss = Instantiate(
                bossPrefabs[index],
                spawnPoint.position,
                Quaternion.identity
            );

            bossHealth = currentBoss.GetComponent<EnemyStats>();

            NecromancerEnemy necro = currentBoss.GetComponent<NecromancerEnemy>();
            if (necro != null)
            {
                necro.warpPoints = necromancerWarpPoints;
            }
        }
        else
        {
            int realInt = biome == 0 ? 0 : biome - 1;

            if (biomeBossPrefabs[realInt] == null) return;

            Transform spawnPoint = bossSpawnPoints[realInt];

            currentBoss = Instantiate(
                biomeBossPrefabs[realInt],
                spawnPoint.position,
                Quaternion.identity
            );

            bossHealth = currentBoss.GetComponent<EnemyStats>();
        }

        // 🔊 เล่นเพลง boss
        PlayBossMusic();
    }
    void OnBossDead()
    {
        Debug.Log("Boss defeated!");

        if (traitWindowUI != null)
        {
            if (isGrand)
            {
                traitWindowUI.OpenUI(CleanseMode.RemoveAllDebuffs);
            }
            else
            {
                traitWindowUI.OpenUI(CleanseMode.RemoveOneDebuff);
            }
        }
    }
    public void CloseBossRoom()
    {
        if (currentNavMesh.valid)
            currentNavMesh.Remove();

        if (currentBoss != null)
            Destroy(currentBoss);

        for (int i = 0; i < bossRooms.Length; i++)
        {
            bossRooms[i].gameObject.SetActive(false);
        }
    }

    void PlayBossMusic()
    {
        AudioClip music = NormalMusic;

        if (isGrand)
        {
            switch (index)
            {
                case 0:
                    music = GolemMusic;
                    break;

                case 1:
                    music = NecromancerMusic;
                    break;

                case 2:
                    music = MinotourSound;
                    break;

                default:
                    music = NormalMusic;
                    break;
            }
        }

        AudioManager.Instance.PlayMusic(music);
    }
}