using UnityEngine;

// 자원 종류 하나의 채집 규칙. 같은 종류의 노드는 모두 이 에셋 하나를 공유한다 (세부 기획서 002 4-1).
[CreateAssetMenu(fileName = "Node_", menuName = "Drift30/Resource Node Data")]
public class ResourceNodeData : ScriptableObject
{
    [SerializeField] private string displayName;

    [Header("드롭")]
    [SerializeField] private ItemData dropItem;
    [SerializeField] private int dropMin = 1;
    [SerializeField] private int dropMax = 1;

    [Header("채집 조건")]
    [Tooltip("비워 두면 맨손으로 채집")]
    [SerializeField] private ItemData requiredTool;

    [Tooltip("필요 도구가 없을 때 뜨는 문구. 도구마다 부르는 말이 달라 자원 종류에 둔다")]
    [SerializeField] private string toolMissingText;

    [Tooltip("다 캐기까지 E를 눌러야 하는 횟수")]
    [SerializeField] private int hitsRequired = 1;

    [Header("채집 뒤")]
    [Tooltip("끄면 한 번만 캐는 자원 (큰 나무·돌무더기)")]
    [SerializeField] private bool respawns = true;

    [Tooltip("재생성 시간 중 초 단위 부분")]
    [SerializeField] private float respawnSeconds;

    [Tooltip("재생성 시간 중 일 단위 부분. 하루 길이가 바뀌어도 '1일'이 따라가게 따로 둔다")]
    [SerializeField] private float respawnDays;

    [Tooltip("켜면 다 캔 뒤 사라진다 (돌무더기). 끄면 빈 모습·그루터기로 남는다")]
    [SerializeField] private bool vanishWhenDepleted;

    public string DisplayName => displayName;
    public ItemData DropItem => dropItem;
    public int DropMin => dropMin;
    public int DropMax => dropMax;
    public ItemData RequiredTool => requiredTool;
    public string ToolMissingText => toolMissingText;
    public int HitsRequired => hitsRequired;
    public bool Respawns => respawns;
    public bool VanishWhenDepleted => vanishWhenDepleted;

    public int RollDropAmount()
    {
        // Random.Range(int, int)는 최댓값을 빼므로 +1
        return Random.Range(dropMin, dropMax + 1);
    }

    // 하루 길이와 배율은 난이도·재난에 따라 바뀌므로 SurvivalConfig에서 받아 계산한다 (GAME_SPEC 6장)
    public float GetRespawnDuration(float dayLengthSeconds, float multiplier)
    {
        return (respawnSeconds + respawnDays * dayLengthSeconds) * multiplier;
    }

    private void OnValidate()
    {
        dropMin = Mathf.Max(1, dropMin);
        dropMax = Mathf.Max(dropMin, dropMax);
        hitsRequired = Mathf.Max(1, hitsRequired);
        respawnSeconds = Mathf.Max(0f, respawnSeconds);
        respawnDays = Mathf.Max(0f, respawnDays);
    }
}
