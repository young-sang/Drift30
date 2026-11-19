using UnityEngine;

// 채집 대상 한 종류의 수치 (세부 기획서 GAT-01, GAME_SPEC 5-2).
// 어떤 도구가 맞는지는 Choppable이 정하고, 여기는 몇 번 쳐서 무엇을 얼마나 떨어뜨리는지를 정한다.
[CreateAssetMenu(fileName = "ResourceNode", menuName = "Drift30/Resource Node Data")]
public class ResourceNodeData : ScriptableObject
{
    [Tooltip("채집이 끝나는 타격 횟수. GAME_SPEC 5-2: 나무·돌무더기 3")]
    [SerializeField] private int hitsToHarvest = 3;

    [Tooltip("떨어뜨릴 아이템. 나무 = 통나무, 돌무더기 = 돌")]
    [SerializeField] private ItemData dropItem;

    [Tooltip("떨어뜨릴 개수. GAME_SPEC 5-2: 2")]
    [SerializeField] private int dropCount = 2;

    [Tooltip("밑동에서 떨어지는 최소 거리 (칸). GAT-01: 0.6")]
    [SerializeField] private float dropDistanceMin = 0.6f;

    [Tooltip("밑동에서 떨어지는 최대 거리 (칸). GAT-01: 0.9")]
    [SerializeField] private float dropDistanceMax = 0.9f;

    [Tooltip("다 캔 뒤 남는 그림 (그루터기). 비워 두면 대상이 사라진다(돌무더기)")]
    [SerializeField] private Sprite depletedSprite;

    [Tooltip("다 캔 뒤 남는 충돌 반지름 (칸). GAT-01 그루터기: 0.3")]
    [SerializeField] private float depletedRadius = 0.3f;

    public int HitsToHarvest => hitsToHarvest;
    public ItemData DropItem => dropItem;
    public int DropCount => dropCount;
    public float DropDistanceMin => dropDistanceMin;
    public float DropDistanceMax => dropDistanceMax;
    public Sprite DepletedSprite => depletedSprite;
    public float DepletedRadius => depletedRadius;

    private void OnValidate()
    {
        hitsToHarvest = Mathf.Max(1, hitsToHarvest);
        dropCount = Mathf.Max(0, dropCount);
        dropDistanceMin = Mathf.Max(0f, dropDistanceMin);
        dropDistanceMax = Mathf.Max(dropDistanceMin, dropDistanceMax);
        depletedRadius = Mathf.Max(0.05f, depletedRadius);
    }
}
