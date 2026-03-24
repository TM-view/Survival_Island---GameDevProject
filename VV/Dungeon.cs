using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Dungeon : MonoBehaviour
{
    [Header("Tilemap")]
    public Tilemap tilemap;

    [Header("Floor")]
    public TileBase floorTopLeftTile;
    public TileBase floorTopTile;
    public TileBase floorTopRightTile;
    public TileBase floorLeftTile;
    public TileBase floorMiddleTile;
    public TileBase floorRightTile;
    public TileBase floorBottomLeftTile;
    public TileBase floorBottomTile;
    public TileBase floorBottomRightTile;
    public TileBase floorsmallTopLeftTile;
    public TileBase floorsmallTopRightTile;
    public TileBase floorsmallBottomLeftTile;
    public TileBase floorsmallBottomRightTile;

    [Header("Wall")]
    public TileBase wallTopLeftTile;
    public TileBase wallTopTile;
    public TileBase wallTopRightTile;
    public TileBase wallBottomLeftTile;
    public TileBase wallBottomTile;
    public TileBase wallBottomRightTile;
    
    public TileBase wallCurveTopLeftTile;
    public TileBase wallCurveTopRightTile;
    public TileBase wallCurveBottomLeftTile;
    public TileBase wallCurveBottomRightTile;

    public TileBase wallbothSideTile;
    public TileBase walloneTopTile;
    public TileBase walloneBottomTile;

    public TileBase wallWhiteLeftBlackRightTile;
    public TileBase wallBlackLeftWhiteRightTile;

    [Header("Pathway")]
    public TileBase pathTile;

    [Header("Hole")]
    public TileBase holeTopLeftTile;
    public TileBase holeTopTile;
    public TileBase holeTopRightTile;
    public TileBase holeLeftTile;
    public TileBase holeMiddleTile;
    public TileBase holeRightTile;
    public TileBase holeBottomLeftTile;
    public TileBase holeBottomTile;
    public TileBase holeBottomRightTile;
    public TileBase holeMidMidTile;
    public TileBase holesmallTopLeftTile;
    public TileBase holesmallTopRightTile;
    public TileBase holesmallBottomLeftTile;
    public TileBase holesmallBottomRightTile;

    [Header("Fog")]
    public TileBase fogMiddleTile;

    public GameObject fogTopTile;
    public GameObject fogLeftTile;
    public GameObject fogRightTile;
    public GameObject fogBottomTile;

    [Header("Dungeon Settings")]
    public int width = 50;
    public int height = 50;
    public int roomCount = 6;
    public Vector2Int roomSizeMin = new Vector2Int(5, 5);
    public Vector2Int roomSizeMax = new Vector2Int(10, 10);
    public int corridorWidth = 3;
    public int bigRoomMinSize = 14;
    public int bigRoomMaxSize = 20;
    Vector2Int bigRoomCenter;
    public Transform warp;

    private int[,] map; // 0 = empty, 1 = floor, 2 = wall, 3 = path, 4 = hole, 5 = boss floor

    [Header("Object Creation")]
    public bool createObject = false;
    public float oreSpawnChance = 0.05f;
    public float rockSpawnChance = 0.08f;
    public float mushroomSpawnChance = 0.03f;
    public float lootingSpawnChance = 0.05f;
    public float torchSpawnChance = 0.01f;
    public GameObject Objective;
    public List<Vector2Int> canSpawnEntered = new List<Vector2Int>();
    public GameObject EnteredPrefab;
    public GameObject[] OrePrefab;
    public GameObject[] RockPrefab;
    public GameObject[] MushroomPrefab;
    public GameObject[] lootingPrefab;
    public GameObject[] torchPrefab;

    [Header("Entity Cration")]
    public bool craftEntity = false;
    public GameObject Entitys;
    public float wormSpawnChance = 0.0001f;
    public float slimeSpawnChance = 0.0001f;
    public float goblinSpawnChance = 0.0001f;
    public GameObject[] worm;
    public GameObject[] slime;
    public GameObject[] goblin;

    [Header("Debug")]
    public bool debugMode = false;
    public GameObject debugFloder;
    public GameObject debugNumberPrefab;
    private List<GameObject> debugNumbers = new List<GameObject>();

    public RuntimeNavMeshBaker navMeshBaker;

    void Start()
    {
        GenerateDungeon();
        DrawDungeon();
        CheckNullTiles();
        tilemap.RefreshAllTiles();
        if (debugMode) DrawDebugNumbers();
        if (createObject) GenerateObjects();
        if (craftEntity) GenerateEntity();

        GenerateEntered();

        StartCoroutine(BakeNavMeshDelayed());
        //StartCoroutine(BakeNavMeshLoop());
    }

    IEnumerator BakeNavMeshDelayed()
    {
        yield return null;

        var col = tilemap.GetComponent<TilemapCollider2D>();

        if (col != null)
            col.ProcessTilemapChanges();

        yield return null;
        yield return new WaitForFixedUpdate();

        Physics2D.SyncTransforms();

        yield return null;
        yield return new WaitForSeconds(1f);
        tilemap.CompressBounds();
        CheckNullTiles();
        tilemap.RefreshAllTiles();
        if (navMeshBaker != null)
            navMeshBaker.Bake();
    }

    IEnumerator BakeNavMeshLoop()
    {
        while (true)
        {
            yield return null;

            var col = tilemap.GetComponent<TilemapCollider2D>();

            if (col != null)
                col.ProcessTilemapChanges();

            yield return new WaitForFixedUpdate();

            Physics2D.SyncTransforms();

            tilemap.RefreshAllTiles();

            if (navMeshBaker != null)
                navMeshBaker.Bake();

            yield return new WaitForSeconds(1f);
        }
    }

    void GenerateDungeon()
    {
        map = new int[width, height];

        CreateBigRoom();

        Vector2Int lastRoomCenter = bigRoomCenter;
        bool hasLastRoom = true;

        for (int i = 0; i < roomCount; i++)
        {
            bool created = false;
            int attempts = 0;

            while (!created && attempts < 100)
            {
                attempts++;

                int x = UnityEngine.Random.Range(2, width - 15);
                int y = UnityEngine.Random.Range(2, height - 15);

                if (!TryCreateLShapedRoom(x, y, out Vector2Int center))
                    continue;

                if (hasLastRoom)
                    CreateCorridor(lastRoomCenter, center);

                lastRoomCenter = center;
                hasLastRoom = true;
                created = true;
            }
        }

        CreateWalls();
    }
    void CheckNullTiles()
    {
        var fields = GetType().GetFields();

        foreach (var field in fields)
        {
            if (field.FieldType == typeof(TileBase))
            {
                TileBase tile = field.GetValue(this) as TileBase;

                if (tile == null)
                {
                    Debug.LogError($"TileBase field '{field.Name}' is NULL");
                    continue;
                }

                // ถ้าเป็น Tile (ไม่ใช่ RuleTile) ให้เช็ค sprite
                var simpleTile = tile as Tile;
                if (simpleTile != null && simpleTile.sprite == null)
                {
                    Debug.LogError($"TileBase field '{field.Name}' has NO sprite assigned!");
                }
            }
        }
    }
    void GenerateEntered()
    {
        int n = 50;

        for (int x = 1; x < width - 1; x++)
        {
            for (int y = 1; y < height - 1; y++)
            {
                // ต้องเป็นกำแพง
                if (map[x, y] != 2) continue;

                // ด้านล่างต้องเป็น corridor
                if (map[x, y - 1] != 3) continue;

                // ⭐ ด้านบนห้ามเป็น boss room
                if (map[x, y + 1] == 5) continue;

                if (UnityEngine.Random.Range(0f, 1f) < 0.05f || n <= 0)
                {
                    UnityEngine.Vector3 pos = new UnityEngine.Vector3(x + 0.5f, y, 0f);

                    GameObject obj = Instantiate(EnteredPrefab, pos, UnityEngine.Quaternion.identity);
                    obj.transform.SetParent(Objective.transform);

                    UnityEngine.Vector3 spawnPos = pos + new UnityEngine.Vector3(0f, -0.5f, 0f);
                    GameObject.FindWithTag("DungeonSpawn").transform.position = spawnPos;
                    return;
                }
                else
                {
                    n--;
                }
            }
        }
    }

    void GenerateRandomHoles(int holeCount)
    {
        System.Random rand = new System.Random();

        for (int i = 0; i < holeCount; i++)
        {
            // สุ่มขนาดหลุม 1-3
            int size = rand.Next(1, 4); // 1,2,3

            // สุ่มตำแหน่งเริ่มต้น
            int startX = rand.Next(0, width - size);
            int startY = rand.Next(0, height - size);

            // ตรวจสอบก่อนว่าสามารถวางได้
            if (!CanPlaceHole(startX, startY, size))
                continue;

            // สร้างหลุม
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    map[startX + x, startY + y] = 4; // 4 = hole
                }
            }
        }

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (map[x, y] == 4)
                {
                    bool up = IsHole(x, y + 1);
                    bool down = IsHole(x, y - 1);
                    bool left = IsHole(x - 1, y);
                    bool right = IsHole(x + 1, y);

                    bool upLeft2 = IsFloor(x - 1, y + 1);
                    bool upRight2 = IsFloor(x + 1, y + 1);
                    bool downLeft2 = IsFloor(x - 1, y - 1);
                    bool downRight2 = IsFloor(x + 1, y - 1);

                    if (up && left && right && down)
                    {
                        if (upLeft2) tilemap.SetTile(new Vector3Int(x, y, 0), holesmallTopLeftTile);
                        else if (upRight2) tilemap.SetTile(new Vector3Int(x, y, 0), holesmallTopRightTile);
                        else if (downLeft2) tilemap.SetTile(new Vector3Int(x, y, 0), holesmallBottomLeftTile);
                        else if (downRight2) tilemap.SetTile(new Vector3Int(x, y, 0), holesmallBottomRightTile);
                        else tilemap.SetTile(new Vector3Int(x, y, 0), holeMiddleTile);
                    } 
                    else if (up && left && right) tilemap.SetTile(new Vector3Int(x, y, 0), holeBottomTile);
                    else if (down && left && right) tilemap.SetTile(new Vector3Int(x, y, 0), holeTopTile);
                    else if (up && down && left) tilemap.SetTile(new Vector3Int(x, y, 0), holeRightTile);
                    else if (up && down && right) tilemap.SetTile(new Vector3Int(x, y, 0), holeLeftTile);
                    else if (up && left) tilemap.SetTile(new Vector3Int(x, y, 0), holeBottomRightTile);
                    else if (up && right) tilemap.SetTile(new Vector3Int(x, y, 0), holeBottomLeftTile);
                    else if (down && left) tilemap.SetTile(new Vector3Int(x, y, 0), holeTopRightTile);
                    else if (down && right) tilemap.SetTile(new Vector3Int(x, y, 0), holeTopLeftTile);
                    else tilemap.SetTile(new Vector3Int(x, y, 0), holeMidMidTile);
                }
            }
        }
    }

    bool CanPlaceHole(int startX, int startY, int size)
    {
        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                bool up2 = IsWall(startX + x, startY + y + 1);
                bool down2 = IsWall(startX + x, startY + y - 1);
                bool left2 = IsWall(startX + x - 1, startY + y);
                bool right2 = IsWall(startX + x + 1, startY + y);
                if (up2 || down2 || left2 || right2) 
                    return false;
                if (map[startX + x, startY + y] == 0 || map[startX + x, startY + y] == 2 || map[startX + x, startY + y] == 5) 
                    return false; // ถ้าไม่ใช่พื้น ห้ามวาง
            }
        }
        return true;
    }

    void DrawDebugNumbers()
    {
        foreach (var obj in debugNumbers)
            Destroy(obj);
        debugNumbers.Clear();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (map[x, y] == 0) continue;

                UnityEngine.Vector3 pos = new UnityEngine.Vector3(x + 0.5f, y + 0.5f, -1f);

                GameObject g = Instantiate(debugNumberPrefab, pos, UnityEngine.Quaternion.identity);
                debugNumbers.Add(g);

                TMPro.TextMeshPro tmp = g.GetComponent<TMPro.TextMeshPro>();
                tmp.text = map[x, y].ToString();

                g.transform.SetParent(debugFloder.transform, false);
            }
        }
    }

    // ---------------- ROOM ----------------

    bool TryCreateLShapedRoom(int startX, int startY, out Vector2Int center)
    {
        center = Vector2Int.zero;

        int w1 = UnityEngine.Random.Range(5, 9);
        int h1 = UnityEngine.Random.Range(5, 9);

        int w2 = UnityEngine.Random.Range(3, 6);
        int h2 = UnityEngine.Random.Range(3, 6);

        bool horizontal = UnityEngine.Random.value > 0.5f;

        int totalW = horizontal ? w1 + w2 : Mathf.Max(w1, w2);
        int totalH = horizontal ? Mathf.Max(h1, h2) : h1 + h2;

        if (!CanPlaceRoom(startX, startY, totalW, totalH))
            return false;

        // ห้องหลัก
        for (int x = startX; x < startX + w1; x++)
        {
            for (int y = startY; y < startY + h1; y++)
            {
                map[x, y] = 1;
            }
        }

        if (horizontal)
        {
            for (int x = startX + w1; x < startX + w1 + w2; x++)
            {
                for (int y = startY; y < startY + h2; y++)
                {
                    map[x, y] = 1;
                }
            }
        }
        else
        {
            for (int x = startX; x < startX + w2; x++)
            {
                for (int y = startY + h1; y < startY + h1 + h2; y++)
                {
                    map[x, y] = 1;
                }
            }
        }

        center = new Vector2Int(startX + totalW / 2, startY + totalH / 2);
        return true;
    }

    bool CanPlaceRoom(int startX, int startY, int w, int h)
    {
        for (int x = startX - 1; x < startX + w + 1; x++)
        {
            for (int y = startY - 1; y < startY + h + 1; y++)
            {
                if (x < 1 || x >= width - 1 || y < 1 || y >= height - 1)
                    return false;

                // ต้องเป็นช่องว่างเท่านั้น (0)
                if (map[x, y] != 0)
                    return false;
            }
        }

        return true;
    }

    // ---------------- CORRIDOR ----------------

    void DrawCorridorTile(Vector2Int pos)
    {
        int half = corridorWidth / 2;

        for (int dx = -half; dx <= half; dx++)
        {
            for (int dy = -half; dy <= half; dy++)
            {
                int x = pos.x + dx;
                int y = pos.y + dy;

                if (x > 0 && x < width && y > 0 && y < height)
                {
                    if (map[x, y] != 5)
                    {
                        map[x, y] = 3;
                    }
                }
            }
        }
    }

    void CreateCorridor(Vector2Int from, Vector2Int to)
    {
        Vector2Int current = from;

        while (current.x != to.x)
        {
            DrawCorridorTile(current);
            current.x += current.x < to.x ? 1 : -1;
        }

        while (current.y != to.y)
        {
            DrawCorridorTile(current);
            current.y += current.y < to.y ? 1 : -1;
        }
    }

    // ---------------- WALL ----------------

    void CreateWalls()
    {
        for (int x = 1; x < width - 1; x++)
        {
            for (int y = 1; y < height - 1; y++)
            {
                if (map[x, y] != 0) continue;

                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        if (dx == 0 && dy == 0) continue;

                        if (IsFloor(x + dx, y + dy))
                        {
                            map[x, y] = 2;
                            goto NextTile;
                        }
                    }
                }

            NextTile:;
            }
        }
    }

    void CreateBigRoom()
    {
        int bigW = UnityEngine.Random.Range(bigRoomMinSize, bigRoomMaxSize);
        int bigH = UnityEngine.Random.Range(bigRoomMinSize, bigRoomMaxSize);

        Vector2Int position = GetBigRoomPosition(bigW, bigH);

        for (int x = position.x; x < position.x + bigW; x++)
        {
            for (int y = position.y; y < position.y + bigH; y++)
            {
                if (x > 1 && x < width - 1 && y > 1 && y < height - 1)
                    map[x, y] = 5;
            }
        }

        // ⭐ เก็บ center
        bigRoomCenter = new Vector2Int(
            position.x + bigW / 2,
            position.y + bigH / 2
        );

        warp.position = new UnityEngine.Vector3(bigRoomCenter.x + 0.5f, bigRoomCenter.y, 0f);
        warp.localScale = new UnityEngine.Vector3(bigW + 1f, bigH + 1f, 1);
    }

    Vector2Int GetBigRoomPosition(int roomW, int roomH)
    {
        int choice = UnityEngine.Random.Range(0, 8); // 0-8

        int margin = 2;

        switch (choice)
        {
            // บน
            case 0: return new Vector2Int(width / 2 - roomW / 2, height - roomH - margin);

            // ล่าง
            case 1: return new Vector2Int(width / 2 - roomW / 2, margin);

            // ซ้าย
            case 2: return new Vector2Int(margin, height / 2 - roomH / 2);

            // ขวา
            case 3: return new Vector2Int(width - roomW - margin, height / 2 - roomH / 2);

            // มุมซ้ายบน
            case 4: return new Vector2Int(margin, height - roomH - margin);

            // มุมขวาบน
            case 5: return new Vector2Int(width - roomW - margin, height - roomH - margin);

            // มุมซ้ายล่าง
            case 6: return new Vector2Int(margin, margin);

            // มุมขวาล่าง
            default:
                return new Vector2Int(width - roomW - margin, margin);
        }
    }

    bool IsFloor(int x, int y)
    {
        if (x < 0 || x >= width || y < 0 || y >= height)
            return false;

        return map[x, y] == 1 || map[x, y] == 3 || map[x, y] == 5;
    }

    bool IsBossFloor(int x, int y)
    {
        if (x < 0 || x >= width || y < 0 || y >= height)
            return false;

        return map[x, y] == 5;
    }

    bool IsWall(int x, int y)
    {
        if (x < 0 || x >= width || y < 0 || y >= height)
            return false;

        return map[x, y] == 2;
    }

    bool IsHole(int x, int y)
    {
        if (x < 0 || x >= width || y < 0 || y >= height)
            return false;

        return map[x, y] == 4;
    }

    // ---------------- AUTO TILE ----------------

    TileBase GetWallTile(int x, int y)
    {
        bool up = IsWall(x, y + 1);
        bool down = IsWall(x, y - 1);
        bool left = IsWall(x - 1, y);
        bool right = IsWall(x + 1, y);

        bool farLeft = IsWall(x - 2, y);
        bool farRight = IsWall(x + 2, y);

        bool up2 = IsFloor(x, y + 1);
        bool down2 = IsFloor(x, y - 1);
        bool left2 = IsFloor(x - 1, y);
        bool right2 = IsFloor(x + 1, y);

        bool upleft2 = IsFloor(x - 1, y + 1);
        bool upright2 = IsFloor(x + 1, y + 1);
        bool downleft2 = IsFloor(x - 1, y - 1);
        bool downright2 = IsFloor(x + 1, y - 1);

        if ((up || down) && right && (upright2 || downright2) && left2 && !down2 && !up2) return wallWhiteLeftBlackRightTile;
        if ((up || down) && left && (upleft2 || downleft2) && right2 && !down2 && !up2) return wallBlackLeftWhiteRightTile;
        
        if (up && left && upleft2 && !down2) return wallBottomRightTile;
        if (up && right && upright2 && !down2) return wallBottomLeftTile;

        if (right2 && left2 && up2) return walloneTopTile;
        if (right2 && left2 && down2) return walloneBottomTile;
        if (
            (((right2 || right) && left2) || (right2 && (left2 || left))) 
            && !up2 
            && !down2 
            && ((right2 && left2) || (farLeft && right2) || (farRight && left2) || (right && left))
                ) return wallbothSideTile;

        if (down2 && right2) return wallCurveTopRightTile;
        if (down2 && left2) return wallCurveTopLeftTile;

        if (up2 && right2) return wallCurveBottomRightTile;
        if (up2 && left2) return wallCurveBottomLeftTile;

        if (up && left && !down && !right) return wallBottomRightTile;
        if (up && right && !down && !left) return wallBottomLeftTile;

        if (
            (((down2 || up2) && right2 && right && !left) 
            || ((right2 || right) && !up2 && !left && !left2) 
            || (right2 && down && up)
            || (right && down && downright2))
            && !up2
            && !down2
                ) return wallTopLeftTile;
        if (
            (((down2 || up2) && left2 && left && !right) 
            || ((left2 || left) && !up2 && !right && !right2) 
            || (left2 && down && up)
            || (left && down && downleft2))
            && !up2
            && !down2
                ) return wallTopRightTile;  

        if (right && left && up2 && !down2) return wallBottomTile;

        return wallTopTile;
    }

    bool CompareSpriteWithThatTile(int x, int y, TileBase tile)
    {
        Vector3Int pos = new Vector3Int(x, y, 0);
        TileBase currentTile = tilemap.GetTile(pos);
        return currentTile == tile;
    }

    TileBase GetFloorTile(int x, int y)
    {
        bool up = IsWall(x, y + 1);
        bool down = IsWall(x, y - 1);
        bool left = IsWall(x - 1, y);
        bool right = IsWall(x + 1, y);

        bool upleft = IsWall(x - 1, y + 1);
        bool upright = IsWall(x + 1, y + 1);
        bool downleft = IsWall(x - 1, y - 1);
        bool downright = IsWall(x + 1, y - 1);

        bool up2 = IsFloor(x, y + 1);
        bool down2 = IsFloor(x, y - 1);
        bool left2 = IsFloor(x - 1, y);
        bool right2 = IsFloor(x + 1, y);
        
        if (up2 && left2 && right2 && down2)
        {
            if (upleft) return floorsmallTopLeftTile;
            else if (upright) return floorsmallTopRightTile;
            else if (downleft) return floorsmallBottomLeftTile;
            else if (downright) return floorsmallBottomRightTile;
            else return floorMiddleTile;
        }

        if (down && up2 && left2 && right2) return floorBottomTile;
        if (up && down2 && left2 && right2) return floorTopTile;
        if (up2 && down2 && right) return floorRightTile;
        if (up2 && down2 && left) return floorLeftTile;
        if (down && right && left2 && up2) return floorBottomRightTile;
        if (down && left && right2 && up2) return floorBottomLeftTile;
        if (up && right && left2 && down2) return floorTopRightTile;
        if (up && left && right2 && down2) return floorTopLeftTile;

        return floorMiddleTile;
    }
    // ---------------- DRAW ----------------

    void DrawDungeon()
    {
        tilemap.ClearAllTiles();

        //remove wall
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (map[x,y] != 2) continue;
                
                bool up2 = IsFloor(x, y + 1);
                bool down2 = IsFloor(x, y - 1);
                
                if (up2 && down2)
                {
                    map[x,y] = 1;
                }
            }
        }

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);

                switch (map[x, y])
                {
                    case 1:
                        tilemap.SetTile(pos, GetFloorTile(x, y));
                        break;

                    case 2:
                        tilemap.SetTile(pos, GetWallTile(x,y));
                        break;

                    case 3:
                        tilemap.SetTile(pos, GetFloorTile(x, y));
                        break;
                    
                    case 5: 
                        tilemap.SetTile(pos, fogMiddleTile);
                        break;
                    case 0:
                        tilemap.SetTile(pos, fogMiddleTile);
                        break;
                }
            }
        }

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (map[x,y] != 2 && !CompareSpriteWithThatTile(x, y, wallbothSideTile)) continue;
                
                Vector3Int pos = new Vector3Int(x, y, 0);

                bool right2 = IsFloor(x + 1, y);
                bool left2 = IsFloor(x - 1, y);

                bool up = IsWall(x, y + 1);
                bool down = IsWall(x, y - 1);
                bool right = IsWall(x + 1, y);
                bool left = IsWall(x - 1, y);
                
                if (right && left2 && up && down)
                {
                    tilemap.SetTile(pos, wallTopRightTile);
                }
                else if (left && right2 && up && down)
                {
                    tilemap.SetTile(pos, wallTopLeftTile);
                }
            }
        }

        GenerateRandomHoles(40);
    }
    void GenerateObjects()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (map[x, y] == 0 || map[x,y] == 4 || map[x,y] == 5) continue;
                
                UnityEngine.Vector3 pos = new UnityEngine.Vector3(x + 0.5f, y + 0.1f, 0f);
                
                GameObject prefab = null;
                
                bool up = IsBossFloor(x, y + 1);
                bool down = IsBossFloor(x, y - 1);
                bool left = IsBossFloor(x - 1, y);
                bool right = IsBossFloor(x + 1, y);

                bool upleft = IsBossFloor(x - 1, y + 1);
                bool upright = IsBossFloor(x + 1, y + 1);
                bool downleft = IsBossFloor(x - 1, y - 1);
                bool downright = IsBossFloor(x + 1, y - 1);

                if (map[x,y] == 2 || ((map[x,y] == 1 || map[x,y] == 3) && (up || down || left || right)))
                {
                    if (down) prefab = fogTopTile;
                    if (right) prefab = fogLeftTile;
                    if (left) prefab = fogRightTile;
                    if (up) prefab = fogBottomTile;
                }
                if (map[x,y] == 2 && !(up || down || left || right || upleft || upright || downleft || downright))
                {
                    if (UnityEngine.Random.value < torchSpawnChance)
                    {
                        prefab = torchPrefab[UnityEngine.Random.Range(0, torchPrefab.Length)];
                        pos = pos - new UnityEngine.Vector3(0f, 0.5f, 0f);
                    }
                }
                else if (map[x,y] != 2)
                {
                    if (UnityEngine.Random.value < oreSpawnChance)
                    {
                        prefab = OrePrefab[UnityEngine.Random.Range(0, OrePrefab.Length)];
                    }
                    else if (UnityEngine.Random.value < rockSpawnChance)
                    {
                        prefab = RockPrefab[UnityEngine.Random.Range(0, RockPrefab.Length)];
                    }
                    else if (UnityEngine.Random.value < mushroomSpawnChance)
                    {
                        prefab = MushroomPrefab[UnityEngine.Random.Range(0, MushroomPrefab.Length)];
                    }
                    else if (UnityEngine.Random.value < lootingSpawnChance)
                    {
                        prefab = lootingPrefab[UnityEngine.Random.Range(0, lootingPrefab.Length)];
                    }
                    else if (UnityEngine.Random.value < torchSpawnChance / 20)
                    {
                        prefab = torchPrefab[UnityEngine.Random.Range(0, torchPrefab.Length)];
                        pos = pos - new UnityEngine.Vector3(0f, 0.5f, 0f);
                    }
                }

                Collider2D[] hits = Physics2D.OverlapCircleAll(pos, 0.5f);
                if (prefab == null || hits.Length > 0) continue;

                GameObject obj = Instantiate(prefab, pos, UnityEngine.Quaternion.identity);
                obj.transform.SetParent(Objective.transform);
                
                TileBase tile = tilemap.GetTile(new UnityEngine.Vector3Int((int)pos.x, (int)pos.y, (int)pos.z));
                if (torchPrefab.Contains(prefab) && !(tile == wallTopTile || tile == wallCurveTopLeftTile || tile == wallCurveTopRightTile || tile == floorMiddleTile))
                {
                    obj.GetComponent<SpriteRenderer>().enabled = false;
                    obj.GetComponent<Animator>().enabled = false;
                }
            }
        }
    }

    void GenerateEntity()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (map[x, y] == 0 || map[x,y] == 4 || map[x,y] == 5 || tilemap.GetTile(new Vector3Int(x, y, 0)) != floorMiddleTile) continue;
                
                UnityEngine.Vector3 pos = new UnityEngine.Vector3(x, y, 0f);
                
                GameObject prefab = null;
                
                if (UnityEngine.Random.value < slimeSpawnChance)
                {
                    prefab = slime[UnityEngine.Random.Range(0, slime.Length)];
                }
                else if (UnityEngine.Random.value < wormSpawnChance)
                {
                    prefab = worm[UnityEngine.Random.Range(0, worm.Length)];
                }
                else if (UnityEngine.Random.value < goblinSpawnChance)
                {
                    prefab = goblin[UnityEngine.Random.Range(0, goblin.Length)];
                }

                Collider2D[] hits = Physics2D.OverlapCircleAll(pos, 0.5f);
                if (prefab == null || hits.Length > 0) continue;
                
                GameObject obj = Instantiate(prefab, pos, UnityEngine.Quaternion.identity);
                obj.GetComponent<EnemyAgent>().ignoreBiomeCheck = true;
                obj.transform.SetParent(Entitys.transform);
            }
        }
    }
}
