using UnityEngine;
using UnityEngine.Tilemaps;

// 듀얼 그리드 바닥 타일 묶음 (ART-01). 생성기 tools/artgen/gen_tiles.py의 번호 규칙을 그대로 따른다:
// 네 모서리 비트 = 왼쪽 위 1, 오른쪽 위 2, 오른쪽 아래 4, 왼쪽 아래 8. 0은 비움, 15는 꽉 참.
[CreateAssetMenu(fileName = "DualGridTileSet", menuName = "Drift30/Dual Grid Tile Set")]
public class DualGridTileSet : ScriptableObject
{
    [Tooltip("바다 바탕 타일 (물결 애니메이션 타일). 칸마다 섞어 반복 무늬를 숨긴다")]
    [SerializeField] private TileBase[] seaTiles;

    [Tooltip("모래 경계 타일, 1~14번 (인덱스 = 모서리 비트). 0·15번 칸은 비워 둔다")]
    [SerializeField] private TileBase[] sandEdges = new TileBase[16];

    [Tooltip("꽉 찬 모래 변형")]
    [SerializeField] private TileBase[] sandFull;

    [Tooltip("풀 경계 타일, 1~14번 (인덱스 = 모서리 비트)")]
    [SerializeField] private TileBase[] grassEdges = new TileBase[16];

    [Tooltip("꽉 찬 풀 변형")]
    [SerializeField] private TileBase[] grassFull;

    public TileBase Sea(int hash) => Pick(seaTiles, hash);
    public TileBase Sand(int mask, int hash) => mask == 15 ? Pick(sandFull, hash) : sandEdges[mask];
    public TileBase Grass(int mask, int hash) => mask == 15 ? Pick(grassFull, hash) : grassEdges[mask];

    private static TileBase Pick(TileBase[] tiles, int hash)
    {
        return tiles[(hash & int.MaxValue) % tiles.Length];
    }
}
