using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Tab으로 여닫는 가방 창. 칸 표시는 가방 칸 수만큼 시작할 때 복제하고, 바뀐 칸만 다시 그린다.
// 창을 열어도 시간·이동은 멈추지 않는다 (세부 기획서 003 Q4-1). 이 컴포넌트는 꺼지지 않는 HUD에 두고 창만 켜고 끈다.
// 음식 칸을 클릭하면 먹고, 마우스를 올리면 창 아래에 효과를 보인다 (세부 기획서 005 Q1).
// 설치물 칸을 클릭하면 창을 닫고 놓기 모드로 넘긴다 (세부 기획서 007 Q1). 횃불은 클릭하면 불을 붙인다 (008 Q3).
public class InventoryWindowUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private InventoryConfig config;
    [SerializeField] private ItemConsumer consumer;
    [SerializeField] private PlacementController placement;
    [SerializeField] private TorchHolder torchHolder;

    [Tooltip("Player/Inventory (Tab, 게임패드 Select)")]
    [SerializeField] private InputActionReference toggleAction;

    [SerializeField] private GameObject window;
    [SerializeField] private GridLayoutGroup grid;

    [Tooltip("복제해서 쓰는 꺼진 칸 원본")]
    [SerializeField] private InventorySlotUI slotTemplate;

    [Tooltip("마우스를 올린 음식 칸의 \"이름 — 효과\"를 보이는 글자")]
    [SerializeField] private Text descriptionLabel;

    private InventorySlotUI[] slotViews;
    private int hoveredIndex = -1;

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
            slotViews[i].Index = i;
            slotViews[i].Clicked += HandleSlotClicked;
            slotViews[i].PointerEntered += HandleSlotEntered;
            slotViews[i].PointerExited += HandleSlotExited;
            slotViews[i].gameObject.SetActive(true);
        }
        window.SetActive(false);
        RefreshDescription();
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
        // 놓는 중에 가방을 열면 놓기를 그만둔다
        if (open)
        {
            placement.Cancel();
        }
        window.SetActive(open);
        hoveredIndex = -1;
        RefreshDescription();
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
        if (index == hoveredIndex)
        {
            RefreshDescription();
        }
    }

    private void HandleSlotClicked(InventorySlotUI slot)
    {
        // 게임 오버로 이 컴포넌트가 꺼져 있으면 열린 창이 남아 있어도 먹지 않는다
        if (!enabled)
        {
            return;
        }
        Inventory.Slot clicked = inventory.GetSlot(slot.Index);
        if (!clicked.IsEmpty && clicked.Item.IsPlaceable)
        {
            SetOpen(false);
            placement.Begin(slot.Index);
            return;
        }
        // 횃불은 먹는 것이 아니라 불을 붙여 든다 (세부 기획서 008 Q3)
        if (!clicked.IsEmpty && clicked.Item.IsCarriedLight)
        {
            torchHolder.TryLight(slot.Index);
            return;
        }
        consumer.TryConsume(slot.Index);
    }

    private void HandleSlotEntered(InventorySlotUI slot)
    {
        hoveredIndex = slot.Index;
        RefreshDescription();
    }

    private void HandleSlotExited(InventorySlotUI slot)
    {
        if (hoveredIndex == slot.Index)
        {
            hoveredIndex = -1;
            RefreshDescription();
        }
    }

    // 먹을 수 있는 칸(음식·붕대·물병)만 설명한다. 다 먹어 빈칸이 되면 설명도 지운다
    private void RefreshDescription()
    {
        Inventory.Slot slot = hoveredIndex >= 0 ? inventory.GetSlot(hoveredIndex) : default;
        bool show = hoveredIndex >= 0 && !slot.IsEmpty && (slot.Item.IsConsumable || slot.Item.IsWaterContainer);
        descriptionLabel.text = show ? ItemEffectText.Describe(slot.Item, slot.Charges) : string.Empty;
    }

    private void RefreshAll()
    {
        for (int i = 0; i < slotViews.Length; i++)
        {
            slotViews[i].Show(inventory.GetSlot(i), false);
        }
    }
}
