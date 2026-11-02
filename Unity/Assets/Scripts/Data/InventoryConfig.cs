using UnityEngine;

// 가방 칸 수와 가방 창 모양. 최대 스택은 아이템마다 ItemData에 있다.
[CreateAssetMenu(fileName = "InventoryConfig", menuName = "Drift30/Inventory Config")]
public class InventoryConfig : ScriptableObject
{
    [Header("가방")]
    [Tooltip("가방 칸 수. 세부 기획서 003: 12")]
    [SerializeField] private int slotCount = 12;

    [Header("가방 창 (1920×1080 기준 픽셀)")]
    [Tooltip("한 줄에 놓는 칸 수. 세부 기획서 003: 가로 4칸")]
    [SerializeField] private int columns = 4;

    [Tooltip("칸 한 변 길이. 16픽셀 아이콘을 4배로 키운 80")]
    [SerializeField] private float slotSize = 80f;

    [SerializeField] private float slotSpacing = 8f;

    [Tooltip("아이템이 들어온 칸이 밝게 깜빡이는 시간 (초)")]
    [SerializeField] private float flashDuration = 0.3f;

    [Header("문구")]
    [SerializeField] private string inventoryFullText = "가방이 가득 찼다";

    public int SlotCount => slotCount;
    public int Columns => columns;
    public float SlotSize => slotSize;
    public float SlotSpacing => slotSpacing;
    public float FlashDuration => flashDuration;
    public string InventoryFullText => inventoryFullText;

    private void OnValidate()
    {
        slotCount = Mathf.Max(1, slotCount);
        columns = Mathf.Max(1, columns);
        slotSize = Mathf.Max(8f, slotSize);
        slotSpacing = Mathf.Max(0f, slotSpacing);
        flashDuration = Mathf.Max(0f, flashDuration);
    }
}
