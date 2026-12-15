using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 조작법 카드 (세부 기획서 UX-04 3-1). 새 판을 시작하면 시간을 멈추고 화면 가운데에 한 장 띄운다.
// 위: 조작 키, 아래: 첫날 할 일 5줄, [시작하기]. 버튼 클릭이나 Enter로 닫으면 시간이 흐른다.
// Esc 메뉴의 [조작법]도 이 카드를 띄운다. 그때는 메뉴가 이미 시간을 멈췄으므로 시간·조작은 건드리지 않는다.
// Esc로 닫기는 PauseMenuUI가 맡는다 — 같은 프레임에 두 곳이 Esc를 읽으면 닫히자마자 메뉴가 열리기 때문.
public class GuideCardUI : MonoBehaviour
{
    [SerializeField] private MenuConfig config;
    [SerializeField] private RectTransform root;
    [SerializeField] private Font font;

    [Tooltip("시작할 때 카드가 열린 동안 끌 조작. Esc 메뉴와 같은 목록")]
    [SerializeField] private Behaviour[] disableWhileOpen = new Behaviour[0];

    // 1920×1080 기준 배치. 글만 쓰는 카드라 수치는 화면 배치용이다
    private static readonly Vector2 BoxSize = new Vector2(1040f, 820f);
    private static readonly Color BoxColor = new Color(0.13f, 0.11f, 0.09f, 1f);
    private static readonly Color KeyColor = new Color(0.98f, 0.82f, 0.55f, 1f);
    private static readonly Color HintColor = new Color(0.8f, 0.8f, 0.8f, 1f);
    private const int RowFontSize = 28;
    private const float KeyRowStep = 46f;
    private const float TaskRowStep = 40f;

    private RectTransform panel;
    private Text buttonLabel;
    private bool pausedByCard;
    private float previousTimeScale = 1f;

    public bool IsOpen => panel != null && panel.gameObject.activeSelf;

    private void Awake()
    {
        Build();
        panel.gameObject.SetActive(false);
    }

    private void Start()
    {
        // 제목 화면 [새로 시작]으로 들어온 판에서만 한 번
        if (GameSession.ShowGuide)
        {
            GameSession.ShowGuide = false;
            Show(true);
        }
    }

    private void Update()
    {
        // 시간이 멈춰도 Update는 돈다
        Keyboard keyboard = Keyboard.current;
        if (IsOpen && keyboard != null
            && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))
        {
            Close();
        }
    }

    // pauseGame: 시작할 때처럼 카드가 시간을 직접 멈출지. Esc 메뉴에서 열 때는 false
    public void Show(bool pauseGame)
    {
        if (IsOpen)
        {
            return;
        }
        pausedByCard = pauseGame;
        // 시작할 때는 [시작하기], Esc 메뉴에서 다시 볼 때는 [돌아가기]
        buttonLabel.text = pauseGame ? config.GuideStartText : config.GuideCloseText;
        if (pauseGame)
        {
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            SetControls(false);
        }
        panel.gameObject.SetActive(true);
        panel.SetAsLastSibling();
    }

    public void Close()
    {
        if (!IsOpen)
        {
            return;
        }
        panel.gameObject.SetActive(false);
        if (pausedByCard)
        {
            pausedByCard = false;
            SetControls(true);
            Time.timeScale = previousTimeScale;
        }
    }

    private void Build()
    {
        panel = MenuWidgets.Panel("GuideCard", root, MenuWidgets.DimColor);

        RectTransform box = MenuWidgets.Rect("Box", panel);
        box.anchorMin = box.anchorMax = new Vector2(0.5f, 0.5f);
        box.sizeDelta = BoxSize;
        box.anchoredPosition = Vector2.zero;
        Image boxImage = box.gameObject.AddComponent<Image>();
        boxImage.color = BoxColor;
        boxImage.raycastTarget = false;

        MenuWidgets.Label("Title", box, font, 44, new Vector2(0f, 350f), new Vector2(900f, 60f), config.GuideTitle);

        // 키는 오른쪽 맞춤, 하는 일은 왼쪽 맞춤으로 두 칸을 만든다
        float y = 280f;
        MenuConfig.GuideKey[] keys = config.GuideKeys;
        for (int i = 0; i < keys.Length; i++)
        {
            Text key = MenuWidgets.Label("Key" + i, box, font, RowFontSize, new Vector2(-300f, y), new Vector2(220f, KeyRowStep), keys[i].Key);
            key.alignment = TextAnchor.MiddleRight;
            key.color = KeyColor;
            Text action = MenuWidgets.Label("Action" + i, box, font, RowFontSize, new Vector2(140f, y), new Vector2(620f, KeyRowStep), keys[i].Action);
            action.alignment = TextAnchor.MiddleLeft;
            y -= KeyRowStep;
        }

        Text hint = MenuWidgets.Label("Hint", box, font, 24, new Vector2(0f, y - 4f), new Vector2(960f, 40f), config.GuideHint);
        hint.color = HintColor;

        y -= 59f;
        Text tasksTitle = MenuWidgets.Label("TasksTitle", box, font, 32, new Vector2(0f, y), new Vector2(900f, 48f), config.GuideTasksTitle);
        tasksTitle.color = KeyColor;
        y -= 45f;
        string[] tasks = config.GuideTasks;
        for (int i = 0; i < tasks.Length; i++)
        {
            Text task = MenuWidgets.Label("Task" + i, box, font, RowFontSize, new Vector2(40f, y), new Vector2(620f, TaskRowStep), tasks[i]);
            task.alignment = TextAnchor.MiddleLeft;
            y -= TaskRowStep;
        }

        Button start = MenuWidgets.Button("Start", box, font, new Vector2(0f, -345f), config.GuideStartText, Close);
        buttonLabel = start.GetComponentInChildren<Text>();
    }

    private void SetControls(bool enabled)
    {
        foreach (Behaviour behaviour in disableWhileOpen)
        {
            if (behaviour != null)
            {
                behaviour.enabled = enabled;
            }
        }
    }
}
