using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 가방 칸 하나의 표시: 아이콘, 개수(2개 이상일 때), 들어왔을 때 깜빡임.
// 클릭·마우스 올림은 직접 처리하지 않고 창(InventoryWindowUI)에 알린다.
public class InventorySlotUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private InventoryConfig config;
    [SerializeField] private Image icon;
    [SerializeField] private Text countLabel;

    [Tooltip("깜빡일 때 켜지는 흰 덮개")]
    [SerializeField] private Image flashOverlay;

    [Tooltip("깜빡임이 가장 밝을 때 덮개 투명도")]
    [SerializeField] private float flashAlpha = 0.6f;

    private float flashTimeLeft;

    public event Action<InventorySlotUI> Clicked;
    public event Action<InventorySlotUI> PointerEntered;
    public event Action<InventorySlotUI> PointerExited;

    // 가방 칸 번호. 창이 만들 때 정한다
    public int Index { get; set; }

    public void Show(Inventory.Slot slot, bool flash)
    {
        bool empty = slot.IsEmpty;
        icon.enabled = !empty;
        icon.sprite = empty ? null : slot.Item.Icon;
        // 한 개짜리는 숫자가 없어도 알 수 있어 화면을 덜 어지럽힌다. 물병은 개수 대신 남은 횟수를 보인다
        if (!empty && slot.Item.IsWaterContainer)
        {
            countLabel.text = slot.Charges.ToString();
        }
        else
        {
            countLabel.text = !empty && slot.Count > 1 ? slot.Count.ToString() : string.Empty;
        }

        if (flash)
        {
            flashTimeLeft = config.FlashDuration;
        }
        SetFlash();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // 오른쪽 클릭은 나중(제작·설치)에 다른 용도로 남겨 둔다
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            Clicked?.Invoke(this);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        PointerEntered?.Invoke(this);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        PointerExited?.Invoke(this);
    }

    private void OnDisable()
    {
        // 창을 닫았다 열면 지난 깜빡임이 남아 있지 않게 한다
        flashTimeLeft = 0f;
        SetFlash();
    }

    private void Update()
    {
        if (flashTimeLeft <= 0f)
        {
            return;
        }
        flashTimeLeft -= Time.deltaTime;
        SetFlash();
    }

    private void SetFlash()
    {
        float t = config.FlashDuration > 0f ? Mathf.Clamp01(flashTimeLeft / config.FlashDuration) : 0f;
        Color c = flashOverlay.color;
        c.a = flashAlpha * t;
        flashOverlay.color = c;
    }
}
