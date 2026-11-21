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

    [Header("씨앗 (RES-01)")]
    [Tooltip("다 캐면 함께 떨어지는 씨앗. 비우면 없음 (나무 = 나무 씨앗)")]
    [SerializeField] private ItemData seedItem;

    [Tooltip("씨앗 개수별 확률. 칸 번호 = 개수. RES-01 임시: 0개 0.25, 1개 0.5, 2개 0.25")]
    [SerializeField] private float[] seedChances = { 0.25f, 0.5f, 0.25f };

    public int HitsToHarvest => hitsToHarvest;
    public ItemData SeedItem => seedItem;

    // 확률표대로 씨앗 개수를 뽑는다. 합이 1이 아니어도 비율로 나눈다
    public int RollSeedCount()
    {
        if (seedItem == null || seedChances == null || seedChances.Length == 0)
        {
            return 0;
        }
        float total = 0f;
        foreach (float chance in seedChances)
        {
            total += Mathf.Max(0f, chance);
        }
        float roll = UnityEngine.Random.value * total;
        for (int count = 0; count < seedChances.Length; count++)
        {
            roll -= Mathf.Max(0f, seedChances[count]);
            if (roll <= 0f)
            {
                return count;
            }
        }
        return seedChances.Length - 1;
    }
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
