using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 커서에 든 아이템을 마우스 옆에 그리고, 화면 UI가 아닌 곳의 클릭을 HeldItem에 넘긴다 (세부 기획서 FOD-01).
// 왼쪽 클릭: 플레이어 그림 위면 하나 먹기, 땅이면 통째로 버리기. 우클릭: 원래 칸으로 되돌리기.
// 칸 위의 클릭은 InventoryBarUI·EquipmentBarUI가 맡는다.
public class HeldItemCursorUI : MonoBehaviour
{
    [SerializeField] private HeldItem held;
    [SerializeField] private InventoryConfig config;
    [SerializeField] private Camera worldCamera;
    [SerializeField] private Font font;

    [Tooltip("플레이어를 눌렀는지 볼 그림들 (몸·도구 든 몸)")]
    [SerializeField] private SpriteRenderer[] playerRenderers = new SpriteRenderer[0];

    [Tooltip("모닥불을 누르면 땅에 버리기 대신 연료 넣기로 넘긴다 (LIT-01)")]
    [SerializeField] private CampfireFueler fueler;

    [Tooltip("커서 끝에서 아이콘을 띄우는 거리 (픽셀). 아이콘이 클릭할 곳을 가리지 않게")]
    [SerializeField] private Vector2 iconOffset = new Vector2(18f, -18f);

    private RectTransform iconRect;
    private Image icon;
    private Text count;

    private void Awake()
    {
        Transform root = GetComponentInParent<Canvas>().rootCanvas.transform;
        iconRect = new GameObject("HeldIcon", typeof(RectTransform)).GetComponent<RectTransform>();
        iconRect.SetParent(root, false);
        iconRect.pivot = new Vector2(0f, 1f);
        iconRect.sizeDelta = Vector2.one * config.SlotSize * 0.8f;
        icon = iconRect.gameObject.AddComponent<Image>();
        icon.preserveAspect = true;
        icon.raycastTarget = false;

        RectTransform countRect = new GameObject("Count", typeof(RectTransform)).GetComponent<RectTransform>();
        countRect.SetParent(iconRect, false);
        countRect.anchorMin = Vector2.zero;
        countRect.anchorMax = new Vector2(1f, 0.4f);
        countRect.offsetMin = countRect.offsetMax = Vector2.zero;
        count = countRect.gameObject.AddComponent<Text>();
        count.font = font;
        count.fontSize = Mathf.RoundToInt(config.SlotSize * 0.3f);
        count.alignment = TextAnchor.LowerRight;
        count.color = Color.white;
        count.raycastTarget = false;
        countRect.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.9f);

        iconRect.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        held.Changed += Redraw;
        Redraw();
    }

    private void OnDisable()
    {
        held.Changed -= Redraw;
    }

    private void Redraw()
    {
        bool show = held.HasItem;
        iconRect.gameObject.SetActive(show);
        if (!show)
        {
            return;
        }
        icon.sprite = held.Item.Icon;
        count.text = held.Count > 1 ? held.Count.ToString() : string.Empty;
        iconRect.SetAsLastSibling();
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (!held.HasItem || mouse == null)
        {
            return;
        }
        Vector2 position = mouse.position.ReadValue();
        iconRect.position = position + iconOffset;
        if (IsPointerOverUI())
        {
            return;
        }
        // 심을 수 있는 것(씨앗)의 땅 클릭은 PlayerPlacer가 심기로 받는다. 버리기는 칸 끌기로 (RES-01)
        if (mouse.leftButton.wasPressedThisFrame && held.Item.IsPlantable)
        {
            return;
        }
        if (mouse.leftButton.wasPressedThisFrame)
        {
            if (fueler != null && fueler.HandleClick(worldCamera.ScreenPointToRay(position)))
            {
                return;
            }
            if (IsOnPlayer(position))
            {
                // 먹거나 감는다. 둘 다 아니면 아무 일도 없다 (FOD-01·SUR-04)
                held.UseOnPlayer();
            }
            else
            {
                held.DropAll();
            }
        }
        else if (mouse.rightButton.wasPressedThisFrame)
        {
            held.ReturnToOrigin();
        }
    }

    // 플레이어 그림의 범위(땅에 세운 그림이라 3D 상자)를 광선이 지나는지
    private bool IsOnPlayer(Vector2 screen)
    {
        Ray ray = worldCamera.ScreenPointToRay(screen);
        foreach (SpriteRenderer part in playerRenderers)
        {
            if (part != null && part.enabled && !part.forceRenderingOff && part.sprite != null
                && part.bounds.IntersectRay(ray))
            {
                return true;
            }
        }
        return false;
    }

    private static bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
