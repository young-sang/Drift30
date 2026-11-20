using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 화면 아래 가운데에 인벤토리 칸 줄을 항상 보여 준다 (세부 기획서 INV-01).
// 칸은 시작할 때 설정 칸 수만큼 만든다. 인벤토리의 Changed만 구독해 바뀐 칸을 다시 그린다.
// 오른쪽 전용 칸 묶음과 합쳐 가운데에 오도록 왼쪽으로 민다. 칸을 우클릭하면 손에 들기를 맡긴다 (INV-02).
public class InventoryBarUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private InventoryConfig config;

    [Tooltip("우클릭한 칸을 전용 칸으로 옮긴다 (INV-02)")]
    [SerializeField] private PlayerEquipment equipment;

    [Tooltip("칸들을 담을 줄. 아래 가운데에 붙여 둔다")]
    [SerializeField] private RectTransform bar;

    [Tooltip("칸 테두리 그림. 칸 그림이 오기 전에는 Unity 기본 UI 그림")]
    [SerializeField] private Sprite slotFrame;

    [SerializeField] private Color frameColor = new Color(0.16f, 0.12f, 0.09f, 0.85f);
    [SerializeField] private Color flashColor = new Color(0.95f, 0.85f, 0.55f, 1f);
    [SerializeField] private Font font;

    private readonly List<SlotView> views = new List<SlotView>();

    private sealed class SlotView
    {
        public Image Frame;
        public Image Icon;
        public Text Count;
        public float FlashUntil;
    }

    // 칸 우클릭만 알려 준다. 칸 번호는 만들 때 정해 둔다
    private sealed class SlotClick : MonoBehaviour, IPointerClickHandler
    {
        public Action Clicked;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                Clicked?.Invoke();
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
            slot.gameObject.AddComponent<SlotClick>().Clicked = () => equipment.TryEquipFromInventory(index);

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

            views.Add(new SlotView { Frame = frame, Icon = icon, Count = text });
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
    }

    private static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }
}
