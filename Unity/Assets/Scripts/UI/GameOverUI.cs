using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 게임 오버 화면 (세부 기획서 SUR-01 Q4, GAME_SPEC 5-6). 화면을 어둡게 덮어 아래 UI 클릭을 막고,
// "쓰러졌다", 버틴 시간, [다시 하기]를 보여 준다. 클릭이나 Enter로 다시 시작을 맡긴다.
public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameOverController controller;
    [SerializeField] private SurvivalConfig config;
    [SerializeField] private RectTransform panel;
    [SerializeField] private Font font;

    [Tooltip("있으면 버틴 기간을 날짜로 보여 준다 (TIM-01)")]
    [SerializeField] private TimeManager timeManager;

    [SerializeField] private Color dimColor = new Color(0f, 0f, 0f, 0.75f);
    [SerializeField] private Color buttonColor = new Color(0.55f, 0.42f, 0.28f, 1f);

    private Text survivedLabel;
    private Text titleLabel;

    private void Awake()
    {
        Build();
        panel.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        controller.GameOver += Show;
    }

    private void OnDisable()
    {
        controller.GameOver -= Show;
    }

    private void Update()
    {
        // 시간이 멈춰도 Update는 돈다
        Keyboard keyboard = Keyboard.current;
        if (panel.gameObject.activeSelf && keyboard != null
            && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))
        {
            controller.Restart();
        }
    }

    private void Show(float survivedSeconds)
    {
        if (timeManager != null)
        {
            // "N일째에 쓰러졌다" 아래에 쓰러진 이유 한 줄 (UX-04)
            titleLabel.text = string.Format(timeManager.Config.FellFormat, timeManager.Day);
            survivedLabel.text = config.CauseText(controller.Cause);
        }
        else
        {
            int total = Mathf.FloorToInt(survivedSeconds);
            survivedLabel.text = string.Format(config.SurvivedFormat, total / 60, total % 60);
        }
        panel.gameObject.SetActive(true);
        panel.SetAsLastSibling();
    }

    private void Build()
    {
        panel.anchorMin = Vector2.zero;
        panel.anchorMax = Vector2.one;
        panel.offsetMin = panel.offsetMax = Vector2.zero;
        Image dim = panel.gameObject.AddComponent<Image>();
        dim.color = dimColor;
        // 아래 제작 목록·인벤토리를 누를 수 없게 화면 전체가 클릭을 받는다
        dim.raycastTarget = true;

        titleLabel = NewText("Title", 64, new Vector2(0f, 90f), new Vector2(1000f, 90f));
        titleLabel.text = config.GameOverTitle;
        survivedLabel = NewText("Survived", 32, new Vector2(0f, 10f), new Vector2(800f, 50f));

        RectTransform buttonRect = NewRect("Restart", panel);
        buttonRect.anchorMin = buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.sizeDelta = new Vector2(220f, 64f);
        buttonRect.anchoredPosition = new Vector2(0f, -80f);
        Image image = buttonRect.gameObject.AddComponent<Image>();
        image.color = buttonColor;
        Button button = buttonRect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(controller.Restart);
        Text label = NewTextIn(buttonRect, "Label", 30);
        label.text = config.RestartText;
    }

    private Text NewText(string name, int size, Vector2 position, Vector2 boxSize)
    {
        RectTransform rect = NewRect(name, panel);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = boxSize;
        rect.anchoredPosition = position;
        return Style(rect.gameObject.AddComponent<Text>(), size);
    }

    private Text NewTextIn(RectTransform parent, string name, int size)
    {
        RectTransform rect = NewRect(name, parent);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return Style(rect.gameObject.AddComponent<Text>(), size);
    }

    private Text Style(Text text, int size)
    {
        text.font = font;
        text.fontSize = size;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;
        Outline outline = text.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
        return text;
    }

    private static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }
}
