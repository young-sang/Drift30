using UnityEngine;
using UnityEngine.UI;

// 화면 가운데 제작대 창 (세부 기획서 CRF-04). 바탕·제목만 만들고, 줄은 안쪽 CraftingPanelUI(제작대 목록, 항상 펼침)가 그린다.
// WorkbenchUser가 창을 열고 닫는 것을 구독해 보이고 숨긴다. 창이 열려도 게임 시간은 흐른다.
// 베틀 창(NOM-03)은 이 컴포넌트를 하나 더 두고 source = Loom으로 한다. 연 시설의 목록이 같을 때만 보인다.
public class WorkbenchWindowUI : MonoBehaviour
{
    [SerializeField] private WorkbenchUser user;
    [SerializeField] private CraftingConfig config;

    [Tooltip("이 창이 보일 시설의 제작법 목록. 안쪽 CraftingPanelUI의 source와 같게 둔다")]
    [SerializeField] private CraftingPanelUI.RecipeSource source = CraftingPanelUI.RecipeSource.Workbench;

    [Tooltip("숨기고 보일 창 전체 (처음에는 꺼 둔다)")]
    [SerializeField] private RectTransform window;

    [Tooltip("창 안에서 줄을 그릴 칸. CraftingPanelUI가 붙어 있다")]
    [SerializeField] private RectTransform panel;

    [SerializeField] private Sprite backgroundSprite;
    [SerializeField] private Font font;
    [SerializeField] private Color backgroundColor = new Color(0.1f, 0.08f, 0.06f, 0.92f);

    [Tooltip("창 안쪽 여백과 제목 높이 (1920×1080 기준 픽셀)")]
    [SerializeField] private float padding = 20f;
    [SerializeField] private float titleHeight = 48f;

    [Tooltip("화면 가운데에서 창 가운데까지. 가운데 서 있는 플레이어를 가리지 않게 위로 올린다")]
    [SerializeField] private Vector2 offset = new Vector2(0f, 310f);

    [Tooltip("창 윗변과 화면 위 끝 사이 최소 여백 (1920×1080 기준 픽셀). 줄이 늘어 창이 커지면 그만큼 아래로 내린다 (NOM-03)")]
    [SerializeField] private float topMargin = 16f;

    private void Awake()
    {
        Layout();
        window.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        user.OpenChanged += HandleOpenChanged;
    }

    private void OnDisable()
    {
        user.OpenChanged -= HandleOpenChanged;
    }

    private void HandleOpenChanged(bool open)
    {
        window.gameObject.SetActive(open && user.Current != null && user.Current.Source == source);
    }

    // 제작법 수에 맞춰 창 크기를 정하고 바탕·제목을 놓는다
    private void Layout()
    {
        int count = CraftingPanelUI.Recipes(config, source).Length;
        float rowsHeight = count * config.RowHeight + Mathf.Max(0, count - 1) * config.RowSpacing;
        window.anchorMin = window.anchorMax = window.pivot = new Vector2(0.5f, 0.5f);
        Vector2 size = new Vector2(config.PanelWidth + padding * 2f, rowsHeight + titleHeight + padding * 2f);
        window.sizeDelta = size;
        // 화면 높이의 절반에서 여백·창 반 높이를 뺀 곳보다 위로 가면 윗부분(제목)이 잘린다
        float canvasHalfHeight = ((RectTransform)window.parent).rect.height * 0.5f;
        Vector2 position = offset;
        if (canvasHalfHeight > 0f)
        {
            position.y = Mathf.Min(position.y, canvasHalfHeight - topMargin - size.y * 0.5f);
        }
        window.anchoredPosition = position;

        Image background = window.GetComponent<Image>();
        if (background == null)
        {
            background = window.gameObject.AddComponent<Image>();
        }
        background.sprite = backgroundSprite;
        background.type = backgroundSprite != null ? Image.Type.Sliced : Image.Type.Simple;
        background.color = backgroundColor;
        // 창 위 클릭이 땅(버리기·놓기)으로 새지 않게 막는다
        background.raycastTarget = true;

        Text title = MenuWidgets.Label("Title", window, font, 30, Vector2.zero, new Vector2(config.PanelWidth, titleHeight), config.TitleFor(source));
        RectTransform titleRect = title.rectTransform;
        titleRect.anchorMin = titleRect.anchorMax = titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0f, -padding);

        panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0f);
        panel.anchoredPosition = new Vector2(0f, padding);
    }
}
