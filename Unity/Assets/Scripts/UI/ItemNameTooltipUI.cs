using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 인벤토리·장비 칸에 마우스를 올리면 칸 위에 아이템 이름만 작게 띄운다 (세부 기획서 UX-01 R9).
// 빈 칸이거나 커서에 아이템을 들고 있으면 띄우지 않는다(드는 중에는 이름보다 놓을 자리가 중요해서).
// 칸 내용은 마우스를 올린 채로도 바뀔 수 있어(클릭해서 들기 등) 매 프레임 다시 본다.
public class ItemNameTooltipUI : MonoBehaviour
{
    [SerializeField] private HeldItem held;
    [SerializeField] private Font font;

    [Tooltip("글자 크기 (1920×1080 기준 픽셀)")]
    [SerializeField] private int fontSize = 22;

    [Tooltip("칸 위쪽 가장자리에서 띄우는 거리 (픽셀)")]
    [SerializeField] private float gap = 6f;

    private Text label;
    private SlotHover hovered;

    // 칸 하나의 마우스 들어옴·나감. 칸을 만드는 UI가 붙이고 그 칸의 아이템을 알려 준다
    public sealed class SlotHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public ItemNameTooltipUI Tooltip;
        public Func<ItemData> Item;

        public void OnPointerEnter(PointerEventData eventData)
        {
            Tooltip.hovered = this;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (Tooltip.hovered == this)
            {
                Tooltip.hovered = null;
            }
        }

        private void OnDisable()
        {
            if (Tooltip != null && Tooltip.hovered == this)
            {
                Tooltip.hovered = null;
            }
        }
    }

    public void Attach(GameObject slot, Func<ItemData> item)
    {
        SlotHover hover = slot.AddComponent<SlotHover>();
        hover.Tooltip = this;
        hover.Item = item;
    }

    private void Awake()
    {
        var go = new GameObject("ItemName", typeof(RectTransform));
        go.transform.SetParent(transform, false);
        RectTransform rect = (RectTransform)go.transform;
        rect.pivot = new Vector2(0.5f, 0f);
        rect.sizeDelta = new Vector2(300f, fontSize * 1.6f);
        label = go.AddComponent<Text>();
        label.font = font;
        label.fontSize = fontSize;
        label.alignment = TextAnchor.LowerCenter;
        label.horizontalOverflow = HorizontalWrapMode.Overflow;
        label.color = new Color(0.95f, 0.91f, 0.8f, 1f);
        label.raycastTarget = false;
        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
        label.enabled = false;
    }

    private void LateUpdate()
    {
        ItemData item = hovered != null && hovered.Item != null ? hovered.Item() : null;
        if (item == null || held.HasItem)
        {
            label.enabled = false;
            return;
        }
        label.text = item.DisplayName;
        label.enabled = true;
        // 칸 위쪽 가장자리 가운데에 붙인다
        RectTransform slot = (RectTransform)hovered.transform;
        Vector3[] corners = new Vector3[4];
        slot.GetWorldCorners(corners);
        Vector3 top = (corners[1] + corners[2]) * 0.5f;
        label.rectTransform.position = top + Vector3.up * gap * slot.lossyScale.y;
    }
}
