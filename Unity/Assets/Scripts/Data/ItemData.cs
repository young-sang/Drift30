using UnityEngine;

// 아이템 한 종류. 채집·인벤토리·제작이 모두 이 에셋을 같은 아이템의 기준으로 쓴다.
// GAME_SPEC 5-7의 나머지 필드(종류, 설치 프리팹)는 필요한 단계(006~007)에서 추가한다.
[CreateAssetMenu(fileName = "Item_", menuName = "Drift30/Item Data")]
public class ItemData : ScriptableObject
{
    [Tooltip("저장·디버그용 고유 이름 (영문 소문자)")]
    [SerializeField] private string id;

    [Tooltip("화면에 보이는 이름")]
    [SerializeField] private string displayName;

    [Tooltip("가방 칸 아이콘 (16×16)")]
    [SerializeField] private Sprite icon;

    [Tooltip("가방 한 칸에 쌓이는 최대 개수. 세부 기획서 003: 자원 20, 도구 1")]
    [SerializeField] private int maxStack = 20;

    [Header("먹었을 때 회복량 (GAME_SPEC 5-4). 하나라도 0보다 크면 먹을 수 있다")]
    [SerializeField] private float hungerRestore;
    [SerializeField] private float thirstRestore;
    [SerializeField] private float healthRestore;

    public string Id => id;
    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public int MaxStack => maxStack;
    public float HungerRestore => hungerRestore;
    public float ThirstRestore => thirstRestore;
    public float HealthRestore => healthRestore;
    public bool IsConsumable => hungerRestore > 0f || thirstRestore > 0f || healthRestore > 0f;

    private void OnValidate()
    {
        maxStack = Mathf.Max(1, maxStack);
        hungerRestore = Mathf.Max(0f, hungerRestore);
        thirstRestore = Mathf.Max(0f, thirstRestore);
        healthRestore = Mathf.Max(0f, healthRestore);
    }
}
