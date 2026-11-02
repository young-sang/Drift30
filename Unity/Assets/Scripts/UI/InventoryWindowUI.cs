using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Tab으로 여닫는 가방 창. 칸 표시는 가방 칸 수만큼 시작할 때 복제하고, 바뀐 칸만 다시 그린다.
// 창을 열어도 시간·이동은 멈추지 않는다 (세부 기획서 003 Q4-1). 이 컴포넌트는 꺼지지 않는 HUD에 두고 창만 켜고 끈다.
public class InventoryWindowUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private InventoryConfig config;

    [Tooltip("Player/Inventory (Tab, 게임패드 Select)")]
    [SerializeField] private InputActionReference toggleAction;

    [SerializeField] private GameObject window;
    [SerializeField] private GridLayoutGroup grid;

    [Tooltip("복제해서 쓰는 꺼진 칸 원본")]
    [SerializeField] private InventorySlotUI slotTemplate;

    private InventorySlotUI[] slotViews;

    private void Awake()
    {
        // 칸 모양도 수치라 에셋 값으로 맞춘다
        grid.cellSize = new Vector2(config.SlotSize, config.SlotSize);
        grid.spacing = new Vector2(config.SlotSpacing, config.SlotSpacing);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = config.Columns;

        slotViews = new InventorySlotUI[inventory.SlotCount];
        for (int i = 0; i < slotViews.Length; i++)
        {
            slotViews[i] = Instantiate(slotTemplate, grid.transform);
            slotViews[i].name = "Slot_" + (i + 1).ToString("00");
            slotViews[i].gameObject.SetActive(true);
        }
        window.SetActive(false);
    }

    private void OnEnable()
    {
        toggleAction.action.Enable();
        inventory.SlotChanged += HandleSlotChanged;
        RefreshAll();
    }

    private void OnDisable()
    {
        toggleAction.action.Disable();
        inventory.SlotChanged -= HandleSlotChanged;
    }

    private void Update()
    {
        if (toggleAction.action.WasPressedThisFrame())
        {
            SetOpen(!window.activeSelf);
        }
    }

    public void SetOpen(bool open)
    {
        window.SetActive(open);
        if (open)
        {
            // 닫혀 있는 동안 바뀐 내용을 열 때 한 번에 맞춘다
            RefreshAll();
        }
    }

    private void HandleSlotChanged(int index)
    {
        // 닫혀 있으면 깜빡임은 의미가 없으니 열 때 RefreshAll로 맞춘다
        slotViews[index].Show(inventory.GetSlot(index), window.activeSelf);
    }

    private void RefreshAll()
    {
        for (int i = 0; i < slotViews.Length; i++)
        {
            slotViews[i].Show(inventory.GetSlot(i), false);
        }
    }
}
