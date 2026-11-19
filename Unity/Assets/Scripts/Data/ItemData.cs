using UnityEngine;

// 아이템 종류 (GAME_SPEC 5-7)
public enum ItemKind
{
    Resource,
    Tool,
    Food,
    Consumable,
    Placeable
}

// 아이템 한 종류. 채집·인벤토리·제작이 모두 이 에셋을 같은 아이템의 기준으로 쓴다.
[CreateAssetMenu(fileName = "Item_", menuName = "Drift30/Item Data")]
public class ItemData : ScriptableObject
{
    [Tooltip("저장·디버그용 고유 이름 (영문 소문자)")]
    [SerializeField] private string id;

    [Tooltip("화면에 보이는 이름")]
    [SerializeField] private string displayName;

    [SerializeField] private ItemKind kind;

    [Tooltip("가방 칸 아이콘 (16×16)")]
    [SerializeField] private Sprite icon;

    [Tooltip("가방 한 칸에 쌓이는 최대 개수. 세부 기획서 003·006")]
    [SerializeField] private int maxStack = 20;

    [Header("먹었을 때 회복량 (GAME_SPEC 5-4). 하나라도 0보다 크면 먹을 수 있다")]
    [SerializeField] private float hungerRestore;
    [SerializeField] private float thirstRestore;
    [SerializeField] private float healthRestore;

    [Header("물 담기 (물병, GAME_SPEC 5-3). 0이면 물을 담지 않는다")]
    [Tooltip("샘에서 채우면 담기는 횟수")]
    [SerializeField] private int maxCharges;

    [Tooltip("한 번 마실 때 오르는 갈증")]
    [SerializeField] private float chargeThirstRestore;

    [Header("설치 (설치물만, GAME_SPEC 5-7)")]
    [SerializeField] private GameObject placeablePrefab;

    [Tooltip("차지하는 칸 (가로, 세로)")]
    [SerializeField] private Vector2Int footprint = Vector2Int.one;

    [Tooltip("켜면 차지하는 칸이 모두 해변(모래)일 때만 놓인다. 지금은 쓰는 아이템이 없다 (봉화는 SYS-01에서 뺌)")]
    [SerializeField] private bool requiresBeach;

    [Header("들고 다니는 빛 (횃불, GAME_SPEC 5-3). 0이면 빛을 내지 않는다")]
    [Tooltip("불이 붙어 있는 시간 (초)")]
    [SerializeField] private float carriedLightSeconds;

    [Tooltip("빛이 닿는 반경 (칸)")]
    [SerializeField] private float carriedLightRadius;

    public string Id => id;
    public string DisplayName => displayName;
    public ItemKind Kind => kind;
    public Sprite Icon => icon;
    public int MaxStack => maxStack;
    public float HungerRestore => hungerRestore;
    public float ThirstRestore => thirstRestore;
    public float HealthRestore => healthRestore;
    public bool IsConsumable => hungerRestore > 0f || thirstRestore > 0f || healthRestore > 0f;
    public int MaxCharges => maxCharges;
    public float ChargeThirstRestore => chargeThirstRestore;
    public bool IsWaterContainer => maxCharges > 0;
    public GameObject PlaceablePrefab => placeablePrefab;
    public Vector2Int Footprint => footprint;
    public bool RequiresBeach => requiresBeach;
    public float CarriedLightSeconds => carriedLightSeconds;
    public float CarriedLightRadius => carriedLightRadius;
    public bool IsCarriedLight => carriedLightSeconds > 0f;
    public bool IsPlaceable => kind == ItemKind.Placeable && placeablePrefab != null;

    private void OnValidate()
    {
        maxStack = Mathf.Max(1, maxStack);
        hungerRestore = Mathf.Max(0f, hungerRestore);
        thirstRestore = Mathf.Max(0f, thirstRestore);
        healthRestore = Mathf.Max(0f, healthRestore);
        maxCharges = Mathf.Max(0, maxCharges);
        chargeThirstRestore = Mathf.Max(0f, chargeThirstRestore);
        carriedLightSeconds = Mathf.Max(0f, carriedLightSeconds);
        carriedLightRadius = Mathf.Max(0f, carriedLightRadius);
        footprint = new Vector2Int(Mathf.Max(1, footprint.x), Mathf.Max(1, footprint.y));
        // 남은 횟수는 칸마다 따로 가지므로 물병은 한 칸에 하나만 둔다
        if (maxCharges > 0)
        {
            maxStack = 1;
        }
    }
}
