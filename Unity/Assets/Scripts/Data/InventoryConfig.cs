using UnityEngine;

// 인벤토리 수치 (세부 기획서 INV-01). 칸 수·줍는 거리·화면 크기는 플레이로 조정할 값이라 에셋으로 뺐다.
[CreateAssetMenu(fileName = "InventoryConfig", menuName = "Drift30/Inventory Config")]
public class InventoryConfig : ScriptableObject
{
    [Tooltip("인벤토리 칸 수. INV-01: 12")]
    [SerializeField] private int slotCount = 12;

    [Tooltip("스페이스로 주울 수 있는 거리 (칸). 휘두르기 손 닿는 거리와 같게. INV-01: 1.2")]
    [SerializeField] private float pickupReach = 1.2f;

    [Tooltip("줍는 동작 전체 길이 (초). 정면 줍기 8프레임: 0.6")]
    [SerializeField] private float pickupSeconds = 0.6f;

    [Tooltip("줍기 시작 뒤 아이템이 인벤토리에 들어가는 시각 (초). 가장 낮게 숙인 5번째 프레임: 0.3")]
    [SerializeField] private float pickupGrabSeconds = 0.3f;

    [Tooltip("서서 뜯는 동작 전체 길이 (초). 뜯기 8프레임: 0.6 (GAT-02)")]
    [SerializeField] private float gatherSeconds = 0.6f;

    [Tooltip("뜯기 시작 뒤 아이템이 인벤토리에 들어가는 시각 (초). 손을 쥐는 4번째 프레임: 0.25")]
    [SerializeField] private float gatherGrabSeconds = 0.25f;

    [Header("화면 (1920×1080 기준 픽셀)")]
    [Tooltip("칸 한 변 크기. INV-01: 72")]
    [SerializeField] private float slotSize = 72f;

    [Tooltip("칸 사이 간격. INV-01: 6")]
    [SerializeField] private float slotSpacing = 6f;

    [Tooltip("화면 아래끝에서 칸 줄까지 띄우는 거리")]
    [SerializeField] private float bottomMargin = 24f;

    [Tooltip("새로 들어온 칸이 밝게 깜빡이는 시간 (초). INV-01: 0.3")]
    [SerializeField] private float flashSeconds = 0.3f;

    [Header("플레이어 전용 칸 (INV-02)")]
    [Tooltip("인벤토리 줄과 전용 칸 묶음 사이 간격. INV-02: 24")]
    [SerializeField] private float equipGap = 24f;

    [Tooltip("빈 전용 칸에 흐리게 보일 이름. EquipSlot 순서(손·모자·옷·가방)와 같게")]
    [SerializeField] private string[] equipLabels = { "손", "모자", "옷", "가방" };

    [Header("버리기 (FIX-01)")]
    [Tooltip("버린 아이템이 플레이어에게서 떨어지는 최소 거리 (칸)")]
    [SerializeField] private float dropDistanceMin = 0.3f;

    [Tooltip("버린 아이템이 플레이어에게서 떨어지는 최대 거리 (칸)")]
    [SerializeField] private float dropDistanceMax = 0.6f;

    [Tooltip("끌고 가는 아이콘의 투명도와, 그동안 원래 칸 아이콘의 투명도")]
    [SerializeField] private float dragIconAlpha = 0.85f;
    [SerializeField] private float dragSourceAlpha = 0.35f;

    [Header("안내")]
    [Tooltip("가득 찼을 때 혼잣말 (UX-01). 보이는 시간은 SpeechConfig")]
    [SerializeField] private string fullMessage = "더는 못 들겠어.";

    [Header("대상 표시 (UX-01)")]
    [Tooltip("스페이스로 반응할 대상을 밝히는 배율. UX-01: 1.3")]
    [SerializeField] private float highlightBrightness = 1.3f;

    public int SlotCount => slotCount;
    public float PickupReach => pickupReach;
    public float PickupSeconds => pickupSeconds;
    public float PickupGrabSeconds => pickupGrabSeconds;
    public float GatherSeconds => gatherSeconds;
    public float GatherGrabSeconds => gatherGrabSeconds;
    public float SlotSize => slotSize;
    public float SlotSpacing => slotSpacing;
    public float BottomMargin => bottomMargin;
    public float FlashSeconds => flashSeconds;
    public string FullMessage => fullMessage;
    public float EquipGap => equipGap;
    public float DropDistanceMin => dropDistanceMin;
    public float DropDistanceMax => dropDistanceMax;
    public float DragIconAlpha => dragIconAlpha;
    public float DragSourceAlpha => dragSourceAlpha;
    public int EquipSlotCount => equipLabels.Length;

    public string EquipLabel(EquipSlot slot)
    {
        int i = (int)slot;
        return i >= 0 && i < equipLabels.Length ? equipLabels[i] : string.Empty;
    }

    // 칸 n개를 이은 줄의 폭
    public float RowWidth(int slots)
    {
        return slots * slotSize + Mathf.Max(0, slots - 1) * slotSpacing;
    }

    // 인벤토리 줄 + 간격 + 전용 칸 줄을 합친 묶음을 화면 가운데에 둘 때, 각 줄 왼쪽 끝의 x (가운데 기준)
    public float InventoryLeft => -(RowWidth(slotCount) + equipGap + RowWidth(EquipSlotCount)) * 0.5f;
    public float EquipLeft => InventoryLeft + RowWidth(slotCount) + equipGap;
    public float HighlightBrightness => highlightBrightness;

    private void OnValidate()
    {
        slotCount = Mathf.Clamp(slotCount, 1, 40);
        pickupReach = Mathf.Max(0.1f, pickupReach);
        pickupSeconds = Mathf.Max(0.05f, pickupSeconds);
        pickupGrabSeconds = Mathf.Clamp(pickupGrabSeconds, 0f, pickupSeconds);
        gatherSeconds = Mathf.Max(0.05f, gatherSeconds);
        gatherGrabSeconds = Mathf.Clamp(gatherGrabSeconds, 0f, gatherSeconds);
        slotSize = Mathf.Max(16f, slotSize);
        slotSpacing = Mathf.Max(0f, slotSpacing);
        flashSeconds = Mathf.Max(0f, flashSeconds);
        highlightBrightness = Mathf.Max(1f, highlightBrightness);
        equipGap = Mathf.Max(0f, equipGap);
        dropDistanceMin = Mathf.Max(0f, dropDistanceMin);
        dropDistanceMax = Mathf.Max(dropDistanceMin, dropDistanceMax);
    }
}
