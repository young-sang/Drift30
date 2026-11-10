using UnityEngine;
using UnityEngine.Tilemaps;

// 섬 바닥을 듀얼 그리드 그림 타일로 다시 그린다 (ART-01).
// 데이터 타일맵(Sea·Ground·Beach)은 충돌체·해변 판정을 그대로 맡고 그리기만 끈다.
// 그림 타일맵은 반 칸 어긋나 있어서, 그림 한 장이 데이터 네 칸의 모서리에 걸쳐 경계를 부드럽게 잇는다.
// 지도가 정적이라 에디터에서 한 번 굽고(Bake) 씬에 저장한다. 지도를 고치면 다시 굽는다.
public class DualGridDisplay : MonoBehaviour
{
    [SerializeField] private DualGridTileSet tileSet;

    [Header("데이터 (그리기는 끔)")]
    [SerializeField] private Tilemap groundData;
    [SerializeField] private Tilemap beachData;
    [SerializeField] private Tilemap seaData;

    [Header("그림 (반 칸 어긋난 타일맵)")]
    [SerializeField] private Tilemap seaDisplay;
    [SerializeField] private Tilemap sandDisplay;
    [SerializeField] private Tilemap grassDisplay;

    [Tooltip("데이터로는 물이지만 그림은 풀로 깔 칸 (샘물 연못: 연못 그림 오브젝트가 위를 덮는다)")]
    [SerializeField] private RectInt[] drawAsGrass;

    [ContextMenu("Bake")]
    public void Bake()
    {
        seaDisplay.ClearAllTiles();
        sandDisplay.ClearAllTiles();
        grassDisplay.ClearAllTiles();

        seaData.CompressBounds();
        BoundsInt bounds = seaData.cellBounds;
        // 그림 칸 (x, y)는 데이터 칸 (x-1..x, y-1..y)의 모서리에 걸친다 → 바깥으로 한 칸 더 굽는다
        for (int y = bounds.yMin; y <= bounds.yMax; y++)
        {
            for (int x = bounds.xMin; x <= bounds.xMax; x++)
            {
                var cell = new Vector3Int(x, y, 0);
                int hash = Hash(x, y);
                seaDisplay.SetTile(cell, tileSet.Sea(hash));

                int sandMask = Mask(x, y, IsLand);
                if (sandMask != 0)
                {
                    sandDisplay.SetTile(cell, tileSet.Sand(sandMask, hash));
                }
                int grassMask = Mask(x, y, IsGrass);
                if (grassMask != 0)
                {
                    grassDisplay.SetTile(cell, tileSet.Grass(grassMask, hash));
                }
            }
        }
    }

    // 땅 = 풀이든 해변이든 Ground에 칸이 있는 곳. 해변은 풀 위에 덧그린 칸이라 풀에서 뺀다 (009 회고)
    private bool IsLand(int x, int y) => groundData.HasTile(new Vector3Int(x, y, 0)) || IsDrawnAsGrass(x, y);

    private bool IsDrawnAsGrass(int x, int y)
    {
        if (drawAsGrass == null)
        {
            return false;
        }
        foreach (RectInt rect in drawAsGrass)
        {
            if (rect.Contains(new Vector2Int(x, y)))
            {
                return true;
            }
        }
        return false;
    }
    private bool IsGrass(int x, int y) => IsLand(x, y) && !beachData.HasTile(new Vector3Int(x, y, 0));

    private static int Mask(int x, int y, System.Func<int, int, bool> filled)
    {
        int mask = 0;
        if (filled(x - 1, y)) mask |= 1;      // 왼쪽 위
        if (filled(x, y)) mask |= 2;          // 오른쪽 위
        if (filled(x, y - 1)) mask |= 4;      // 오른쪽 아래
        if (filled(x - 1, y - 1)) mask |= 8;  // 왼쪽 아래
        return mask;
    }

    // 굽기를 다시 해도 같은 무늬가 나오게 위치로 정해지는 난수
    private static int Hash(int x, int y)
    {
        unchecked
        {
            int h = x * 73856093 ^ y * 19349663;
            h ^= h >> 13;
            return h * 1274126177;
        }
    }
}
