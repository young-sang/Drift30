using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 화면 아래 가운데에 인벤토리 칸 줄을 항상 보여 준다 (세부 기획서 INV-01).
// 칸은 시작할 때 설정 칸 수만큼 만든다. 인벤토리의 Changed만 구독해 바뀐 칸을 다시 그린다.
// 오른쪽 전용 칸 묶음과 합쳐 가운데에 오도록 왼쪽으로 민다. 칸을 우클릭하면 손에 들기를 맡긴다 (INV-02).
// 칸을 왼쪽으로 끌어 화면 UI가 없는 곳(땅 위)에 놓으면 버리기를 맡긴다 (FIX-01).
public class InventoryBarUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private InventoryConfig config;

    [Tooltip("우클릭한 칸을 전용 칸으로 옮긴다 (INV-02)")]
    [SerializeField] private PlayerEquipment equipment;

    [Tooltip("끌어서 칸 줄 밖에 놓은 칸을 버린다 (FIX-01)")]
    [SerializeField] private ItemDropper dropper;

    [Tooltip("칸 클릭으로 커서에 들기·놓기 (FOD-01)")]
    [SerializeField] private HeldItem held;

    [Tooltip("칸들을 담을 줄. 아래 가운데에 붙여 둔다")]
    [SerializeField] private RectTransform bar;

    [Tooltip("칸 테두리 그림. 칸 그림이 오기 전에는 Unity 기본 UI 그림")]
    [SerializeField] private Sprite slotFrame;

    [SerializeField] private Color frameColor = new Color(0.16f, 0.12f, 0.09f, 0.85f);
    [SerializeField] private Color flashColor = new Color(0.95f, 0.85f, 0.55f, 1f);
    [SerializeField] private Font font;

    [Tooltip("칸에 마우스를 올리면 아이템 이름 (UX-01). 비우면 띄우지 않는다")]
    [SerializeField] private ItemNameTooltipUI nameTooltip;

    private readonly List<SlotView> views = new List<SlotView>();
    private Image dragIcon;
    private int dragIndex = -1;

    private sealed class SlotView
    {
        public Image Frame;
        public Image Icon;
        public Text Count;
        public RectTransform Wear;
        public float FlashUntil;
    }

    // 칸의 우클릭과 왼쪽 끌기만 알려 준다. 칸 번호는 만들 때 정해 둔다
    private sealed class SlotInput : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public Action RightClicked;
        public Action LeftClicked;
        public Action<PointerEventData> DragBegan;
        public Action<PointerEventData> Dragged;
        public Action<PointerEventData> DragEnded;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                RightClicked?.Invoke();
            }
            else if (eventData.button == PointerEventData.InputButton.Left)
            {
                LeftClicked?.Invoke();
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                DragBegan?.Invoke(eventData);
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                Dragged?.Invoke(eventData);
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                DragEnded?.Invoke(eventData);
            }
        }
    }

    private void Awake()
    {
        Build();
    }

    private void OnEnable()
    {
        inventory.Changed += Refresh;
        for (int i = 0; i < views.Count; i++)
        {
            Draw(i);
        }
    }

    private void OnDisable()
    {
        inventory.Changed -= Refresh;
    }

    private void Update()
    {
        // 새로 들어온 칸이 잠깐 밝았다가 원래 색으로 돌아온다
        foreach (SlotView view in views)
        {
            float left = view.FlashUntil - Time.unscaledTime;
            float t = config.FlashSeconds > 0f ? Mathf.Clamp01(left / config.FlashSeconds) : 0f;
            view.Frame.color = Color.Lerp(frameColor, flashColor, t);
        }
    }

    private void Build()
    {
        float size = config.SlotSize;
        float spacing = config.SlotSpacing;
        int count = config.SlotCount;
        bar.anchorMin = bar.anchorMax = new Vector2(0.5f, 0f);
        bar.pivot = new Vector2(0f, 0f);
        bar.anchoredPosition = new Vector2(config.InventoryLeft, config.BottomMargin);
        bar.sizeDelta = new Vector2(config.RowWidth(count), size);

        for (int i = 0; i < count; i++)
        {
            RectTransform slot = NewRect("Slot" + (i + 1), bar);
            slot.anchorMin = slot.anchorMax = new Vector2(0f, 0.5f);
            slot.pivot = new Vector2(0f, 0.5f);
            slot.sizeDelta = new Vector2(size, size);
            slot.anchoredPosition = new Vector2(i * (size + spacing), 0f);
            Image frame = slot.gameObject.AddComponent<Image>();
            frame.sprite = slotFrame;
            frame.type = slotFrame != null ? Image.Type.Sliced : Image.Type.Simple;
            frame.color = frameColor;
            int index = i;
            SlotInput input = slot.gameObject.AddComponent<SlotInput>();
            input.RightClicked = () => RightClick(index);
            input.LeftClicked = () => LeftClick(index);
            input.DragBegan = e => BeginDrag(index, e);
            input.Dragged = MoveDrag;
            input.DragEnded = EndDrag;
            if (nameTooltip != null)
            {
                nameTooltip.Attach(slot.gameObject, () => inventory.GetSlot(index).Item);
            }

            RectTransform iconRect = NewRect("Icon", slot);
            iconRect.anchorMin = new Vector2(0.1f, 0.1f);
            iconRect.anchorMax = new Vector2(0.9f, 0.9f);
            iconRect.offsetMin = iconRect.offsetMax = Vector2.zero;
            Image icon = iconRect.gameObject.AddComponent<Image>();
            icon.preserveAspect = true;
            icon.raycastTarget = false;

            RectTransform countRect = NewRect("Count", slot);
            countRect.anchorMin = new Vector2(0f, 0f);
            countRect.anchorMax = new Vector2(1f, 0.4f);
            countRect.offsetMin = new Vector2(4f, 2f);
            countRect.offsetMax = new Vector2(-6f, 0f);
            Text text = countRect.gameObject.AddComponent<Text>();
            text.font = font;
            text.fontSize = Mathf.RoundToInt(size * 0.3f);
            text.alignment = TextAnchor.LowerRight;
            text.color = Color.white;
            text.raycastTarget = false;
            Outline outline = countRect.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.9f);

            // 쓰던 횃불의 남은 시간 (LIT-01)
            RectTransform wear = WearBar.Create(slot);

            views.Add(new SlotView { Frame = frame, Icon = icon, Count = text, Wear = wear });
        }
        BuildDragIcon();
    }

    // 끄는 동안 마우스를 따라오는 아이콘. 다른 UI 위에 그려지고, 놓을 곳 판정을 가리지 않게 레이캐스트를 받지 않는다
    private void BuildDragIcon()
    {
        Transform root = bar.GetComponentInParent<Canvas>().rootCanvas.transform;
        RectTransform rect = NewRect("DragIcon", root);
        rect.sizeDelta = Vector2.one * config.SlotSize * 0.8f;
        dragIcon = rect.gameObject.AddComponent<Image>();
        dragIcon.preserveAspect = true;
        dragIcon.raycastTarget = false;
        dragIcon.color = new Color(1f, 1f, 1f, config.DragIconAlpha);
        dragIcon.enabled = false;
    }

    // 커서가 비었으면 그 칸을 들고, 들고 있으면 그 칸에 놓는다(합치기·바꾸기 포함)
    private void LeftClick(int index)
    {
        if (held.HasItem)
        {
            held.PlaceAt(index);
        }
        else
        {
            held.PickUp(index);
        }
    }

    // 들고 있으면 원래 칸으로 되돌리고, 비었으면 도구 들기 (INV-02)
    private void RightClick(int index)
    {
        if (held.HasItem)
        {
            held.ReturnToOrigin();
        }
        else
        {
            equipment.TryEquipFromInventory(index);
        }
    }

    private void BeginDrag(int index, PointerEventData eventData)
    {
        // 커서에 든 동안에는 끌어서 버리기를 하지 않는다 (땅 클릭으로 버림)
        if (held.HasItem || inventory.GetSlot(index).IsEmpty)
        {
            return;
        }
        dragIndex = index;
        dragIcon.sprite = inventory.GetSlot(index).Item.Icon;
        dragIcon.enabled = true;
        dragIcon.rectTransform.SetAsLastSibling();
        views[index].Icon.color = new Color(1f, 1f, 1f, config.DragSourceAlpha);
        MoveDrag(eventData);
    }

    private void MoveDrag(PointerEventData eventData)
    {
        if (dragIndex >= 0)
        {
            dragIcon.rectTransform.position = eventData.position;
        }
    }

    private void EndDrag(PointerEventData eventData)
    {
        if (dragIndex < 0)
        {
            return;
        }
        int index = dragIndex;
        dragIndex = -1;
        dragIcon.enabled = false;
        views[index].Icon.color = Color.white;
        // 화면 UI(칸 줄·제작 목록 등) 위에서 놓으면 아무 일도 없다. 땅 위에서 놓았을 때만 버린다
        if (eventData.pointerCurrentRaycast.gameObject == null)
        {
            dropper.TryDrop(index);
        }
    }

    private void Refresh(int index)
    {
        Draw(index);
        views[index].FlashUntil = Time.unscaledTime + config.FlashSeconds;
    }

    private void Draw(int index)
    {
        Inventory.Slot slot = inventory.GetSlot(index);
        SlotView view = views[index];
        bool empty = slot.IsEmpty;
        view.Icon.enabled = !empty;
        view.Icon.sprite = empty ? null : slot.Item.Icon;
        // 1개일 때는 숫자를 감춘다
        view.Count.text = !empty && slot.Count > 1 ? slot.Count.ToString() : string.Empty;
        WearBar.Set(view.Wear, empty ? null : slot.Item, slot.Used);
    }

    private static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }
}
