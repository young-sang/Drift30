using UnityEngine;

// 아이템 한 종류 (세부 기획서 GAT-01·INV-01). 땅에 놓였을 때 모습, 인벤토리 아이콘, 한 칸 최대 개수를 가진다.
[CreateAssetMenu(fileName = "Item", menuName = "Drift30/Item Data")]
public class ItemData : ScriptableObject
{
    [Tooltip("저장·제작법에서 찾을 때 쓰는 고유 이름. 예: log, stone")]
    [SerializeField] private string id;

    [Tooltip("화면에 보일 이름. 예: 통나무")]
    [SerializeField] private string displayName;

    [Tooltip("땅에 떨어졌을 때 그림")]
    [SerializeField] private Sprite worldSprite;

    [Tooltip("땅에 놓인 그림의 가로 폭 (칸). 그림 해상도와 상관없이 이 폭으로 맞춘다")]
    [SerializeField] private float worldWidth = 0.45f;

    [Tooltip("인벤토리 칸 아이콘. 비우면 땅 그림을 쓴다")]
    [SerializeField] private Sprite icon;

    [Tooltip("한 칸에 쌓이는 최대 개수. INV-01 통나무·돌: 20")]
    [SerializeField] private int maxStack = 20;

    [Tooltip("도구라면 손에 들었을 때의 도구 종류 (CRF-01). 도구가 아니면 EmptyHand")]
    [SerializeField] private PlayerToolCarry.Tool toolKind = PlayerToolCarry.Tool.EmptyHand;

    [Tooltip("플레이어 전용 칸 중 들어갈 칸 (INV-02). 돌도끼·곡괭이 = Hand. 재료는 None")]
    [SerializeField] private EquipSlot equipSlot = EquipSlot.None;

    [Tooltip("먹으면 차는 배고픔 (FOD-01). 0이면 먹을 수 없다. GAME_SPEC 5-4 열매: 12")]
    [SerializeField] private float hungerRestore;

    [Tooltip("감으면 차는 체력 (SUR-04). 0이면 감을 수 없다. GAME_SPEC 5-3 붕대: 25")]
    [SerializeField] private float healthRestore;

    [Tooltip("땅에 심을 수 있으면 심었을 때 놓일 프리팹 (RES-01 나무 씨앗 → 묘목). 비우면 심을 수 없음")]
    [SerializeField] private GameObject plantPrefab;

    [Tooltip("손에 들고 있으면 닳아 없어지는 시간 (초, LIT-01 횃불: 240). 0이면 닳지 않는다. 닳는 아이템은 한 칸에 1개")]
    [SerializeField] private float burnSeconds;

    [Tooltip("쓸 수 있는 횟수 (NOM-01 임시 은신처: 3밤). 0이면 횟수로 닳지 않는다. 닳는 아이템은 한 칸에 1개")]
    [SerializeField] private int useCount;

    [Tooltip("이번 판에서 줍기·뜯기로 처음 얻을 때 캐릭터가 하는 혼잣말 (UX-01). 비우면 말하지 않는다")]
    [SerializeField] private string firstFindLine;

    // UX-01은 제작으로 얻은 것에 혼잣말을 하지 않는다(제작은 "완성!"으로 대답하므로). 실처럼 처음 만들 때
    // 따로 할 말이 있는 것만 이 칸을 쓴다. 대답 뒤 차례로 뜬다 (NOM-02)
    [Tooltip("이번 판에서 처음 만들 때 \"완성!\" 대답 뒤에 하는 혼잣말 (NOM-02 실). 비우면 말하지 않는다")]
    [SerializeField] private string firstCraftLine;

    [Tooltip("이번 판에서 처음 땅에 놓을 때 하는 혼잣말 (NOM-03 베틀). 비우면 말하지 않는다")]
    [SerializeField] private string firstPlaceLine;

    public string FirstPlaceLine => firstPlaceLine;
    public string FirstFindLine => firstFindLine;
    public string FirstCraftLine => firstCraftLine;
    public float BurnSeconds => burnSeconds;
    public bool Burns => burnSeconds > 0f;
    public int UseCount => useCount;

    // 닳는 아이템인지 (횃불은 시간, 은신처는 횟수). 칸의 Used가 닳은 양이다
    public bool HasWear => Burns || useCount > 0;

    // 다 닳는 양. 시간으로 닳으면 초, 아니면 횟수
    public float WearMax => Burns ? burnSeconds : useCount;
    public string Id => id;
    public GameObject PlantPrefab => plantPrefab;
    public bool IsPlantable => plantPrefab != null;
    public float HungerRestore => hungerRestore;
    public bool IsFood => hungerRestore > 0f;
    public float HealthRestore => healthRestore;
    public bool IsHealing => healthRestore > 0f;
    public EquipSlot EquipSlot => equipSlot;
    public PlayerToolCarry.Tool ToolKind => toolKind;
    public string DisplayName => displayName;
    public Sprite WorldSprite => worldSprite;
    public float WorldWidth => worldWidth;
    public Sprite Icon => icon != null ? icon : worldSprite;
    public int MaxStack => maxStack;

    private void OnValidate()
    {
        worldWidth = Mathf.Max(0.05f, worldWidth);
        maxStack = Mathf.Max(1, maxStack);
        burnSeconds = Mathf.Max(0f, burnSeconds);
        healthRestore = Mathf.Max(0f, healthRestore);
        useCount = Mathf.Max(0, useCount);
        // 칸마다 닳은 값을 하나만 기억하므로 닳는 아이템은 쌓지 않는다
        if (burnSeconds > 0f || useCount > 0)
        {
            maxStack = 1;
        }
    }
}
