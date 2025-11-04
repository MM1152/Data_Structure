using NUnit.Framework.Constraints;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;
using System.Threading.Tasks;
public class Stage : MonoBehaviour
{
    public GameObject playerPrefab;
    public GameObject tilePrefab;
    private GameObject[] tileObjs;
    private GameObject player;

    public int mapWidth = 20;
    public int mapHeight = 20;

    [Range(0f, 0.9f)]
    public float erodePercent = 0.5f;
    public int erodeIteration = 2;
    [Range(0f, 0.9f)]
    public float lakePercent = 0.1f;

    [Range(0f, 0.9f)]
    public float treePercent = 0.1f;
    [Range(0f, 0.9f)]
    public float hillPercent = 0.1f;
    [Range(0f, 0.9f)]
    public float moutainPercent = 0.1f;
    [Range(0f, 0.9f)]
    public float townPercent = 0.1f;
    [Range(0f, 0.9f)]
    public float monsterPercent = 0.1f;

    public Vector2 tileSize = new Vector2(16, 16);

    //public Texture2D islandTexture;
    public Sprite[] islandSprites;
    public Sprite[] fowSprites;
    private Map map;
    public Map Map
    {
        get { return map; }
    }

    private Vector3 firstTilePos;

    private TilePathFind pathFind = new TilePathFind();
    private UniTask moveTask;
    private bool isMoving;
    private bool isStoped;
    public int ScreenPosToTileId(Vector3 screenPos)
    {
        screenPos.z = Mathf.Abs(transform.position.z - cam.transform.position.z);
        var worldPos = Camera.main.ScreenToWorldPoint(screenPos);
        return WorldPosToTileId(worldPos);
    }
    private CancellationTokenSource cancelToken;
    private bool succeed = false;
    public int WorldPosToTileId(Vector3 worldPos)
    {
        var pivot = firstTilePos;
        pivot.x -= tileSize.x * 0.5f;
        pivot.y += tileSize.y * 0.5f;

        var diff = worldPos - pivot;
        int x = Mathf.FloorToInt(diff.x / tileSize.x);
        int y = -Mathf.CeilToInt(diff.y / tileSize.y);

        x = Mathf.Clamp(x, 0, mapWidth - 1);
        y = Mathf.Clamp(y, 0, mapHeight - 1);

        return y * mapWidth + x;
    }

    public void ResetTilePrivious()
    {
        foreach(var tile in map.tiles)
        {
            tile.Clear();
        }
    }

    public Vector3 GetTilePos(int y, int x)
    {
        var pos = firstTilePos;
        pos.x += tileSize.x * x;
        pos.y -= tileSize.y * y;
        return pos;
    }

    public Vector3 GetTilePos(int tileId)
    {
        return GetTilePos(tileId / mapWidth, tileId % mapWidth);
    }

    private void ResetStage()
    {
        succeed = false;
        while (!succeed)
        {
            map = new Map();
            map.Init(mapHeight, mapWidth);
            succeed = map.CreateIsland(erodePercent, erodeIteration, lakePercent,
                treePercent, hillPercent, moutainPercent, townPercent, monsterPercent);
        }
        CreateGrid();
        CreatePlayer();

        foreach(var adj in map.startTile.adjacents)
        {
            OnTileVisited(adj);
        }

        pathFind.Init(this);

        List<int> castleTownListIndex = new List<int>();
        do
        {
            int rand = UnityEngine.Random.Range(0, map.townsTiles.Length);
            if (castleTownListIndex.Contains(rand)) continue;

            castleTownListIndex.Add(rand);
            map.castleTile = map.townsTiles[rand];
        } while (!pathFind.AStar(map.startTile , map.castleTile) && castleTownListIndex.Count < map.townsTiles.Length);

        if (castleTownListIndex.Count == map.townsTiles.Length) ResetStage();
        else
        {
            map.castleTile.autoTileId = (int)TileTypes.Castle;
            DecorateTile(map.castleTile.id);
        }
    }
    private void CreatePlayer()
    {
        if (player != null)
        {
            Destroy(player);
        }
        player = Instantiate(playerPrefab, GetTilePos(map.startTile.id), Quaternion.identity);
    }

    private void CreateGrid()
    {
        if (tileObjs != null)
        {
            foreach (var tile in tileObjs)
            {
                Destroy(tile.gameObject);
            }
        }
        tileObjs = new GameObject[mapHeight * mapWidth];

        firstTilePos = Vector3.zero;
        firstTilePos.x -= mapWidth * tileSize.x * 0.5f;
        firstTilePos.y += mapHeight * tileSize.y * 0.5f;
        var pos = firstTilePos;
        for (int i = 0; i < mapHeight; ++i)
        {
            for (int j = 0; j < mapWidth; ++j)
            {
                var tileId = i * mapWidth + j;
                var tile = map.tiles[tileId];

                var newGo = Instantiate(tilePrefab, transform);
                newGo.transform.localPosition = pos;
                pos.x += tileSize.x;
                newGo.name = $"Tile ({i} , {j})";
                tileObjs[tileId] = newGo;
                DecorateTile(tileId);
            }
            pos.x = firstTilePos.x;
            pos.y -= tileSize.y;
        }
    }

    public void DecorateTile(int tileId)
    {
        var tile = map.tiles[tileId];
        var tileGo = tileObjs[tileId];
        var ren = tileGo.GetComponent<SpriteRenderer>();
        if (tile.autoTileId != (int)TileTypes.Empty)
        {
            ren.sprite = islandSprites[tile.autoTileId];
        }
        else
        {
            ren.sprite = null;
        }

        if (tile.isVisited)
        {
            if (tile.autoTileId != (int)TileTypes.Empty)
            {
                ren.sprite = islandSprites[tile.autoTileId];
            }
            else
            {
                ren.sprite = null;
            }
        }
        else
        {
            ren.sprite = fowSprites[tile.autoFowId];
        }
    }

    public int visiteRadius = 1;

    public void OnTileVisited(Tile tile)
    {
        int centerX = tile.id % mapWidth;
        int centerY = tile.id / mapWidth;

        int radius = visiteRadius;
        for (int i = -radius; i <= radius; ++i)
        {
            for (int j = -radius; j <= radius; ++j)
            {
                int x = centerX + j;
                int y = centerY + i;
                if (x < 0 || x >= mapWidth || y < 0 || y >= mapHeight)
                    continue;

                int id = y * mapWidth + x;
                map.tiles[id].isVisited = true;
                DecorateTile(id);
            }
        }
        radius += 1;
        for (int i = -radius; i <= radius; ++i)
        {
            for (int j = -radius; j <= radius; ++j)
            {
 
                if (i == radius || i == -radius || j == radius || j == -radius)
                {
                    int x = centerX + j;
                    int y = centerY + i;
                    if (x < 0 || x >= mapWidth || y < 0 || y >= mapHeight)
                        continue;

                    int id = y * mapWidth + x;
                    map.tiles[id].UpdateAuotoFowId();
                    DecorateTile(id);
                }
            }
        }
    }

    private Camera cam;

    private void Awake()
    {
        cam = Camera.main;
        cancelToken = new CancellationTokenSource();
    }
    // Update is called once per frame
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Debug.Log(ScreenPosToTileId(Input.mousePosition));
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ResetStage();
        }

        if(Input.GetMouseButtonDown(0) && succeed)
        {
            Tile startTile = map.tiles[WorldPosToTileId(player.transform.position)];
            Tile endTile = map.tiles[WorldPosToTileId(Camera.main.ScreenToWorldPoint(Input.mousePosition))];

            Debug.Log(startTile.id);
            Debug.Log(endTile.id);

            if(pathFind.AStar(startTile , endTile))
            {
                if(!cancelToken.IsCancellationRequested)
                {
                    cancelToken?.Cancel();
                    cancelToken?.Dispose();
                    cancelToken = new CancellationTokenSource();
                }

                PlayerMoveAsync(pathFind.path, 0.5f, cancelToken).Forget();
            }
        }
    }

    private async UniTaskVoid PlayerMoveAsync(List<Tile> path , float duration, CancellationTokenSource ctr)
    {
        await UniTask.WaitUntil(() => !isMoving);

        isMoving = true;
        for(int i = 0; i < path.Count - 1; i++)
        {
            if(ctr.IsCancellationRequested)
            {
                isMoving = false;
                isStoped = false;
                return;
            }
            float mag = (GetTilePos(path[i].id) - GetTilePos(path[i + 1].id)).magnitude;
            Vector3 dir = (GetTilePos(path[i + 1].id) - GetTilePos(path[i].id)).normalized;
            float speed = mag / duration;
            for (float j = 0; j <= duration; j += Time.deltaTime)
            {
                player.transform.position += dir * speed * Time.deltaTime;
                await UniTask.Yield();
            }
            
            player.transform.position = Vector3.Lerp(GetTilePos(path[i].id), GetTilePos(path[i + 1].id), 1);
            OnTileVisited(path[i + 1]);
        }
        isStoped = false;
        isMoving = false;
        ctr.Cancel();
        ctr.Dispose();
        ctr = new CancellationTokenSource();
        ctr.Token.ThrowIfCancellationRequested();
    }
}
