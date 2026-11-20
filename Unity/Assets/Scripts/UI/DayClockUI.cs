using UnityEngine;
using UnityEngine.UI;

// 오른쪽 위 둥근 시계 (세부 기획서 TIM-01 Q3, 굶지마식).
// 안쪽 고리가 새벽·낮·해질녘·밤 구간 색으로 나뉘고, 바늘이 하루에 한 바퀴 돈다(맨 위 = 새벽 시작). 가운데 날짜.
// 생존 게이지 묶음의 왼쪽에 놓는다. 테두리·바늘 그림을 비우면 코드로 그린 원과 막대로 대신한다.
public class DayClockUI : MonoBehaviour
{
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private SurvivalConfig gaugeConfig;
    [SerializeField] private RectTransform root;
    [SerializeField] private Font font;

    [Header("그림 (없으면 코드 모양)")]
    [SerializeField] private Sprite frameSprite;
    [SerializeField] private Sprite handSprite;
    [SerializeField] private Sprite dialSprite;
    [SerializeField] private Sprite bandSprite;

    [SerializeField] private Color backColor = new Color(0.1f, 0.08f, 0.06f, 0.8f);
    [SerializeField] private Color innerColor = new Color(0.16f, 0.12f, 0.09f, 0.95f);
    [SerializeField] private Color handColor = new Color(0.95f, 0.92f, 0.85f);

    [Tooltip("가운데 어두운 원 크기 (지름 대비)")]
    [SerializeField] private float innerRatio = 0.6f;

    private RectTransform hand;
    private Text dayLabel;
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

        Sprite circle = UiShapes.Circle;
        NewImage("Back", root, circle, backColor, Vector2.one * d);
        float len = config.DayLength;
        Sprite band = bandSprite != null ? bandSprite : circle;
        Segment(band, d, 0f, config.DawnEnd, len, config.DawnColor);
        Segment(band, d, config.DawnEnd, config.DayEnd, len, config.DayColor);
        Segment(band, d, config.DayEnd, config.DuskEnd, len, config.DuskColor);
        Segment(band, d, config.DuskEnd, len, len, config.NightSegmentColor);
        // 바늘: 아래쪽 끝이 가운데에 오고 위로 뻗는다. 안쪽 원 아래에 두어 고리 위로만 보이게 해 날짜를 가리지 않는다
        Image handImage = NewImage("Hand", root, handSprite, handSprite != null ? Color.white : handColor,
            handSprite != null ? Vector2.one * d : new Vector2(d * 0.05f, d * 0.46f));
        hand = handImage.rectTransform;
        hand.pivot = handSprite != null ? new Vector2(0.5f, 0.5f) : new Vector2(0.5f, 0f);
        if (handSprite != null)
        {
            handImage.preserveAspect = true;
        }
        NewImage("Inner", root, dialSprite != null ? dialSprite : circle,
            dialSprite != null ? Color.white : innerColor, Vector2.one * d * innerRatio);

        if (frameSprite != null)
        {
            NewImage("Frame", root, frameSprite, Color.white, Vector2.one * d);
        }

        RectTransform labelRect = NewRect("Day", root);
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = labelRect.offsetMax = Vector2.zero;
        dayLabel = labelRect.gameObject.AddComponent<Text>();
        dayLabel.font = font;
        dayLabel.fontSize = Mathf.RoundToInt(d * 0.3f);
        dayLabel.alignment = TextAnchor.MiddleCenter;
        dayLabel.color = new Color(1f, 0.94f, 0.8f);
        dayLabel.raycastTarget = false;
        labelRect.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.9f);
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

    // 맨 위에서 시계 방향으로 [from, to) 구간만 칠한 고리 조각
    private void Segment(Sprite band, float d, float from, float to, float length, Color color)
    {
        Image image = NewImage("Segment", root, band, color, Vector2.one * d * 0.94f);
        image.type = Image.Type.Filled;
        image.fillMethod = Image.FillMethod.Radial360;
        image.fillOrigin = (int)Image.Origin360.Top;
        image.fillClockwise = true;
        image.fillAmount = (to - from) / length;
        image.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -from / length * 360f);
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
