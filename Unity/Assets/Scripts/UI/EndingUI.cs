using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 구조선 엔딩의 확인 창과 엔딩 화면 (세부 기획서 END-01 → SYS-04). EndingController의 event만 받아 그린다.
// 확인 창: "배를 부른다? 섬을 떠나면 돌아올 수 없다." [배를 부른다] [그만둔다]. Esc는 [그만둔다]와 같다.
// 엔딩: 게임 오버 화면과 같은 틀(어두운 덮개 + 가운데 글)에 글이 한 줄씩 나타나고, 마지막에 날짜 줄과 [제목으로].
// 시간이 멈춘 채 진행되므로 줄 나타내기는 실제 시간(unscaledDeltaTime)으로 센다.
public class EndingUI : MonoBehaviour
{
    [SerializeField] private EndingController controller;
    [SerializeField] private EndingConfig config;
    [SerializeField] private RectTransform root;
    [SerializeField] private Font font;

    // 1920×1080 기준 배치
    private const int LineFontSize = 38;
    private const float LineStep = 70f;
    private static readonly Color EndingDim = new Color(0f, 0f, 0f, 0.92f);

    private RectTransform confirmPanel;
    private RectTransform endingPanel;
    private Text[] lines;
    private GameObject toTitleButton;
    private float elapsed;
    private bool playing;

    public bool IsConfirmOpen => confirmPanel != null && confirmPanel.gameObject.activeSelf;
    public bool IsEndingShown => endingPanel != null && endingPanel.gameObject.activeSelf;

    private void Awake()
    {
        BuildConfirm();
        BuildEnding();
        confirmPanel.gameObject.SetActive(false);
        endingPanel.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        controller.ConfirmChanged += HandleConfirmChanged;
        controller.Ended += HandleEnded;
    }

    private void OnDisable()
    {
        controller.ConfirmChanged -= HandleConfirmChanged;
        controller.Ended -= HandleEnded;
    }

    // Esc는 LateUpdate에서 읽는다. 창이 떠 있는 동안 꺼 둔 Esc 메뉴가 이 프레임의 Update를 이미 건너뛴 뒤라,
    // 닫으면서 메뉴를 다시 켜도 같은 Esc로 메뉴가 열리지 않는다
    private void LateUpdate()
    {
        Keyboard keyboard = Keyboard.current;
        if (IsConfirmOpen && keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            controller.Cancel();
        }
    }

    private void Update()
    {
        // 시간이 멈춰도 Update는 돈다
        Keyboard keyboard = Keyboard.current;
        if (!IsEndingShown)
        {
            return;
        }
        if (playing)
        {
            elapsed += Time.unscaledDeltaTime;
            Reveal();
        }
        else if (keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))
        {
            controller.ToTitle();
        }
    }

    private void HandleConfirmChanged(bool open)
    {
        confirmPanel.gameObject.SetActive(open);
        if (open)
        {
            confirmPanel.SetAsLastSibling();
        }
    }

    private void HandleEnded(int day)
    {
        lines[lines.Length - 1].text = string.Format(config.LeftFormat, day);
        foreach (Text line in lines)
        {
            SetAlpha(line, 0f);
        }
        toTitleButton.SetActive(false);
        elapsed = 0f;
        playing = true;
        endingPanel.gameObject.SetActive(true);
        endingPanel.SetAsLastSibling();
    }

    // 줄 i는 firstLineDelay + i × lineInterval부터 lineFade 동안 나타난다. 마지막 줄이 다 나오면 [제목으로]
    private void Reveal()
    {
        for (int i = 0; i < lines.Length; i++)
        {
            float start = config.FirstLineDelay + i * config.LineInterval;
            SetAlpha(lines[i], Mathf.Clamp01((elapsed - start) / config.LineFade));
        }
        float end = config.FirstLineDelay + (lines.Length - 1) * config.LineInterval + config.LineFade;
        if (elapsed >= end)
        {
            playing = false;
            toTitleButton.SetActive(true);
        }
    }

    private void BuildConfirm()
    {
        confirmPanel = MenuWidgets.Panel("RiftConfirm", root, MenuWidgets.DimColor);
        MenuWidgets.Label("Message", confirmPanel, font, 40, new Vector2(0f, 60f), new Vector2(1100f, 70f), config.ConfirmText);
        MenuWidgets.Button("Yes", confirmPanel, font, new Vector2(-150f, -40f), config.ConfirmYes, controller.Confirm);
        MenuWidgets.Button("No", confirmPanel, font, new Vector2(150f, -40f), config.ConfirmNo, controller.Cancel);
    }

    private void BuildEnding()
    {
        endingPanel = MenuWidgets.Panel("Ending", root, EndingDim);
        string[] texts = config.EndingLines;
        int count = texts.Length + 1;
        lines = new Text[count];
        // 줄 묶음 전체를 화면 가운데보다 조금 위에 두고, 아래에 [제목으로] 자리를 남긴다
        float top = (count - 1) * LineStep * 0.5f + 60f;
        for (int i = 0; i < count; i++)
        {
            string text = i < texts.Length ? texts[i] : "";
            lines[i] = MenuWidgets.Label("Line" + i, endingPanel, font, LineFontSize,
                new Vector2(0f, top - i * LineStep), new Vector2(1400f, 60f), text);
        }
        toTitleButton = MenuWidgets.Button("ToTitle", endingPanel, font,
            new Vector2(0f, top - count * LineStep - 50f), config.ToTitleText, controller.ToTitle).gameObject;
    }

    private static void SetAlpha(Text text, float alpha)
    {
        Color color = text.color;
        color.a = alpha;
        text.color = color;
        Outline outline = text.GetComponent<Outline>();
        if (outline != null)
        {
            Color effect = outline.effectColor;
            effect.a = 0.9f * alpha;
            outline.effectColor = effect;
        }
    }
}
