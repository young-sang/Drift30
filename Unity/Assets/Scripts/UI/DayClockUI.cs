using UnityEngine;
using UnityEngine.UI;

// 오른쪽 위 둥근 시계 (세부 기획서 TIM-01 Q3, 굶지마식).
// 항해 시계의 눈금과 기호가 시간대를 나타낸다. 바늘은 맨 위에서 시작해 하루에 한 바퀴 돈다.
public class DayClockUI : MonoBehaviour
{
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private SurvivalConfig gaugeConfig;
    [SerializeField] private RectTransform root;
    [SerializeField] private Font font;

    [Tooltip("겨울 동안 시간대 글자 뒤에 \"· 겨울\"을 붙인다(WIN-01). 비우면 붙이지 않는다")]
    [SerializeField] private WinterCycle winter;

    [Header("시계 그림")]
    [SerializeField] private Sprite frameSprite;
    [SerializeField] private Sprite handSprite;
    [SerializeField] private Sprite phaseInlaySprite;
    [SerializeField] private Sprite dawnSprite;
    [SerializeField] private Sprite daySprite;
    [SerializeField] private Sprite duskSprite;
    [SerializeField] private Sprite nightSprite;

    private static readonly Color Ivory = new Color(1f, 0.94f, 0.8f);
    private static readonly Color Engraved = new Color(0.65f, 0.59f, 0.48f);
    private Image[] phaseMarks;
    private RectTransform hand;
    private Text dayLabel;
    private Text phaseLabel;
    private int shownDay = -1;

    private void Awake()
    {
        TimeConfig config = timeManager.Config;
        float d = config.ClockDiameter;
        float gaugeWidth = gaugeConfig.GaugeDiameter * 2f + gaugeConfig.GaugeSpacing;
        root.anchorMin = root.anchorMax = new Vector2(1f, 1f);
        root.pivot = new Vector2(1f, 1f);
        // 게이지 묶음 왼쪽에, 높이 가운데를 게이지와 맞춘다
        root.anchoredPosition = new Vector2(
            -(gaugeConfig.GaugeMargin + gaugeWidth + gaugeConfig.GaugeSpacing),
            -(gaugeConfig.GaugeMargin - (d - gaugeConfig.GaugeDiameter) * 0.5f));
        root.sizeDelta = new Vector2(d, d);

        NewImage("Face", root, frameSprite != null ? frameSprite : UiShapes.Circle,
            frameSprite != null ? Color.white : new Color(0.13f, 0.15f, 0.16f), Vector2.one * d);
        float len = config.DayLength;
        phaseMarks = new Image[4];
        AddPhase(TimeManager.Phase.Dawn, dawnSprite, d, 0f, config.DawnEnd / len, config.DawnColor);
        AddPhase(TimeManager.Phase.Day, daySprite, d, config.DawnEnd / len, config.DayEnd / len, config.DayColor);
        AddPhase(TimeManager.Phase.Dusk, duskSprite, d, config.DayEnd / len, config.DuskEnd / len, config.DuskColor);
        AddPhase(TimeManager.Phase.Night, nightSprite, d, config.DuskEnd / len, 1f, config.NightSegmentColor);

        // 바늘을 바깥쪽에 두어 날짜와 시간대 기호 영역을 비운다.
        hand = NewRect("Hand", root);
        hand.anchorMin = hand.anchorMax = new Vector2(0.5f, 0.5f);
        hand.sizeDelta = Vector2.one * d;
        if (handSprite == null)
        {
            NewImage("Needle", hand, null, Ivory, new Vector2(d * 0.03f, d * 0.09f))
                .rectTransform.anchoredPosition = Vector2.up * (d * 0.39f);
        }
        else
        {
            NewImage("Needle", hand, handSprite, Color.white, Vector2.one * d);
        }

        RectTransform labelRect = NewRect("Day", root);
        labelRect.anchorMin = labelRect.anchorMax = new Vector2(0.5f, 0.5f);
        labelRect.sizeDelta = new Vector2(d * 0.43f, d * 0.36f);
        dayLabel = labelRect.gameObject.AddComponent<Text>();
        dayLabel.font = font;
        dayLabel.fontSize = Mathf.RoundToInt(d * 0.32f);
        dayLabel.resizeTextForBestFit = true;
        dayLabel.resizeTextMinSize = 1;
        dayLabel.resizeTextMaxSize = dayLabel.fontSize;
        dayLabel.fontStyle = FontStyle.Bold;
        dayLabel.alignment = TextAnchor.MiddleCenter;
        dayLabel.color = Ivory;
        dayLabel.raycastTarget = false;
        labelRect.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.9f);

        RectTransform phaseRect = NewRect("PhaseLabel", root);
        phaseRect.anchorMin = phaseRect.anchorMax = new Vector2(0.5f, 0f);
        phaseRect.pivot = new Vector2(0.5f, 1f);
        phaseRect.anchoredPosition = Vector2.down * (d * 0.025f);
        phaseRect.sizeDelta = new Vector2(d, d * 0.28f);
        phaseLabel = phaseRect.gameObject.AddComponent<Text>();
        phaseLabel.font = font;
        phaseLabel.fontSize = Mathf.RoundToInt(d * 0.19f);
        phaseLabel.fontStyle = FontStyle.Bold;
        phaseLabel.alignment = TextAnchor.MiddleCenter;
        phaseLabel.color = Ivory;
        phaseLabel.raycastTarget = false;
        phaseRect.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.9f);
    }

    private void OnEnable()
    {
        timeManager.PhaseStarted += HighlightPhase;
        if (winter != null)
        {
            winter.StageChanged += HandleStageChanged;
        }
        HighlightPhase(timeManager.CurrentPhase);
    }

    private void OnDisable()
    {
        timeManager.PhaseStarted -= HighlightPhase;
        if (winter != null)
        {
            winter.StageChanged -= HandleStageChanged;
        }
    }

    private void HandleStageChanged(WinterCycle.Stage stage)
    {
        HighlightPhase(timeManager.CurrentPhase);
    }

    private void LateUpdate()
    {
        hand.localRotation = Quaternion.Euler(0f, 0f, -timeManager.DayProgress * 360f);
        if (shownDay != timeManager.Day)
        {
            shownDay = timeManager.Day;
            dayLabel.text = shownDay.ToString();
        }
    }

    // 구간 시작 눈금과 구간 가운데 기호를 실제 시간 경계에 맞춘다.
    private void AddPhase(TimeManager.Phase phase, Sprite sprite, float diameter, float from, float to, Color color)
    {
        if (phaseInlaySprite != null && to > from)
        {
            // 가는 틈으로 인레이가 시간대 경계에서 끊겨 보이게 한다.
            float gap = Mathf.Min(0.003f, (to - from) * 0.2f);
            Image inlay = NewImage(phase + "Inlay", root, phaseInlaySprite, color, Vector2.one * diameter);
            inlay.type = Image.Type.Filled;
            inlay.fillMethod = Image.FillMethod.Radial360;
            inlay.fillOrigin = (int)Image.Origin360.Top;
            inlay.fillAmount = to - from - gap;
            inlay.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -(from + gap * 0.5f) * 360f);
        }

        RectTransform tick = NewImage(phase + "Boundary", root, null, Engraved,
            new Vector2(diameter * 0.018f, diameter * 0.055f)).rectTransform;
        tick.anchoredPosition = PositionOnFace(from, diameter * 0.355f);
        tick.localRotation = Quaternion.Euler(0f, 0f, -from * 360f);

        Image mark = NewImage(phase.ToString(), root, sprite, Engraved, Vector2.one * diameter * 0.17f);
        mark.enabled = sprite != null;
        mark.rectTransform.anchoredPosition = PositionOnFace((from + to) * 0.5f, diameter * 0.275f);
        phaseMarks[(int)phase] = mark;
    }

    private void HighlightPhase(TimeManager.Phase phase)
    {
        TimeConfig config = timeManager.Config;
        // 글자는 다른 안내 문구처럼 TimeConfig에 둔다
        string label = config.PhaseLabel(phase);
        if (winter != null && winter.IsWinter)
        {
            label += winter.Config.ClockSuffix;
        }
        Color color = phase switch
        {
            TimeManager.Phase.Dawn => config.DawnColor,
            TimeManager.Phase.Day => config.DayColor,
            TimeManager.Phase.Dusk => config.DuskColor,
            _ => config.NightSegmentColor
        };
        Color highlight = Color.Lerp(color, Ivory, 0.4f);
        if (phaseLabel != null)
        {
            phaseLabel.text = label;
            phaseLabel.color = highlight;
        }
        // Play 중 스크립트가 다시 로드되면 이전 시계에는 기호가 없을 수 있다.
        if (phaseMarks == null)
        {
            return;
        }
        for (int i = 0; i < phaseMarks.Length; i++)
        {
            phaseMarks[i].color = i == (int)phase ? highlight : Engraved;
        }
    }

    private static Vector2 PositionOnFace(float progress, float distance)
    {
        float angle = progress * 2f * Mathf.PI;
        return new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * distance;
    }

    private static Image NewImage(string name, RectTransform parent, Sprite sprite, Color color, Vector2 size)
    {
        RectTransform rect = NewRect(name, parent);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }
}
