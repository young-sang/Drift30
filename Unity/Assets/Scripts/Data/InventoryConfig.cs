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

    [Header("안내")]
    [SerializeField] private string fullMessage = "인벤토리가 가득 찼다";

    [Tooltip("머리 위 안내가 보이는 시간 (초)")]
    [SerializeField] private float messageSeconds = 1.2f;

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
    public float MessageSeconds => messageSeconds;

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
        messageSeconds = Mathf.Max(0.1f, messageSeconds);
    }
}
