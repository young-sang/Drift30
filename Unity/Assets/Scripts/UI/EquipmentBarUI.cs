using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 인벤토리 줄 오른쪽에 플레이어 전용 칸(손·모자·옷·가방)을 보여 준다 (세부 기획서 INV-02).
// 빈 칸에는 칸 이름을 흐리게 쓰고, 아이템이 들어오면 아이콘을 그린다.
// 우클릭하면 내려놓기를 PlayerEquipment에 맡긴다. 그리기는 Changed 구독으로만 한다.
public class EquipmentBarUI : MonoBehaviour
{
    [SerializeField] private PlayerEquipment equipment;
    [SerializeField] private InventoryConfig config;

    [Tooltip("커서에 든 동안 우클릭은 되돌리기 (FOD-01)")]
    [SerializeField] private HeldItem held;

    [Tooltip("칸들을 담을 줄. 인벤토리 줄과 같은 캔버스에 둔다")]
    [SerializeField] private RectTransform bar;

    [Tooltip("칸 테두리 그림. 인벤토리 칸과 같은 것")]
    [SerializeField] private Sprite slotFrame;

    [SerializeField] private Color frameColor = new Color(0.16f, 0.12f, 0.09f, 0.85f);
    [SerializeField] private Color flashColor = new Color(0.95f, 0.85f, 0.55f, 1f);
    [SerializeField] private Color labelColor = new Color(1f, 1f, 1f, 0.35f);
    [SerializeField] private Font font;

    [Tooltip("칸에 마우스를 올리면 아이템 이름 (UX-01). 비우면 띄우지 않는다")]
    [SerializeField] private ItemNameTooltipUI nameTooltip;

    private readonly List<SlotView> views = new List<SlotView>();

    private sealed class SlotView
    {
        public Image Frame;
        public Image Icon;
        public Text Label;
        public RectTransform Wear;
        public float FlashUntil;
    }

    // 칸 우클릭만 알려 준다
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
        equipment.Changed += Refresh;
        equipment.UsedChanged += Draw;
        for (int i = 0; i < views.Count; i++)
        {
            Draw((EquipSlot)i);
        }
    }

    private void OnDisable()
    {
        equipment.Changed -= Refresh;
        equipment.UsedChanged -= Draw;
    }

    private void Update()
    {
        // 바뀐 칸이 잠깐 밝았다가 돌아온다 (인벤토리 칸과 같은 깜빡임)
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
        int count = config.EquipSlotCount;
        bar.anchorMin = bar.anchorMax = new Vector2(0.5f, 0f);
        bar.pivot = new Vector2(0f, 0f);
        bar.anchoredPosition = new Vector2(config.EquipLeft, config.BottomMargin);
        bar.sizeDelta = new Vector2(config.RowWidth(count), size);

        for (int i = 0; i < count; i++)
        {
            EquipSlot kind = (EquipSlot)i;
            RectTransform slot = NewRect("Equip_" + kind, bar);
            slot.anchorMin = slot.anchorMax = new Vector2(0f, 0.5f);
            slot.pivot = new Vector2(0f, 0.5f);
            slot.sizeDelta = new Vector2(size, size);
            slot.anchoredPosition = new Vector2(i * (size + config.SlotSpacing), 0f);
            Image frame = slot.gameObject.AddComponent<Image>();
            frame.sprite = slotFrame;
            frame.type = slotFrame != null ? Image.Type.Sliced : Image.Type.Simple;
            frame.color = frameColor;
            slot.gameObject.AddComponent<SlotClick>().Clicked = () =>
            {
                if (held != null && held.HasItem)
                {
                    held.ReturnToOrigin();
                }
                else
                {
                    equipment.TryUnequip(kind);
                }
            };

            if (nameTooltip != null)
            {
                nameTooltip.Attach(slot.gameObject, () => equipment.Get(kind));
            }

            // 빈 칸 이름: 칸 그림이 오기 전 임시 표시
            RectTransform labelRect = NewRect("Label", slot);
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = labelRect.offsetMax = Vector2.zero;
            Text label = labelRect.gameObject.AddComponent<Text>();
            label.font = font;
            label.fontSize = Mathf.RoundToInt(size * 0.26f);
            label.alignment = TextAnchor.MiddleCenter;
            label.color = labelColor;
            label.raycastTarget = false;
            label.text = config.EquipLabel(kind);

            RectTransform iconRect = NewRect("Icon", slot);
            iconRect.anchorMin = new Vector2(0.1f, 0.1f);
            iconRect.anchorMax = new Vector2(0.9f, 0.9f);
            iconRect.offsetMin = iconRect.offsetMax = Vector2.zero;
            Image icon = iconRect.gameObject.AddComponent<Image>();
            icon.preserveAspect = true;
            icon.raycastTarget = false;

            // 손에 든 횃불의 남은 시간 (LIT-01)
            RectTransform wear = WearBar.Create(slot);

            views.Add(new SlotView { Frame = frame, Icon = icon, Label = label, Wear = wear });
        }
    }

    private void Refresh(EquipSlot slot)
    {
        Draw(slot);
        views[(int)slot].FlashUntil = Time.unscaledTime + config.FlashSeconds;
    }

    private void Draw(EquipSlot slot)
    {
        ItemData item = equipment.Get(slot);
        SlotView view = views[(int)slot];
        view.Icon.enabled = item != null;
        view.Icon.sprite = item != null ? item.Icon : null;
        view.Label.enabled = item == null;
        WearBar.Set(view.Wear, item, equipment.GetUsed(slot));
    }

    private static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }
}
