
using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Generate : MonoBehaviour
{
    #region MAP SETTING
    [Header("Map")]
    public Tilemap tilemap;
    public int width = 500;
    public int height = 500;
    
    #endregion

    #region NOISE

    [Header("Grass Noise")]
    public float grassnoiseScale = 0.02f;
    public float grassThreshold = 0.7f;

    [Header("Dirt Noise")]
    public float dirtNoiseScale = 0.01f;
    public float dirtThreshold = 0.9f;
    public int dirtSmooth = 2;

    [Header("River Noise")]
    public float riverScale = 0.006f;
    public float riverThreshold = 0.02f;

    [Header("Ocean Noise")]
    public int oceanBorderSize = 25;
    public int deepOceanOutCoast = 10;
    public float oceanNoiseScale = 0.03f;
    public float oceanNoiseStrength = 10f;

    [Header("Biome Noise")]
    public float biomeScale = 0.005f; 
    public int biomeSmoothIteration = 3;

    #endregion

    #region OBJECT SPAWNRATE && SPACING
    //Plains = 0, Forest = 1, Desert = 2, Rock = 3, Ocean = 4 
    [Header("Object Spawn Rate")]
    public bool generateObjects = true;
    public float[] rateSpawnTree   = new float[] { 0.005f, 0.07f, 0f, 0f, 0f };
    public float[] rateSpawnFlower = new float[] { 0.1f, 0.08f, 0f, 0f, 0f };
    public float[] rateSpawnRock   = new float[] { 0.05f, 0.05f, 0.01f, 0.005f, 0f };
    public float[] rateSpawnOre    = new float[] { 0.05f, 0.05f, 0.08f, 0.08f, 0f };
    public float[] rateSpawnCactus = new float[] { 0f, 0f, 0.08f, 0f, 0f };
    public float[] rateSpawnGrass  = new float[] { 0.07f, 0.007f, 0f, 0f, 0f };
    public float[] rateSpawnDeadBush = new float[] { 0f, 0f, 0.08f, 0f, 0f };
    public float[] rateSpawnCarrot = new float[] {0.003f, 0.001f, 0f, 0f, 0f};
    public float[] rateSpawnWheat = new float[] {0.003f, 0.001f, 0f, 0f, 0f};
    public float[] rateSpawnUnderWater = new float[] {0f, 0f, 0f, 0f, 0.0003f};
    public float[] rateSpawnBiomeDungeon = new float[] {0.0001f, 0.0001f, 0.0001f, 0.0001f, 0f};
    public float[] rateSpawnGrandDungeon = new float[] {0.0001f,0.0001f, 0.0001f, 0.00001f, 0f};
    public float[] rateSpawnLootingChest = new float[] {0f,0f, 0.0001f, 0f, 0f};
    public float[] rateSpawnEnchantingTable = new float[] {0.0001f, 0.0001f, 0.0001f, 0.0001f, 0f};

    // ==================== SPACING OBJECT ===================
    [Header("Spacing Object")]
    public float treeSpacing = 2f;
    public float flowerSpacing = 0.5f;
    public float rockSpacing = 1f;
    public float oreSpacing = 1f;
    public float cactusSpacing = 2f;
    public float grassSpacing = 0.5f;
    public float deadBushSpacing = 2f;
    public float carrotSpacing = 0f;
    public float wheatSpacing = 0f;
    public float underwaterSpacing = 1f;
    public float biomedungeonSpacing = 1f;
    public float granddungeonSpacing = 1f;
    public float lootingChestSpcing = 1f;
    public float enchantingTableSpacing = 1f;

    #endregion

    #region TILES

    [Header("Middle")]
    public TileBase grassMiddleTile;
    public TileBase sandMiddleTile;
    public TileBase waterMiddleTile;
    public TileBase depthWaterMiddleTile;
    public TileBase dirtMiddleTile;
    public TileBase rockMiddleTile;

    [Header("Rock + Water")]
    public TileBase rockWithWaterTopLeftTile;
    public TileBase rockWithWaterTopTile;
    public TileBase rockWithWaterTopRightTile;
    public TileBase rockWithWaterLeftTile;
    public TileBase rockWithWaterRightTile;
    public TileBase rockWithWaterBottomLeftTile;
    public TileBase rockWithWaterBottomTile;
    public TileBase rockWithWaterBottomRightTile;
    public TileBase waterWithSmallRockBottomRightTile;
    public TileBase waterWithSmallRockBottomLeftTile;
    public TileBase waterWithSmallRockTopRightTile;
    public TileBase waterWithSmallRockTopLeftTile;

    [Header("Dirt + Grass")]
    public TileBase dirtWithGrassTopLeftTile;
    public TileBase dirtWithGrassTopTile;
    public TileBase dirtWithGrassTopRightTile;
    public TileBase dirtWithGrassLeftTile;
    public TileBase dirtWithGrassRightTile;
    public TileBase dirtWithGrassBottomLeftTile;
    public TileBase dirtWithGrassBottomTile;
    public TileBase dirtWithGrassBottomRightTile;
    public TileBase dirtWithSmallGrassBottomRightTile;
    public TileBase dirtWithSmallGrassBottomLeftTile;
    public TileBase dirtWithSmallGrassTopRightTile;
    public TileBase dirtWithSmallGrassTopLeftTile;
    
    [Header("Dirt + Grass + Water")]
    public TileBase dirtWithGrassTopLeftGrassLeftTile;
    public TileBase dirtWithGrassTopSmallGrassLeftTile;
    public TileBase dirtWithGrassTopRightGrassRightTile;
    public TileBase dirtWithGrassLeftSmallGrassTopTile;
    public TileBase dirtWithGrassRightSmallGrassTopTile;
    public TileBase dirtWithGrassBottomLeftGrassLeftTile;
    public TileBase dirtWithGrassBottomSmallGrassLeftTile;
    public TileBase dirtWithGrassBottomRightGrassRightTile;
    public TileBase dirtWithGrassTopLeftGrassTopTile;
    public TileBase dirtWithGrassTopSmallGrassRightTile;
    public TileBase dirtWithGrassTopRightGrassTopTile;
    public TileBase dirtWithGrassLeftSmallGrassBottomTile;
    public TileBase dirtWithGrassRightSmallGrassBottomTile;
    public TileBase dirtWithGrassBottomLeftGrassBottomTile;
    public TileBase dirtWithGrassBottomSmallGrassRightTile;
    public TileBase dirtWithGrassBottomRightGrassBottomTile;


    [Header("Water + Grass")]
    public TileBase waterWithGrassTopLeftTile;
    public TileBase waterWithGrassTopTile;
    public TileBase waterWithGrassTopRightTile;
    public TileBase waterWithGrassLeftTile;
    public TileBase waterWithGrassRightTile;
    public TileBase waterWithGrassBottomLeftTile;
    public TileBase waterWithGrassBottomTile;
    public TileBase waterWithGrassBottomRightTile;
    public TileBase waterWithSmallGrassBottomRightTile;
    public TileBase waterWithSmallGrassBottomLeftTile;
    public TileBase waterWithSmallGrassTopRightTile;
    public TileBase waterWithSmallGrassTopLeftTile;

    [Header("Water + DepthWater")]
    public TileBase waterWithDepthWaterTopLeftTile;
    public TileBase waterWithDepthWaterTopTile;
    public TileBase waterWithDepthWaterTopRightTile;
    public TileBase waterWithDepthWaterLeftTile;
    public TileBase waterWithDepthWaterRightTile;
    public TileBase waterWithDepthWaterBottomLeftTile;
    public TileBase waterWithDepthWaterBottomTile;
    public TileBase waterWithDepthWaterBottomRightTile;
    public TileBase waterWithBighDepthWaterTopLeftTile;
    public TileBase waterWithBigDepthWaterTopRightTile;
    public TileBase waterWithBigDepthWaterBottomLeftTile;
    public TileBase waterWithBigDepthWaterBottomRightTile;

    [Header("Rock + Grass")]
    public TileBase rockWithGrassTopLeftTile;
    public TileBase rockWithGrassTopTile;
    public TileBase rockWithGrassTopRightTile;
    public TileBase rockWithGrassLeftTile;
    public TileBase rockWithGrassRightTile;
    public TileBase rockWithGrassBottomLeftTile;
    public TileBase rockWithGrassBottomTile;
    public TileBase rockWithGrassBottomRightTile;
    public TileBase rockWithSmallGrassBottomRightTile;
    public TileBase rockWithSmallGrassBottomLeftTile;
    public TileBase rockWithSmallGrassTopRightTile;
    public TileBase rockWithSmallGrassTopLeftTile;

    [Header("Rock + Dirt")]
    public TileBase rockWithDirtTopLeftTile;
    public TileBase rockWithDirtTopTile;
    public TileBase rockWithDirtTopRightTile;
    public TileBase rockWithDirtLeftTile;
    public TileBase rockWithDirtRightTile;
    public TileBase rockWithDirtBottomLeftTile;
    public TileBase rockWithDirtBottomTile;
    public TileBase rockWithDirtBottomRightTile;
    public TileBase rockWithSmallDirtBottomRightTile;
    public TileBase rockWithSmallDirtBottomLeftTile;
    public TileBase rockWithSmallDirtTopRightTile;
    public TileBase rockWithSmallDirtTopLeftTile;

    [Header("Sand + Grass")]
    public TileBase sandWithGrassTopLeftTile;
    public TileBase sandWithGrassTopTile;
    public TileBase sandWithGrassTopRightTile;
    public TileBase sandWithGrassLeftTile;
    public TileBase sandWithGrassRightTile;
    public TileBase sandWithGrassBottomLeftTile;
    public TileBase sandWithGrassBottomTile;
    public TileBase sandWithGrassBottomRightTile;
    public TileBase sandWithSmallGrassBottomRightTile;
    public TileBase sandWithSmallGrassBottomLeftTile;
    public TileBase sandWithSmallGrassTopRightTile;
    public TileBase sandWithSmallGrassTopLeftTile;

    [Header("Sand + Dirt")]
    public TileBase sandWithDirtTopLeftTile;
    public TileBase sandWithDirtTopTile;
    public TileBase sandWithDirtTopRightTile;
    public TileBase sandWithDirtLeftTile;
    public TileBase sandWithDirtRightTile;
    public TileBase sandWithDirtBottomLeftTile;
    public TileBase sandWithDirtBottomTile;
    public TileBase sandWithDirtBottomRightTile;
    public TileBase sandWithSmallDirtBottomRightTile;
    public TileBase sandWithSmallDirtBottomLeftTile;
    public TileBase sandWithSmallDirtTopRightTile;
    public TileBase sandWithSmallDirtTopLeftTile;

    [Header("Water + Sand")]
    public TileBase sandWithWaterTopLeftTile;
    public TileBase sandWithWaterTopTile;
    public TileBase sandWithWaterTopRightTile;
    public TileBase sandWithWaterLeftTile;
    public TileBase sandWithWaterRightTile;
    public TileBase sandWithWaterBottomLeftTile;
    public TileBase sandWithWaterBottomTile;
    public TileBase sandWithWaterBottomRightTile;
    public TileBase waterWithSmallSandBottomRightTile;
    public TileBase waterWithSmallSandBottomLeftTile;
    public TileBase waterWithSmallSandTopRightTile;
    public TileBase waterWithSmallSandTopLeftTile;

    [Header("Water + Dirt")]
    public TileBase dirtWithWaterTopLeftTile;
    public TileBase dirtWithWaterTopTile;
    public TileBase dirtWithWaterTopRightTile;
    public TileBase dirtWithWaterLeftTile;
    public TileBase dirtWithWaterRightTile;
    public TileBase dirtWithWaterBottomLeftTile;
    public TileBase dirtWithWaterBottomTile;
    public TileBase dirtWithWaterBottomRightTile;
    public TileBase waterWithSmallDirtBottomRightTile;
    public TileBase waterWithSmallDirtBottomLeftTile;
    public TileBase waterWithSmallDirtTopRightTile;
    public TileBase waterWithSmallDirtTopLeftTile;

    #endregion

    #region OBJECTS PREFABS
    public GameObject Objective;

    [Header("Object Prefabs")]
    public GameObject[] trees;
    public GameObject[] flowers;
    public GameObject[] ores;
    public GameObject[] rocks;
    public GameObject[] cactus;
    public GameObject[] grass;
    public GameObject[] deadbush;
    public GameObject[] carrot;
    public GameObject[] wheat;
    public GameObject[] underwater;
    public GameObject[] biomedungeon;
    public GameObject[] granddungeon;
    public GameObject[] lootingchest;
    public GameObject[] enchantingTable;

    #endregion

    #region ENTITY PREFAB
    //Plains = 0, Forest = 1, Desert = 2, Rock = 3, Ocean = 4 
    public bool generateEntity = true;
    public GameObject Entitys;
    public GameObject[] worm;
    public GameObject[] deer;
    public GameObject[] slime;

    [Header("EntitySpawnRate")]
    public float[] wormSpawnRate = {0f, 0f, 0.0001f, 0f, 0f};
    public float[] deerSpawnRate = {0.0001f, 0.0002f, 0f, 0f, 0f};
    public float[] slimeSpawnRate = {0f, 0f, 0f, 0.0001f, 0f};

    [Header("EntitySpacing")]
    public float wormSpacing = 1f;
    public float deerSpacing = 1f;
    public float slimeSpacing = 1f;

    #endregion

    #region NO IMPORT
    GameObject player;
    enum TileType { Grass, Dirt, Sand, Rock, Water, WaterDeep }
    enum BiomeType { Plains = 0, Forest = 1, Desert = 2, Rock = 3, Ocean = 4 }
    TileType[,] map;
    BiomeType[,] biomeMap;
    public int amountGrandDungeon = 3;
    int curAmountGrandDungeon = 0;
    bool spawnEnchantingTable = false;
    List<int> granddunplace = new List<int>() {1, 2, 3};
    public BiomeData biomeData;
    MinimapSync syncPos;
    public RuntimeNavMeshBaker navMeshBaker;

    #endregion

    #region MAIN
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        syncPos = GetComponentInChildren<MinimapSync>();
        StartCoroutine(GenerateMap());
    }

    IEnumerator GenerateMap()
    {
        // ---------- STEP 1–5 ----------
        DefineMap();
        SmoothBiome(biomeSmoothIteration);
        SmoothDirt(dirtSmooth);

        tilemap.ClearAllTiles();
        RemoveLonelyTiles(10);

        GenerateDeepWater(deepOceanOutCoast);
        DrawTile();

        GetCornerTile();

        // -------- STEP 6 : SPAWN --------
        SpawnObjects();
        SpawnEntity();

        // -------- STEP 7 --------
        randomPlayerSpawnPoint();

        GetComponent<MiniMapCapture>().OneShoot();
        
        // -------- STEP 8 : BAKE --------
        SaveBiomeData();

        if (navMeshBaker != null)
            navMeshBaker.Bake();

        // 🔥 รอ NavMesh apply
        yield return null;
        yield return null; // (บางทีต้อง 2 frame)
    }

    #endregion

    #region MAP DEFINE
    BiomeType GetBiome(float n)
    {
        if (n < 0.30f) return BiomeType.Rock;     
        if (n < 0.40f) return BiomeType.Plains;   
        if (n < 0.50f) return BiomeType.Forest;   
        if (n < 0.75f) return BiomeType.Desert;   
        return BiomeType.Ocean;                   
    }

    void SmoothBiome(int iterations)
    {
        int biomeCount = System.Enum.GetValues(typeof(BiomeType)).Length;
        for (int i = 0; i < iterations; i++)
        {
            BiomeType[,] newMap = (BiomeType[,])biomeMap.Clone();

            for (int y = 1; y < height - 1; y++)
            {
                for (int x = 1; x < width - 1; x++)
                {
                    // ถ้าเป็น Ocean ให้คงไว้
                    if (biomeMap[x, y] == BiomeType.Ocean ||
                        biomeMap[x, y] == BiomeType.Rock)
                    {
                        newMap[x, y] = biomeMap[x, y];
                        continue;
                    }

                    int[] count = new int[biomeCount];

                    count[(int)biomeMap[x + 1, y]]++;
                    count[(int)biomeMap[x - 1, y]]++;
                    count[(int)biomeMap[x, y + 1]]++;
                    count[(int)biomeMap[x, y - 1]]++;

                    if (biomeMap[x, y] == BiomeType.Rock)
                        count[(int)BiomeType.Rock] ++;

                    int max = 0;
                    int index = (int)biomeMap[x, y];

                    for (int b = 0; b < count.Length; b++)
                    {
                        if (count[b] > max)
                        {
                            max = count[b];
                            index = b;
                        }
                    }

                    newMap[x, y] = (BiomeType)index;
                }
            }

            biomeMap = newMap;
        }
    }

    void SmoothDirt(int iterations)
    {
        for (int i = 0; i < iterations; i++)
        {
            TileType[,] newMap = (TileType[,])map.Clone();

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (map[x, y] != TileType.Dirt) continue;

                    int same = 0;
                    if (IsTileType(x + 1, y, TileType.Dirt)) same++;
                    if (IsTileType(x - 1, y, TileType.Dirt)) same++;
                    if (IsTileType(x, y + 1, TileType.Dirt)) same++;
                    if (IsTileType(x, y - 1, TileType.Dirt)) same++;

                    if (same <= 1)
                        newMap[x, y] = TileType.Grass;
                }
            }

            map = newMap;
        }
    }

    void DefineMap()
    {
        map = new TileType[width, height];
        biomeMap = new BiomeType[width, height];

        float offsetX = UnityEngine.Random.Range(0f, 1000f);
        float offsetY = UnityEngine.Random.Range(0f, 1000f);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // ================= OCEAN SHAPE =================
                float oceanNoiseX = Mathf.PerlinNoise(
                    (y + offsetY) * oceanNoiseScale,
                    offsetX
                );

                float oceanNoiseY = Mathf.PerlinNoise(
                    (x + offsetX) * oceanNoiseScale,
                    offsetY
                );

                float oceanOffsetX = (oceanNoiseX - 0.5f) * oceanNoiseStrength;
                float oceanOffsetY = (oceanNoiseY - 0.5f) * oceanNoiseStrength;

                bool isOcean =
                    x < oceanBorderSize + oceanOffsetX ||
                    x >= width - oceanBorderSize - oceanOffsetX ||
                    y < oceanBorderSize + oceanOffsetY ||
                    y >= height - oceanBorderSize - oceanOffsetY;

                if (isOcean)
                {
                    biomeMap[x, y] = BiomeType.Ocean;
                    map[x, y] = TileType.Water;
                    continue;
                }

                // ================= WARP FOR RIVER =================
                float warp = Mathf.PerlinNoise(
                    (x + offsetX) * 0.02f,
                    (y + offsetY) * 0.02f
                ) * 20f;

                // ================= NOISE =================
                float grassNoise = Mathf.PerlinNoise(
                    (x + offsetX) * grassnoiseScale,
                    (y + offsetY) * grassnoiseScale
                );

                float dirtNoise = Mathf.PerlinNoise(
                    (x + offsetX) * dirtNoiseScale,
                    (y + offsetY) * dirtNoiseScale
                );

                float riverNoise = Mathf.PerlinNoise(
                    (x + offsetX + warp) * riverScale,
                    (y + offsetY + warp) * riverScale
                );

                float biomeNoise = Mathf.PerlinNoise(
                    (x + offsetX) * biomeScale,
                    (y + offsetY) * biomeScale
                );

                // ================= BIOME =================
                BiomeType biome = GetBiome(biomeNoise);
                biomeMap[x, y] = biome;

                // ================= RIVER =================
                float riverValue = Mathf.Abs(riverNoise - 0.5f);
                bool isRiver = riverValue < riverThreshold;

                if (isRiver)
                {
                    map[x, y] = TileType.Water;
                    biomeMap[x, y] = BiomeType.Ocean;
                }
                else
                {
                    if (biome == BiomeType.Desert)
                        map[x, y] = TileType.Sand;

                    else if (biome == BiomeType.Forest)
                        map[x, y] = dirtNoise > dirtThreshold
                            ? TileType.Dirt
                            : TileType.Grass;

                    else if (biome == BiomeType.Rock)
                        map[x, y] = TileType.Rock;
                    else
                        map[x, y] = grassNoise < grassThreshold
                            ? TileType.Grass
                            : TileType.Dirt;
                }
            }
        }
    }

    #endregion

    #region TILE GENERATE
    void GenerateDeepWater(int radius)
    {
        TileType[,] newMap = (TileType[,])map.Clone();

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // ทำเฉพาะ Ocean
                if (biomeMap[x, y] != BiomeType.Ocean)
                    continue;

                bool foundLand = false;

                for (int oy = -radius; oy <= radius; oy++)
                {
                    for (int ox = -radius; ox <= radius; ox++)
                    {
                        int nx = x + ox;
                        int ny = y + oy;

                        if (nx < 0 || nx >= width || ny < 0 || ny >= height)
                            continue;

                        if (biomeMap[nx, ny] != BiomeType.Ocean)
                        {
                            foundLand = true;
                            break;
                        }
                    }
                    if (foundLand) break;
                }

                if (!foundLand)
                {
                    newMap[x, y] = TileType.WaterDeep;
                }
                else
                {
                    newMap[x, y] = TileType.Water;
                }
            }
        }

        map = newMap;
    }

    void DrawTile()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);

                switch (map[x, y])
                {
                    case TileType.Grass:
                        tilemap.SetTile(pos, grassMiddleTile);
                        break;
                    case TileType.Dirt:
                        tilemap.SetTile(pos, GetDirtTile(x, y));
                        break;
                    case TileType.Sand:
                        tilemap.SetTile(pos, GetSandTile(x, y));
                        break;
                    case TileType.Water:
                        tilemap.SetTile(pos, GetWaterTile(x, y));
                        break;
                    case TileType.WaterDeep:
                        tilemap.SetTile(pos, GetDepthWaterTile(x, y));
                        break;
                    case TileType.Rock:
                        tilemap.SetTile(pos, GetRockTile(x, y));
                        break;
                }
            }
        }
    }

    void GetCornerTile()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);

                if (map[x, y] == TileType.Dirt &&
                    tilemap.GetTile(pos) == dirtMiddleTile)
                {
                    bool topRight1 = GetTileSprite(x, y + 1, new TileBase[] {
                        dirtWithGrassTopRightTile, dirtWithGrassRightTile
                    });
                    bool topRight2 = GetTileSprite(x + 1, y, new TileBase[] {
                        dirtWithGrassTopRightTile, dirtWithGrassTopTile
                    });

                    bool topLeft1 = GetTileSprite(x, y + 1, new TileBase[] {
                        dirtWithGrassTopLeftTile, dirtWithGrassLeftTile
                    });
                    bool topLeft2 = GetTileSprite(x - 1, y, new TileBase[] {
                        dirtWithGrassTopLeftTile, dirtWithGrassTopTile
                    });

                    bool botRight1 = GetTileSprite(x, y - 1, new TileBase[] {
                        dirtWithGrassBottomRightTile, dirtWithGrassRightTile
                    });
                    bool botRight2 = GetTileSprite(x + 1, y, new TileBase[] {
                        dirtWithGrassBottomRightTile, dirtWithGrassBottomTile
                    });

                    bool botLeft1 = GetTileSprite(x, y - 1, new TileBase[] {
                        dirtWithGrassBottomLeftTile, dirtWithGrassLeftTile
                    });
                    bool botLeft2 = GetTileSprite(x - 1, y, new TileBase[] {
                        dirtWithGrassBottomLeftTile, dirtWithGrassBottomTile
                    });

                    if (topRight1 || topRight2)
                        tilemap.SetTile(pos, dirtWithSmallGrassTopRightTile);
                    else if (topLeft1 || topLeft2)
                        tilemap.SetTile(pos, dirtWithSmallGrassTopLeftTile);
                    else if (botRight1 || botRight2)
                        tilemap.SetTile(pos, dirtWithSmallGrassBottomRightTile);
                    else if (botLeft1 || botLeft2)
                        tilemap.SetTile(pos, dirtWithSmallGrassBottomLeftTile);
                }
                else if (map[x, y] == TileType.Rock &&
                    tilemap.GetTile(pos) == rockMiddleTile)
                {
                    bool topRight1 = GetTileSprite(x, y + 1, new TileBase[] {
                        rockWithGrassTopRightTile, rockWithGrassRightTile
                    });
                    bool topRight2 = GetTileSprite(x + 1, y, new TileBase[] {
                        rockWithGrassTopRightTile, rockWithGrassTopTile
                    });

                    bool topLeft1 = GetTileSprite(x, y + 1, new TileBase[] {
                        rockWithGrassTopLeftTile, rockWithGrassLeftTile
                    });
                    bool topLeft2 = GetTileSprite(x - 1, y, new TileBase[] {
                        rockWithGrassTopLeftTile, rockWithGrassTopTile
                    });

                    bool botRight1 = GetTileSprite(x, y - 1, new TileBase[] {
                        rockWithGrassBottomRightTile, rockWithGrassRightTile
                    });
                    bool botRight2 = GetTileSprite(x + 1, y, new TileBase[] {
                        rockWithGrassBottomRightTile, rockWithGrassBottomTile
                    });

                    bool botLeft1 = GetTileSprite(x, y - 1, new TileBase[] {
                        rockWithGrassBottomLeftTile, rockWithGrassLeftTile
                    });
                    bool botLeft2 = GetTileSprite(x - 1, y, new TileBase[] {
                        rockWithGrassBottomLeftTile, rockWithGrassBottomTile
                    });

                    bool tR1 = GetTileSprite(x, y + 1, new TileBase[] {
                        rockWithDirtTopRightTile, rockWithDirtRightTile
                    });
                    bool tR2 = GetTileSprite(x + 1, y, new TileBase[] {
                        rockWithDirtTopRightTile, rockWithDirtTopTile
                    });

                    bool tL1 = GetTileSprite(x, y + 1, new TileBase[] {
                        rockWithDirtTopLeftTile, rockWithDirtLeftTile
                    });
                    bool tL2 = GetTileSprite(x - 1, y, new TileBase[] {
                        rockWithDirtTopLeftTile, rockWithDirtTopTile
                    });

                    bool bR1 = GetTileSprite(x, y - 1, new TileBase[] {
                        rockWithDirtBottomRightTile, rockWithDirtRightTile
                    });
                    bool bR2 = GetTileSprite(x + 1, y, new TileBase[] {
                        rockWithDirtBottomRightTile, rockWithDirtBottomTile
                    });

                    bool bL1 = GetTileSprite(x, y - 1, new TileBase[] {
                        rockWithDirtBottomLeftTile, rockWithDirtLeftTile
                    });
                    bool bL2 = GetTileSprite(x - 1, y, new TileBase[] {
                        rockWithDirtBottomLeftTile, rockWithDirtBottomTile
                    });

                    if (topRight1 || topRight2)
                        tilemap.SetTile(pos, rockWithSmallGrassTopRightTile);
                    else if (topLeft1 || topLeft2)
                        tilemap.SetTile(pos, rockWithSmallGrassTopLeftTile);
                    else if (botRight1 || botRight2)
                        tilemap.SetTile(pos, rockWithSmallGrassBottomRightTile);
                    else if (botLeft1 || botLeft2)
                        tilemap.SetTile(pos, rockWithSmallGrassBottomLeftTile);
                    
                    if (tR1 || tR2)
                        tilemap.SetTile(pos, rockWithSmallDirtTopRightTile);
                    else if (tL1 || tL2)
                        tilemap.SetTile(pos, rockWithSmallDirtTopLeftTile);
                    else if (bR1 || bR2)
                        tilemap.SetTile(pos, rockWithSmallDirtBottomRightTile);
                    else if (bL1 || bL2)
                        tilemap.SetTile(pos, rockWithSmallDirtBottomLeftTile);
                }
                else if (map[x, y] == TileType.Sand &&
                    tilemap.GetTile(pos) == sandMiddleTile)
                {
                    bool topRight1 = GetTileSprite(x, y + 1, new TileBase[] {
                        sandWithGrassTopRightTile, sandWithGrassRightTile
                    });
                    bool topRight2 = GetTileSprite(x + 1, y, new TileBase[] {
                        sandWithGrassTopRightTile, sandWithGrassTopTile
                    });

                    bool topLeft1 = GetTileSprite(x, y + 1, new TileBase[] {
                        sandWithGrassTopLeftTile, sandWithGrassLeftTile
                    });
                    bool topLeft2 = GetTileSprite(x - 1, y, new TileBase[] {
                        sandWithGrassTopLeftTile, sandWithGrassTopTile
                    });

                    bool botRight1 = GetTileSprite(x, y - 1, new TileBase[] {
                        sandWithGrassBottomRightTile, sandWithGrassRightTile
                    });
                    bool botRight2 = GetTileSprite(x + 1, y, new TileBase[] {
                        sandWithGrassBottomRightTile, sandWithGrassBottomTile
                    });

                    bool botLeft1 = GetTileSprite(x, y - 1, new TileBase[] {
                        sandWithGrassBottomLeftTile, sandWithGrassLeftTile
                    });
                    bool botLeft2 = GetTileSprite(x - 1, y, new TileBase[] {
                        sandWithGrassBottomLeftTile, sandWithGrassBottomTile
                    });

                    if (topRight1 || topRight2)
                        tilemap.SetTile(pos, sandWithSmallGrassTopRightTile);
                    else if (topLeft1 || topLeft2)
                        tilemap.SetTile(pos, sandWithSmallGrassTopLeftTile);
                    else if (botRight1 || botRight2)
                        tilemap.SetTile(pos, sandWithSmallGrassBottomRightTile);
                    else if (botLeft1 || botLeft2)
                        tilemap.SetTile(pos, sandWithSmallGrassBottomLeftTile);

                    bool TR1 = GetTileSprite(x, y + 1, new TileBase[] {
                        sandWithDirtTopRightTile, sandWithDirtRightTile
                    });
                    bool TR2 = GetTileSprite(x + 1, y, new TileBase[] {
                        sandWithDirtTopRightTile, sandWithDirtTopTile
                    });
                    bool TL1 = GetTileSprite(x, y + 1, new TileBase[] {
                        sandWithDirtTopLeftTile, sandWithDirtLeftTile
                    });
                    bool TL2 = GetTileSprite(x - 1, y, new TileBase[] {
                        sandWithDirtTopLeftTile, sandWithDirtTopTile
                    });
                    bool BR1 = GetTileSprite(x, y - 1, new TileBase[] {
                        sandWithDirtBottomRightTile, sandWithDirtRightTile
                    });
                    bool BR2 = GetTileSprite(x + 1, y, new TileBase[] {
                        sandWithDirtBottomRightTile, sandWithDirtBottomTile
                    });
                    bool BL1 = GetTileSprite(x, y - 1, new TileBase[] {
                        sandWithDirtBottomLeftTile, sandWithDirtLeftTile
                    });
                    bool BL2 = GetTileSprite(x - 1, y, new TileBase[] {
                        sandWithDirtBottomLeftTile, sandWithDirtBottomTile
                    });

                    if (TR1 || TR2)
                        tilemap.SetTile(pos, sandWithSmallDirtTopRightTile);
                    else if (TL1 || TL2)
                        tilemap.SetTile(pos, sandWithSmallDirtTopLeftTile);
                    else if (BR1 || BR2)
                        tilemap.SetTile(pos, sandWithSmallDirtBottomRightTile);
                    else if (BL1 || BL2)
                        tilemap.SetTile(pos, sandWithSmallDirtBottomLeftTile);
                    
                }
                else if (map[x, y] == TileType.Water &&
                         tilemap.GetTile(pos) == waterMiddleTile)
                {
                    bool topRight1 = GetTileSprite(x, y + 1, new TileBase[] {
                        waterWithGrassTopRightTile, waterWithGrassRightTile
                    });
                    bool topRight2 = GetTileSprite(x + 1, y, new TileBase[] {
                        waterWithGrassTopRightTile, waterWithGrassTopTile
                    });

                    bool topLeft1 = GetTileSprite(x, y + 1, new TileBase[] {
                        waterWithGrassTopLeftTile, waterWithGrassLeftTile
                    });
                    bool topLeft2 = GetTileSprite(x - 1, y, new TileBase[] {
                        waterWithGrassTopLeftTile, waterWithGrassTopTile
                    });

                    bool botRight1 = GetTileSprite(x, y - 1, new TileBase[] {
                        waterWithGrassBottomRightTile, waterWithGrassRightTile
                    });
                    bool botRight2 = GetTileSprite(x + 1, y, new TileBase[] {
                        waterWithGrassBottomRightTile, waterWithGrassBottomTile
                    });

                    bool botLeft1 = GetTileSprite(x, y - 1, new TileBase[] {
                        waterWithGrassBottomLeftTile, waterWithGrassLeftTile
                    });
                    bool botLeft2 = GetTileSprite(x - 1, y, new TileBase[] {
                        waterWithGrassBottomLeftTile, waterWithGrassBottomTile
                    });
                    
                    // Sand
                    bool tR1 = GetTileSprite(x, y + 1, new TileBase[] {
                        sandWithWaterTopRightTile, sandWithWaterRightTile
                    });
                    bool tR2 = GetTileSprite(x + 1, y, new TileBase[] {
                        sandWithWaterTopRightTile, sandWithWaterTopTile
                    });

                    bool tL1 = GetTileSprite(x, y + 1, new TileBase[] {
                        sandWithWaterTopLeftTile, sandWithWaterLeftTile
                    });
                    bool tL2 = GetTileSprite(x - 1, y, new TileBase[] {
                        sandWithWaterTopLeftTile, sandWithWaterTopTile
                    });

                    bool bR1 = GetTileSprite(x, y - 1, new TileBase[] {
                        sandWithWaterBottomRightTile, sandWithWaterRightTile
                    });
                    bool bR2 = GetTileSprite(x + 1, y, new TileBase[] {
                        sandWithWaterBottomRightTile, sandWithWaterBottomTile
                    });

                    bool bL1 = GetTileSprite(x, y - 1, new TileBase[] {
                        sandWithWaterBottomLeftTile, sandWithWaterLeftTile
                    });
                    bool bL2 = GetTileSprite(x - 1, y, new TileBase[] {
                        sandWithWaterBottomLeftTile, sandWithWaterBottomTile
                    });

                    // Rock
                    bool ttR1 = GetTileSprite(x, y + 1, new TileBase[] {
                        rockWithWaterTopRightTile, rockWithWaterRightTile
                    });
                    bool ttR2 = GetTileSprite(x + 1, y, new TileBase[] {
                        rockWithWaterTopRightTile, rockWithWaterTopTile
                    });

                    bool ttL1 = GetTileSprite(x, y + 1, new TileBase[] {
                        rockWithWaterTopLeftTile, rockWithWaterLeftTile
                    });
                    bool ttL2 = GetTileSprite(x - 1, y, new TileBase[] {
                        rockWithWaterTopLeftTile, rockWithWaterTopTile
                    });

                    bool bbR1 = GetTileSprite(x, y - 1, new TileBase[] {
                        rockWithWaterBottomRightTile, rockWithWaterRightTile
                    });
                    bool bbR2 = GetTileSprite(x + 1, y, new TileBase[] {
                        rockWithWaterBottomRightTile, rockWithWaterBottomTile
                    });

                    bool bbL1 = GetTileSprite(x, y - 1, new TileBase[] {
                        rockWithWaterBottomLeftTile, rockWithWaterLeftTile
                    });
                    bool bbL2 = GetTileSprite(x - 1, y, new TileBase[] {
                        rockWithWaterBottomLeftTile, rockWithWaterBottomTile
                    });

                    // Dirt
                    bool TR1 = GetTileSprite(x, y + 1, new TileBase[] {
                        dirtWithWaterTopRightTile, dirtWithWaterRightTile
                    });
                    bool TR2 = GetTileSprite(x + 1, y, new TileBase[] {
                        dirtWithWaterTopRightTile, dirtWithWaterTopTile
                    });

                    bool TL1 = GetTileSprite(x, y + 1, new TileBase[] {
                        dirtWithWaterTopLeftTile, dirtWithWaterLeftTile
                    });
                    bool TL2 = GetTileSprite(x - 1, y, new TileBase[] {
                        dirtWithWaterTopLeftTile, dirtWithWaterTopTile
                    });

                    bool BR1 = GetTileSprite(x, y - 1, new TileBase[] {
                        dirtWithWaterBottomRightTile, dirtWithWaterRightTile
                    });
                    bool BR2 = GetTileSprite(x + 1, y, new TileBase[] {
                        dirtWithWaterBottomRightTile, dirtWithWaterBottomTile
                    });

                    bool BL1 = GetTileSprite(x, y - 1, new TileBase[] {
                        dirtWithWaterBottomLeftTile, dirtWithWaterLeftTile
                    });
                    bool BL2 = GetTileSprite(x - 1, y, new TileBase[] {
                        dirtWithWaterBottomLeftTile, dirtWithWaterBottomTile
                    });

                    if (topRight1 || topRight2)
                        tilemap.SetTile(pos, waterWithSmallGrassTopRightTile);
                    else if (topLeft1 || topLeft2)
                        tilemap.SetTile(pos, waterWithSmallGrassTopLeftTile);
                    else if (botRight1 || botRight2)
                        tilemap.SetTile(pos, waterWithSmallGrassBottomRightTile);
                    else if (botLeft1 || botLeft2)
                        tilemap.SetTile(pos, waterWithSmallGrassBottomLeftTile);

                    if (tR1 || tR2)
                        tilemap.SetTile(pos, waterWithSmallSandTopRightTile);
                    else if (tL1 || tL2)
                        tilemap.SetTile(pos, waterWithSmallSandTopLeftTile);
                    else if (bR1 || bR2)
                        tilemap.SetTile(pos, waterWithSmallSandBottomRightTile);
                    else if (bL1 || bL2)
                        tilemap.SetTile(pos, waterWithSmallSandBottomLeftTile);

                    if (ttR1 || ttR2)
                        tilemap.SetTile(pos, waterWithSmallRockTopRightTile);
                    else if (ttL1 || ttL2)
                        tilemap.SetTile(pos, waterWithSmallRockTopLeftTile);
                    else if (bbR1 || bbR2)
                        tilemap.SetTile(pos, waterWithSmallRockBottomRightTile);
                    else if (bbL1 || bbL2)
                        tilemap.SetTile(pos, waterWithSmallRockBottomLeftTile);
                    
                    if (TR1 || TR2)
                        tilemap.SetTile(pos, waterWithSmallDirtTopRightTile);
                    else if (TL1 || TL2)
                        tilemap.SetTile(pos, waterWithSmallDirtTopLeftTile);
                    else if (BR1 || BR2)
                        tilemap.SetTile(pos, waterWithSmallDirtBottomRightTile);
                    else if (BL1 || BL2)
                        tilemap.SetTile(pos, waterWithSmallDirtBottomLeftTile);
                }
            }
        }
    }

    void GetConnectTile()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);

                if (map[x, y] == TileType.Water)
                {
                    if (tilemap.GetTile(pos) == waterWithGrassTopLeftTile || tilemap.GetTile(pos) == dirtWithWaterTopLeftTile)
                    {
                        bool top = GetTileSprite(x, y + 1, new TileBase[] {
                            dirtWithGrassLeftTile, dirtWithSmallGrassBottomLeftTile, dirtWithGrassTopLeftTile
                        });
                        bool right = GetTileSprite(x + 1, y, new TileBase[] {
                            dirtWithWaterTopTile, waterWithSmallDirtTopLeftTile, dirtWithWaterTopRightTile,
                        });
                        bool bottom = GetTileSprite(x, y - 1, new TileBase[] {
                            waterWithGrassLeftTile, waterWithSmallGrassTopLeftTile, waterWithGrassBottomLeftTile
                        });
                        bool left2 = GetTileSprite(x - 1, y, new TileBase[] {
                            dirtWithGrassTopTile, dirtWithSmallGrassTopRightTile, dirtWithGrassTopLeftTile
                        });
                        bool right2 = GetTileSprite(x + 1, y, new TileBase[] {
                            waterWithGrassTopTile, waterWithSmallGrassTopLeftTile, waterWithGrassTopRightTile
                        });
                        bool bottom2 = GetTileSprite(x, y - 1, new TileBase[] {
                            dirtWithWaterLeftTile, waterWithSmallDirtTopLeftTile, dirtWithGrassBottomLeftTile
                        });
                        
                        if (top && right && bottom)
                            tilemap.SetTile(pos, dirtWithGrassTopLeftGrassLeftTile);
                        if (left2 && right2 && bottom2)
                            tilemap.SetTile(pos, dirtWithGrassTopLeftGrassTopTile);
                    }
                    if (tilemap.GetTile(pos) == waterWithGrassTopTile || tilemap.GetTile(pos) == dirtWithWaterTopTile)
                    {
                        bool top = GetTileSprite(x, y + 1, new TileBase[] {
                            dirtWithGrassLeftTile, dirtWithSmallGrassBottomLeftTile, dirtWithGrassTopLeftTile
                        });
                        bool left = GetTileSprite(x - 1, y, new TileBase[] {
                            waterWithGrassTopTile, waterWithSmallGrassTopRightTile, waterWithGrassTopLeftTile
                        });
                        bool right = GetTileSprite(x + 1, y, new TileBase[] {
                            dirtWithWaterTopTile, waterWithSmallDirtTopLeftTile, dirtWithWaterTopRightTile, 
                        });
                        bool top2 = GetTileSprite(x, y + 1, new TileBase[] {
                            dirtWithGrassRightTile, dirtWithSmallGrassBottomRightTile, dirtWithGrassTopRightTile
                        });
                        bool left2 = GetTileSprite(x - 1, y, new TileBase[] {
                            dirtWithWaterTopTile, waterWithSmallDirtTopRightTile, dirtWithWaterTopLeftTile
                        });
                        bool right2 = GetTileSprite(x + 1, y, new TileBase[] {
                            waterWithGrassTopTile, waterWithSmallGrassTopLeftTile, waterWithGrassTopRightTile
                        });
                        
                        if (top && left && right)
                            tilemap.SetTile(pos, dirtWithGrassTopSmallGrassLeftTile);
                        if (top2 && left2 && right2)
                            tilemap.SetTile(pos, dirtWithGrassTopSmallGrassRightTile);
                    }
                    if (tilemap.GetTile(pos) == waterWithGrassTopRightTile || tilemap.GetTile(pos) == dirtWithWaterTopRightTile)
                    {
                        bool top = GetTileSprite(x, y + 1, new TileBase[] {
                            dirtWithGrassRightTile, dirtWithSmallGrassBottomRightTile, dirtWithGrassTopRightTile
                        });
                        bool left = GetTileSprite(x - 1, y, new TileBase[] {
                            dirtWithWaterTopTile, waterWithSmallDirtTopRightTile, dirtWithWaterTopLeftTile
                        });
                        bool bottom = GetTileSprite(x, y - 1, new TileBase[] {
                            waterWithGrassRightTile, waterWithSmallGrassTopRightTile, waterWithGrassBottomRightTile
                        });
                        bool left2 = GetTileSprite(x - 1, y, new TileBase[] {
                            waterWithSmallGrassTopRightTile, waterWithGrassTopTile, waterWithGrassTopLeftTile
                        });
                        bool right2 = GetTileSprite(x + 1, y, new TileBase[] {
                            dirtWithSmallGrassTopLeftTile, dirtWithGrassTopTile, dirtWithGrassTopRightTile
                        });
                        bool bottom2 = GetTileSprite(x, y - 1, new TileBase[] {
                            waterWithSmallDirtTopRightTile, dirtWithWaterRightTile, dirtWithWaterTopRightTile
                        });

                        if (top && left && bottom)
                            tilemap.SetTile(pos, dirtWithGrassTopRightGrassRightTile);
                        if (left2 && right2 && bottom2)
                            tilemap.SetTile(pos, dirtWithGrassTopRightGrassTopTile);
                    }
                    if (tilemap.GetTile(pos) == waterWithGrassLeftTile || tilemap.GetTile(pos) == dirtWithWaterLeftTile)
                    {
                        bool top = GetTileSprite(x, y + 1, new TileBase[] {
                            waterWithGrassLeftTile, waterWithSmallGrassBottomLeftTile, waterWithGrassTopLeftTile
                        });
                        bool left = GetTileSprite(x - 1, y, new TileBase[] {
                            dirtWithGrassTopTile, dirtWithSmallGrassTopRightTile, dirtWithGrassTopRightTile
                        });
                        bool bottom = GetTileSprite(x, y - 1, new TileBase[] {
                            dirtWithWaterLeftTile, waterWithSmallDirtTopLeftTile ,dirtWithWaterTopLeftTile
                        });

                        bool top2 = GetTileSprite(x, y + 1, new TileBase[] {
                            dirtWithWaterLeftTile, waterWithSmallDirtBottomLeftTile, dirtWithWaterTopLeftTile
                        });
                        bool left2 = GetTileSprite(x - 1, y, new TileBase[] {
                            dirtWithGrassBottomTile, dirtWithSmallGrassBottomRightTile, dirtWithGrassBottomLeftTile
                        });
                        bool bottom2 = GetTileSprite(x, y - 1, new TileBase[] {
                            waterWithGrassLeftTile, waterWithSmallGrassBottomLeftTile, waterWithGrassBottomLeftTile
                        });

                        if (top && left && bottom)
                            tilemap.SetTile(pos, dirtWithGrassLeftSmallGrassTopTile);

                        if (top2 && left2 && bottom2)
                            tilemap.SetTile(pos, dirtWithGrassLeftSmallGrassBottomTile);
                    }
                    if (tilemap.GetTile(pos) == waterWithGrassRightTile || tilemap.GetTile(pos) == dirtWithWaterRightTile)
                    {
                        bool top = GetTileSprite(x, y + 1, new TileBase[] {
                            waterWithGrassRightTile, waterWithSmallGrassBottomRightTile, waterWithGrassTopRightTile
                        });
                        bool right = GetTileSprite(x + 1, y, new TileBase[] {
                            dirtWithGrassTopTile, dirtWithSmallGrassTopLeftTile, dirtWithGrassTopRightTile
                        });
                        bool bottom = GetTileSprite(x, y - 1, new TileBase[] {
                            dirtWithWaterRightTile, waterWithSmallDirtTopRightTile, dirtWithWaterBottomRightTile
                        });

                        bool top2 = GetTileSprite(x, y + 1, new TileBase[] {
                            dirtWithWaterRightTile, waterWithSmallDirtBottomRightTile, dirtWithWaterTopRightTile
                        });
                        bool right2 = GetTileSprite(x + 1, y, new TileBase[] {
                            dirtWithGrassBottomTile, waterWithSmallDirtBottomRightTile, dirtWithGrassBottomRightTile
                        });
                        bool bottom2 = GetTileSprite(x, y - 1, new TileBase[] {
                            waterWithGrassRightTile, waterWithSmallGrassTopRightTile, waterWithGrassBottomRightTile
                        });

                        if (top && right && bottom)
                            tilemap.SetTile(pos, dirtWithGrassRightSmallGrassTopTile);

                        if (top2 && right2 && bottom2)
                            tilemap.SetTile(pos, dirtWithGrassRightSmallGrassBottomTile);
                    }
                    if (tilemap.GetTile(pos) == waterWithGrassBottomLeftTile || tilemap.GetTile(pos) == dirtWithWaterBottomLeftTile)
                    {
                        bool top = GetTileSprite(x, y + 1, new TileBase[] {
                            waterWithGrassLeftTile, waterWithSmallGrassBottomLeftTile, dirtWithGrassTopLeftTile
                        });
                        bool right = GetTileSprite(x + 1, y, new TileBase[] {
                            dirtWithWaterBottomTile, waterWithSmallDirtBottomLeftTile, dirtWithWaterBottomRightTile
                        });
                        bool bottom = GetTileSprite(x, y - 1, new TileBase[] {
                            dirtWithGrassLeftTile, dirtWithSmallGrassTopLeftTile, dirtWithGrassBottomLeftTile
                        });
                        bool top2 = GetTileSprite(x, y + 1, new TileBase[] {
                            dirtWithWaterLeftTile, waterWithSmallDirtBottomLeftTile, dirtWithWaterTopLeftTile
                        });
                        bool left2 = GetTileSprite(x - 1, y, new TileBase[] {
                            dirtWithGrassBottomTile, dirtWithSmallGrassBottomRightTile, dirtWithGrassBottomLeftTile
                        });
                        bool right2 = GetTileSprite(x + 1, y, new TileBase[] {
                            waterWithGrassBottomTile, waterWithSmallGrassBottomLeftTile, waterWithGrassBottomRightTile
                        });

                        if (top && right && bottom)
                            tilemap.SetTile(pos, dirtWithGrassBottomLeftGrassLeftTile);
                        if (top2 && left2 && right2)
                            tilemap.SetTile(pos, dirtWithGrassBottomLeftGrassBottomTile);

                    }
                    if (tilemap.GetTile(pos) == waterWithGrassBottomTile || tilemap.GetTile(pos) == dirtWithWaterBottomTile)
                    {
                        bool left = GetTileSprite(x - 1, y, new TileBase[] {
                            waterWithGrassBottomTile, waterWithSmallGrassBottomRightTile, waterWithGrassBottomLeftTile
                        });
                        bool right = GetTileSprite(x + 1, y, new TileBase[] {
                            dirtWithWaterBottomTile, waterWithSmallDirtBottomLeftTile, dirtWithWaterBottomRightTile
                        });
                        bool bottom = GetTileSprite(x, y - 1, new TileBase[] {
                            dirtWithGrassLeftTile, dirtWithSmallGrassTopLeftTile, dirtWithGrassBottomLeftTile
                        });
                        bool left2 = GetTileSprite(x - 1, y, new TileBase[] {
                            dirtWithWaterBottomTile, waterWithSmallDirtBottomRightTile, dirtWithWaterBottomLeftTile
                        });
                        bool right2 = GetTileSprite(x + 1, y, new TileBase[] {
                            waterWithGrassBottomTile, waterWithSmallGrassBottomLeftTile, waterWithGrassBottomRightTile
                        });
                        bool bottom2 = GetTileSprite(x, y - 1, new TileBase[] {
                            dirtWithGrassRightTile, dirtWithSmallGrassTopRightTile, dirtWithGrassBottomRightTile
                        });

                        if (left && right && bottom)
                            tilemap.SetTile(pos, dirtWithGrassBottomSmallGrassLeftTile);
                        if (left2 && right2 && bottom2)
                            tilemap.SetTile(pos, dirtWithGrassBottomSmallGrassRightTile);
                    }
                    if (tilemap.GetTile(pos) == waterWithGrassBottomRightTile || tilemap.GetTile(pos) == dirtWithWaterBottomRightTile)
                    {
                        bool top = GetTileSprite(x, y + 1, new TileBase[] {
                            waterWithGrassRightTile, waterWithSmallGrassBottomRightTile, waterWithGrassTopRightTile
                        });
                        bool bottom = GetTileSprite(x, y - 1, new TileBase[] {
                            dirtWithGrassRightTile, dirtWithSmallGrassTopRightTile, dirtWithGrassBottomRightTile
                        });
                        bool left = GetTileSprite(x - 1, y, new TileBase[] {
                            dirtWithWaterBottomTile, waterWithSmallDirtBottomRightTile, dirtWithWaterBottomLeftTile
                        });
                        bool top2 = GetTileSprite(x, y + 1, new TileBase[] {
                            dirtWithWaterRightTile, waterWithSmallDirtBottomRightTile, dirtWithWaterTopRightTile
                        });
                        bool left2 = GetTileSprite(x - 1, y, new TileBase[] {
                            dirtWithWaterBottomTile, waterWithSmallGrassBottomRightTile, dirtWithWaterBottomLeftTile
                        });
                        bool right2 = GetTileSprite(x + 1, y, new TileBase[] {
                            dirtWithGrassRightTile, dirtWithSmallGrassBottomLeftTile, dirtWithGrassBottomRightTile
                        });

                        if (top && bottom && left)
                            tilemap.SetTile(pos, dirtWithGrassBottomRightGrassRightTile);
                        if (top2 && left2 && right2)
                            tilemap.SetTile(pos, dirtWithGrassBottomRightGrassBottomTile);
                    }
                }
            }
        }
    }

    public bool GetTileSprite(int x, int y, TileBase[] check)
    {
        if (x < 0 || x >= width || y < 0 || y >= height)
            return false;

        TileBase tile = tilemap.GetTile(new Vector3Int(x, y, 0));
        return check.Contains(tile);
    }

    // ==================================================
    TileBase GetWaterTile(int x, int y)
    {
        bool waterTop = IsTileType(x, y + 1, TileType.Water);
        bool waterBottom = IsTileType(x, y - 1, TileType.Water);
        bool waterLeft = IsTileType(x - 1, y, TileType.Water);
        bool waterRight = IsTileType(x + 1, y, TileType.Water);

        bool grassTop = IsTileType(x, y + 1, TileType.Grass);
        bool grassBottom = IsTileType(x, y - 1, TileType.Grass);
        bool grassLeft = IsTileType(x - 1, y, TileType.Grass);
        bool grassRight = IsTileType(x + 1, y, TileType.Grass);

        bool sandTop = IsTileType(x, y + 1, TileType.Sand);
        bool sandBottom = IsTileType(x, y - 1, TileType.Sand);
        bool sandLeft = IsTileType(x - 1, y, TileType.Sand);
        bool sandRight = IsTileType(x + 1, y, TileType.Sand); 

        bool dirtTop = IsTileType(x, y + 1, TileType.Dirt);
        bool dirtBottom = IsTileType(x, y - 1, TileType.Dirt);
        bool dirtLeft = IsTileType(x - 1, y, TileType.Dirt);
        bool dirtRight = IsTileType(x + 1, y, TileType.Dirt); 

        bool rockTop = IsTileType(x, y + 1, TileType.Rock);
        bool rockBottom = IsTileType(x, y - 1, TileType.Rock);
        bool rockLeft = IsTileType(x - 1, y, TileType.Rock);
        bool rockRight = IsTileType(x + 1, y, TileType.Rock);

        if ((waterBottom || waterLeft) 
            && (grassRight || sandRight || dirtRight || rockRight) 
            && (grassTop || sandTop || dirtTop || rockTop) 
            && ((sandRight != sandTop) || (!sandRight && !sandTop)) 
            && ((dirtRight != dirtTop) || (!dirtRight && !dirtTop))
            && ((rockRight != rockTop) || (!rockRight && !rockTop))
            ) return waterWithGrassTopRightTile;
        if ((waterTop || waterRight) 
            && (grassLeft || sandLeft || dirtLeft || rockLeft) 
            && (grassTop || sandTop || dirtTop || rockTop) 
            && ((sandLeft != sandTop) || (!sandLeft && !sandTop)) 
            && ((dirtLeft != dirtTop) || (!dirtLeft && !dirtTop))
            && ((rockLeft != rockTop) || (!rockLeft && !rockTop))
            ) return waterWithGrassTopLeftTile;
        if ((waterTop || waterLeft) 
            && (grassRight || sandRight || dirtRight || rockRight) 
            && (grassBottom || sandBottom || dirtBottom || rockBottom) 
            && ((sandRight != sandBottom) || (!sandRight && !sandBottom)) 
            && ((dirtRight != dirtBottom) || (!dirtRight && !dirtBottom))
            && ((rockRight != rockBottom) || (!rockRight && !rockBottom))
            ) return waterWithGrassBottomRightTile;
        if ((waterTop || waterRight) 
            && (grassLeft || sandLeft || dirtLeft || rockLeft) 
            && (grassBottom || sandBottom || dirtBottom || rockBottom) 
            && ((sandLeft != sandBottom) || (!sandLeft && !sandBottom)) 
            && ((dirtLeft != dirtBottom) || (!dirtLeft && !dirtBottom))
            && ((rockLeft != rockBottom) || (!rockLeft && !rockBottom))
            ) return waterWithGrassBottomLeftTile;
        if (waterBottom && grassTop) return waterWithGrassTopTile;
        if (waterTop && grassBottom) return waterWithGrassBottomTile;
        if (waterRight && grassLeft) return waterWithGrassLeftTile;
        if (waterLeft && grassRight) return waterWithGrassRightTile;

        if ((waterBottom || waterLeft) && sandRight && sandTop) return sandWithWaterTopRightTile;
        if ((waterTop || waterRight) && sandLeft && sandTop) return sandWithWaterTopLeftTile;
        if ((waterTop || waterLeft) && sandRight && sandBottom) return sandWithWaterBottomRightTile;
        if ((waterTop || waterRight) && sandLeft && sandBottom) return sandWithWaterBottomLeftTile;
        if (waterBottom && sandTop) return sandWithWaterTopTile;
        if (waterTop && sandBottom) return sandWithWaterBottomTile;
        if (waterRight && sandLeft) return sandWithWaterLeftTile;
        if (waterLeft && sandRight) return sandWithWaterRightTile;

        if ((waterBottom || waterLeft) && dirtRight && dirtTop) return dirtWithWaterTopRightTile;
        if ((waterTop || waterRight) && dirtLeft && dirtTop) return dirtWithWaterTopLeftTile;
        if ((waterTop || waterLeft) && dirtRight && dirtBottom) return dirtWithWaterBottomRightTile;
        if ((waterTop || waterRight) && dirtLeft && dirtBottom) return dirtWithWaterBottomLeftTile;
        if (waterBottom && dirtTop) return dirtWithWaterTopTile;
        if (waterTop && dirtBottom) return dirtWithWaterBottomTile;
        if (waterRight && dirtLeft) return dirtWithWaterLeftTile;
        if (waterLeft && dirtRight) return dirtWithWaterRightTile;

        if ((waterBottom || waterLeft) && rockRight && rockTop) return rockWithWaterTopRightTile;
        if ((waterTop || waterRight) && rockLeft && rockTop) return rockWithWaterTopLeftTile;
        if ((waterTop || waterLeft) && rockRight && rockBottom) return rockWithWaterBottomRightTile;
        if ((waterTop || waterRight) && rockLeft && rockBottom) return rockWithWaterBottomLeftTile;
        if (waterBottom && rockTop) return rockWithWaterTopTile;
        if (waterTop && rockBottom) return rockWithWaterBottomTile;
        if (waterRight && rockLeft) return rockWithWaterLeftTile;
        if (waterLeft && rockRight) return rockWithWaterRightTile;

        return waterMiddleTile;
    }

    TileBase GetDirtTile(int x, int y)
    {
        bool dirtTop = IsTileType(x, y + 1, TileType.Dirt);
        bool dirtBottom = IsTileType(x, y - 1, TileType.Dirt);
        bool dirtLeft = IsTileType(x - 1, y, TileType.Dirt);
        bool dirtRight = IsTileType(x + 1, y, TileType.Dirt);

        bool grassTop = IsTileType(x, y + 1, TileType.Grass);
        bool grassBottom = IsTileType(x, y - 1, TileType.Grass);
        bool grassLeft = IsTileType(x - 1, y, TileType.Grass);
        bool grassRight = IsTileType(x + 1, y, TileType.Grass);

        bool waterTop = IsTileType(x, y + 1, TileType.Water);
        bool waterBottom = IsTileType(x, y - 1, TileType.Water);
        bool waterLeft = IsTileType(x - 1, y, TileType.Water);
        bool waterRight = IsTileType(x + 1, y, TileType.Water);

        if ((dirtBottom || dirtLeft) && grassRight && grassTop) return dirtWithGrassTopRightTile;
        if ((dirtBottom || dirtRight) && grassLeft && grassTop) return dirtWithGrassTopLeftTile;
        if ((dirtTop || dirtLeft) && grassRight && grassBottom) return dirtWithGrassBottomRightTile;
        if ((dirtTop || dirtRight) && grassLeft && grassBottom) return dirtWithGrassBottomLeftTile;
        if ((dirtBottom || waterBottom) && grassTop) return dirtWithGrassTopTile;
        if ((dirtTop || waterTop) && grassBottom) return dirtWithGrassBottomTile;
        if ((dirtRight || waterRight) && grassLeft) return dirtWithGrassLeftTile;
        if ((dirtLeft || waterLeft) && grassRight) return dirtWithGrassRightTile;

        return dirtMiddleTile;
    }

    TileBase GetDepthWaterTile(int x, int y)
    {
        bool waterTop = IsTileType(x, y + 1, TileType.Water);
        bool waterBottom = IsTileType(x, y - 1, TileType.Water);
        bool waterLeft = IsTileType(x - 1, y, TileType.Water);
        bool waterRight = IsTileType(x + 1, y, TileType.Water);

        bool waterTopLeft = IsTileType(x - 1, y + 1, TileType.Water);
        bool waterTopRight = IsTileType(x + 1, y + 1, TileType.Water);
        bool waterBottomLeft = IsTileType(x - 1, y - 1, TileType.Water);
        bool waterBottomRight = IsTileType(x + 1, y - 1, TileType.Water);

        bool depthTop = IsTileType(x, y + 1, TileType.WaterDeep);
        bool depthBottom = IsTileType(x, y - 1, TileType.WaterDeep);
        bool depthLeft = IsTileType(x - 1, y, TileType.WaterDeep);
        bool depthRight = IsTileType(x + 1, y, TileType.WaterDeep);

        if (depthTop && depthBottom && depthLeft && depthRight)
        {
            if (waterBottomRight) return waterWithBighDepthWaterTopLeftTile;
            if (waterBottomLeft) return waterWithBigDepthWaterTopRightTile;
            if (waterTopRight) return waterWithBigDepthWaterBottomLeftTile;
            if (waterTopLeft) return waterWithBigDepthWaterBottomRightTile;
        }
        
        if (waterTop && waterLeft && depthRight && depthBottom) return waterWithDepthWaterTopLeftTile;
        if (waterTop && waterRight && depthLeft && depthBottom) return waterWithDepthWaterTopRightTile;
        if (waterBottom && waterLeft && depthRight && depthTop) return waterWithDepthWaterBottomLeftTile;
        if (waterBottom && waterRight && depthLeft && depthTop) return waterWithDepthWaterBottomRightTile;
        if (waterTop && depthBottom) return waterWithDepthWaterTopTile;
        if (waterBottom && depthTop) return waterWithDepthWaterBottomTile;
        if (waterLeft && depthRight) return waterWithDepthWaterLeftTile;
        if (waterRight && depthLeft) return waterWithDepthWaterRightTile;

        return depthWaterMiddleTile;
    }

    TileBase GetRockTile(int x, int y)
    {
        bool rockTop = IsTileType(x, y + 1, TileType.Rock);
        bool rockBottom = IsTileType(x, y - 1, TileType.Rock);
        bool rockLeft = IsTileType(x - 1, y, TileType.Rock);
        bool rockRight = IsTileType(x + 1, y, TileType.Rock);

        bool waterTop = IsTileType(x, y + 1, TileType.Water);
        bool waterBottom = IsTileType(x, y - 1, TileType.Water);
        bool waterLeft = IsTileType(x - 1, y, TileType.Water);
        bool waterRight = IsTileType(x + 1, y, TileType.Water);

        bool grassTop = IsTileType(x, y + 1, TileType.Grass);
        bool grassBottom = IsTileType(x, y - 1, TileType.Grass);
        bool grassLeft = IsTileType(x - 1, y, TileType.Grass);
        bool grassRight = IsTileType(x + 1, y, TileType.Grass);

        bool dirtTop = IsTileType(x, y + 1, TileType.Dirt);
        bool dirtBottom = IsTileType(x, y - 1, TileType.Dirt);
        bool dirtLeft = IsTileType(x - 1, y, TileType.Dirt);
        bool dirtRight = IsTileType(x + 1, y, TileType.Dirt);

        if ((rockBottom || rockLeft) && grassRight && grassTop) return rockWithGrassTopRightTile;
        if ((rockBottom || rockRight) && grassLeft && grassTop) return rockWithGrassTopLeftTile;
        if ((rockTop || rockLeft) && grassRight && grassBottom) return rockWithGrassBottomRightTile;
        if ((rockTop || rockRight) && grassLeft && grassBottom) return rockWithGrassBottomLeftTile;
        if ((rockBottom || waterBottom) && grassTop) return rockWithGrassTopTile;
        if ((rockTop || waterTop) && grassBottom) return rockWithGrassBottomTile;
        if ((rockRight || waterRight) && grassLeft) return rockWithGrassLeftTile;
        if ((rockLeft || waterLeft) && grassRight) return rockWithGrassRightTile;

        if ((rockBottom || rockLeft) && dirtRight && dirtTop) return rockWithDirtTopRightTile;
        if ((rockBottom || rockRight) && dirtLeft && dirtTop) return rockWithDirtTopLeftTile;
        if ((rockTop || rockLeft) && dirtRight && dirtBottom) return rockWithDirtBottomRightTile;
        if ((rockTop || rockRight) && dirtLeft && dirtBottom) return rockWithDirtBottomLeftTile;
        if ((rockBottom || waterBottom) && dirtTop) return rockWithDirtTopTile;
        if ((rockTop || waterTop) && dirtBottom) return rockWithDirtBottomTile;
        if ((rockRight || waterRight) && dirtLeft) return rockWithDirtLeftTile;
        if ((rockLeft || waterLeft) && dirtRight) return rockWithDirtRightTile;

        return rockMiddleTile;
    }

    TileBase GetSandTile(int x, int y)
    {
        bool sandTop = IsTileType(x, y + 1, TileType.Sand);
        bool sandBottom = IsTileType(x, y - 1, TileType.Sand);
        bool sandLeft = IsTileType(x - 1, y, TileType.Sand);
        bool sandRight = IsTileType(x + 1, y, TileType.Sand);

        bool grassTop = IsTileType(x, y + 1, TileType.Grass);
        bool grassBottom = IsTileType(x, y - 1, TileType.Grass);
        bool grassLeft = IsTileType(x - 1, y, TileType.Grass);
        bool grassRight = IsTileType(x + 1, y, TileType.Grass);

        bool dirtTop = IsTileType(x, y + 1, TileType.Dirt);
        bool dirtBottom = IsTileType(x, y - 1, TileType.Dirt);
        bool dirtLeft = IsTileType(x - 1, y, TileType.Dirt);
        bool dirtRight = IsTileType(x + 1, y, TileType.Dirt);

        bool waterTop = IsTileType(x, y + 1, TileType.Water);
        bool waterBottom = IsTileType(x, y - 1, TileType.Water);
        bool waterLeft = IsTileType(x - 1, y, TileType.Water);
        bool waterRight = IsTileType(x + 1, y, TileType.Water);

        if ((sandBottom || sandLeft) && grassRight && grassTop) return sandWithGrassTopRightTile;
        if ((sandBottom || sandRight) && grassLeft && grassTop) return sandWithGrassTopLeftTile;
        if ((sandTop || sandLeft) && grassRight && grassBottom) return sandWithGrassBottomRightTile;
        if ((sandTop || sandRight) && grassLeft && grassBottom) return sandWithGrassBottomLeftTile;
        if ((sandBottom || waterBottom) && grassTop) return sandWithGrassTopTile;
        if ((sandTop || waterTop) && grassBottom) return sandWithGrassBottomTile;
        if ((sandRight || waterRight) && grassLeft) return sandWithGrassLeftTile;
        if ((sandLeft || waterLeft) && grassRight) return sandWithGrassRightTile;

        if ((sandBottom || sandLeft) && dirtRight && dirtTop) return sandWithDirtTopRightTile;
        if ((sandBottom || sandRight) && dirtLeft && dirtTop) return sandWithDirtTopLeftTile;
        if ((sandTop || sandLeft) && dirtRight && dirtBottom) return sandWithDirtBottomRightTile;
        if ((sandTop || sandRight) && dirtLeft && dirtBottom) return sandWithDirtBottomLeftTile;
        if ((sandBottom || waterBottom) && dirtTop) return sandWithDirtTopTile;
        if ((sandTop || waterTop) && dirtBottom) return sandWithDirtBottomTile;
        if ((sandRight || waterRight) && dirtLeft) return sandWithDirtLeftTile;
        if ((sandLeft || waterLeft) && dirtRight) return sandWithDirtRightTile;

        return sandMiddleTile;
    }

    bool IsTileType(int x, int y, TileType type)
    {
        if (x < 0 || x >= width || y < 0 || y >= height)
            return false;

        return map[x, y] == type;
    }

    void RemoveLonelyTiles(int num)
    {
        for (int i = 0; i < num; i++)
        {
            TileType[,] newMap = (TileType[,])map.Clone();

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    TileType type = map[x, y];

                    int same = 0;
                    if (IsTileType(x + 1, y, type)) same++;
                    if (IsTileType(x - 1, y, type)) same++;
                    if (IsTileType(x, y + 1, type)) same++;
                    if (IsTileType(x, y - 1, type)) same++;

                    if (same <= 1)
                        newMap[x, y] = TileType.Grass;
                }
            }

            map = newMap;
        }
    }

    #endregion
    
    #region OBJECT GENERATE
    void SpawnObjects()
    {
        if (!generateObjects) return;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (map[x, y] == TileType.WaterDeep || !GetTileSprite(x, y, new TileBase[] {grassMiddleTile, dirtMiddleTile, sandMiddleTile, rockMiddleTile, waterMiddleTile}))
                    continue;

                int b = (int)biomeMap[x, y];
                Vector3 pos = new Vector3(x + 0.5f, y, 0f);

                TrySpawn(trees, rateSpawnTree, treeSpacing, pos, biomeMap[x, y], map[x, y]);
                TrySpawn(flowers, rateSpawnFlower, flowerSpacing, pos, biomeMap[x, y], map[x, y]);
                TrySpawn(ores, rateSpawnOre, oreSpacing, pos, biomeMap[x, y], map[x, y]);
                TrySpawn(rocks, rateSpawnRock, rockSpacing, pos, biomeMap[x, y], map[x, y]);
                TrySpawn(cactus, rateSpawnCactus, cactusSpacing, pos, biomeMap[x, y], map[x, y]);
                TrySpawn(grass, rateSpawnGrass, grassSpacing, pos, biomeMap[x, y], map[x, y]);
                TrySpawn(deadbush, rateSpawnDeadBush, deadBushSpacing, pos, biomeMap[x, y], map[x, y]);
                TrySpawn(carrot, rateSpawnCarrot, carrotSpacing, pos, biomeMap[x, y], map[x, y]);
                TrySpawn(wheat, rateSpawnWheat, wheatSpacing, pos, biomeMap[x, y], map[x, y]);
                TrySpawn(underwater, rateSpawnUnderWater, underwaterSpacing, pos, biomeMap[x, y], map[x, y]);
                TrySpawn(biomedungeon, rateSpawnBiomeDungeon, biomedungeonSpacing, pos, biomeMap[x, y], map[x, y]);
                TrySpawn(granddungeon, rateSpawnGrandDungeon, granddungeonSpacing, pos, biomeMap[x, y], map[x, y]);
                TrySpawn(lootingchest, rateSpawnLootingChest, lootingChestSpcing, pos, biomeMap[x, y], map[x, y]);
                TrySpawn(enchantingTable, rateSpawnEnchantingTable, enchantingTableSpacing, pos, biomeMap[x, y], map[x, y]);
            }
        }
    }

    bool CanSpawnHere(Vector3 pos, float radius)
    {
        Collider2D hit = Physics2D.OverlapCircle(pos, radius);
        return hit == null;
    }

    void TrySpawn(GameObject[] prefabs, float[] rate, float spacing, Vector3 pos, BiomeType biome, TileType type)
    {
        float R = rate[(int)biome];
        if (prefabs.Length == 0 || R <= 0f || UnityEngine.Random.value > R || (prefabs == enchantingTable && spawnEnchantingTable)) return;
        
        if (type == TileType.Dirt)
        {
            if (prefabs == trees || prefabs == flowers || prefabs == grass) return;
        }
        else if (type == TileType.Grass)
        {
            if (prefabs == ores) return;
        }
        
        if (!CanSpawnHere(pos, spacing)) return;
        
        // หินทะเลทรายต้องอยู่อันสุดท้ายเท่านั้น
        int index = 0;
        if (prefabs == rocks)
        {
            if (type == TileType.Sand)
                index = prefabs.Length - 1; // rock desert
            else if (type == TileType.Grass)
            {
                if (biome == BiomeType.Forest)
                {
                    if (UnityEngine.Random.value > R / 3f) return;
                }
                else if (biome == BiomeType.Plains)
                {
                    if (UnityEngine.Random.value > R / 6f) return;
                }

                index = UnityEngine.Random.Range(0, 2); // rock grass
            }
            else if (type == TileType.Dirt)
                index = UnityEngine.Random.Range(2, 4); // rock dirt
            else if (type == TileType.Rock)
                index = UnityEngine.Random.Range(4, 6);
        }
        else if (prefabs == trees)
        {
            if (UnityEngine.Random.value < 0.9f) index = 0;
            else index = 1;
        }
        else
        {
            index = UnityEngine.Random.Range(0, prefabs.Length);
        }

        if (prefabs == carrot || prefabs == wheat)
        {
            int pattern = UnityEngine.Random.Range(1, 4); // 1-3
            float offset = 1f; 

            for (int x = 0; x < pattern; x++)
            {
                for (int y = 0; y < pattern; y++)
                {
                    Vector3 POS = pos + new Vector3(x * offset, y * offset, 0f);
                    int gridX = Mathf.RoundToInt(POS.x);
                    int gridY = Mathf.RoundToInt(POS.y);
                    if (Physics2D.OverlapPoint(POS) || map[gridX, gridY] != TileType.Grass) continue;

                    GameObject obj = Instantiate(
                        prefabs[index],
                        POS,
                        Quaternion.identity,
                        Objective.transform
                    );
                    obj.transform.SetParent(Objective.transform);
                }
            }
            return;
        }
        if (prefabs == biomedungeon || prefabs == granddungeon)
        {
            float radius = 4f;

            Vector2 center = pos;

            for (int x = -(int)radius; x <= radius; x++)
            {
                for (int y = -(int)radius; y <= radius; y++)
                {
                    int tileX = (int)center.x + x;
                    int tileY = (int)center.y + y;

                    bool up = IsTileType(tileX, tileY + 1, TileType.Water);
                    bool down = IsTileType(tileX, tileY - 1, TileType.Water);
                    bool right = IsTileType(tileX + 1, tileY, TileType.Water);
                    bool left = IsTileType(tileX - 1, tileY, TileType.Water);

                    bool upright = IsTileType(tileX + 1, tileY + 1, TileType.Water);
                    bool upleft = IsTileType(tileX - 1, tileY + 1, TileType.Water);
                    bool downright = IsTileType(tileX + 1, tileY - 1, TileType.Water);
                    bool downleft = IsTileType(tileX - 1, tileY - 1, TileType.Water);

                    bool up2 = biomeMap[tileX, tileY + 1] == biome;
                    bool down2 = biomeMap[tileX, tileY - 1] == biome;
                    bool right2 = biomeMap[tileX + 1, tileY] == biome;
                    bool left2 = biomeMap[tileX - 1, tileY] == biome;

                    if (up || down || right || left || upright || upleft || downright || downleft ||
                        !up2 || !down2 || !right2 || !left2)
                        return;
                }
            }

            Collider2D[] DunHits = Physics2D.OverlapCircleAll(pos, width / 15);

            foreach (Collider2D hit in DunHits)
            {
                if (hit.gameObject != gameObject && (hit.tag == "BiomeDungeon" || hit.tag == "GrandDungeon")) return;
            }

            Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius);

            foreach (Collider2D hit in hits)
            {
                if (hit != null && hit.gameObject != gameObject)
                {
                    Destroy(hit.gameObject);
                }
            }
        }

        if (prefabs == granddungeon)
        {
            if (curAmountGrandDungeon < amountGrandDungeon)
            {
                curAmountGrandDungeon++;
                int place = granddunplace[UnityEngine.Random.Range(0, granddunplace.Count)];
                syncPos.UpdatePosInMinimap(place, pos);
                granddunplace.Remove(place);
            } 
            else return;
        }

        if (prefabs == lootingchest)
        {
            for (int i = 0; i < 3; i++)
            {
                GameObject wormPrefab = Instantiate(
                worm[index],
                pos,
                Quaternion.identity,
                transform
                );

                wormPrefab.transform.SetParent(Entitys.transform);
            }
        }

        if (prefabs == enchantingTable)
        {
            spawnEnchantingTable = true;
            syncPos.UpdatePosInMinimap(4, pos);
        }
            
        GameObject Obj = Instantiate(
            prefabs[index],
            pos,
            Quaternion.identity,
            transform
        );

        if (prefabs[0].tag == "Entity")
        {
            Obj.transform.SetParent(Entitys.transform);
        }
        else
        {
            Obj.transform.SetParent(Objective.transform);
        }
        return;
    }

    #endregion
    
    #region ENTITY GENERATE
    public void SpawnEntity()
    {
        if (!generateEntity) return;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (map[x, y] == TileType.WaterDeep || !GetTileSprite(x, y, new TileBase[] {grassMiddleTile, dirtMiddleTile, sandMiddleTile, rockMiddleTile, waterMiddleTile}))
                    continue;
                
                TrySpawn(worm, wormSpawnRate, wormSpacing, new Vector3(x, y, 0f), biomeMap[x, y], map[x, y]);
                TrySpawn(deer, deerSpawnRate, deerSpacing, new Vector3(x, y, 0f), biomeMap[x, y], map[x, y]);
                TrySpawn(slime, slimeSpawnRate, slimeSpacing, new Vector3(x, y, 0f), biomeMap[x, y], map[x, y]);
            }
        }
    }

    #endregion

    #region PUBLIC FUNCTION 
    public int GetBiomeType(Vector3 position)
    {
        return (int)biomeMap[(int)position.x, (int)position.y];
    }

    #endregion
    void SaveBiomeData()
    {
        biomeData.width = width;
        biomeData.height = height;

        biomeData.biomeArray = new int[width * height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int index = x + y * width;
                biomeData.biomeArray[index] = (int)biomeMap[x, y];
            }
        }
    }
    void randomPlayerSpawnPoint()
    {
        int maxTries = 1000; 

        for (int i = 0; i < maxTries; i++)
        {
            int x = UnityEngine.Random.Range(0, width);
            int y = UnityEngine.Random.Range(0, height);

            if (map[x, y] == TileType.Water || map[x, y] == TileType.WaterDeep)
                continue;

            Vector3 pos = new Vector3(x + 0.5f, y + 0.5f, 0f);

            Collider2D hit = Physics2D.OverlapCircle(pos, 0.4f);

            if (hit != null)
                continue;

            player.transform.position = pos;
            return;
        }
    }
}
