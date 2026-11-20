using UnityEngine;
using UnityEngine.UI;

// 화면 오른쪽 위 둥근 게이지 2개(배고픔·체력)와 빨리 감기 표시 (세부 기획서 SUR-01 Q2·Q5).
// 남은 양만큼 원이 시계 방향으로 차고 가운데에 숫자. 경고 기준 이하면 빨강과 원래 색을 오간다.
// 차오르는 원은 코드로 만들고, 그 위에 테두리 그림과 가운데 아이콘을 얹는다. 숫자는 게이지 아래에 둔다.
// 테두리·아이콘 그림을 비우면 예전처럼 가운데 숫자와 아래 이름 글자로 대신한다.
public class SurvivalGaugesUI : MonoBehaviour
{
    private const int CircleSize = 256;

    [SerializeField] private SurvivalStats stats;
    [SerializeField] private GameSpeed gameSpeed;
    [SerializeField] private SurvivalConfig config;
    [SerializeField] private RectTransform root;
    [SerializeField] private Font font;

    [Header("그림 (SUR-01)")]
    [Tooltip("게이지 둥근 테두리")]
    [SerializeField] private Sprite frameSprite;
    [SerializeField] private Sprite hungerIcon;
    [SerializeField] private Sprite healthIcon;

    [Tooltip("가운데 아이콘 크기 (게이지 지름 대비)")]
    [SerializeField] private float iconRatio = 0.5f;

    [SerializeField] private Color backColor = new Color(0.1f, 0.08f, 0.06f, 0.8f);
    [SerializeField] private Color innerColor = new Color(0.16f, 0.12f, 0.09f, 0.95f);

    [Tooltip("가운데 어두운 원의 크기 (게이지 지름 대비). 바깥 고리만 색으로 차 보이게")]
    [SerializeField] private float innerRatio = 0.7f;

    private Gauge hunger;
    private Gauge health;
    private Text speedLabel;

    private sealed class Gauge
    {
        public Image Fill;
        public Text Value;
        public Color BaseColor;
    }

    private void Awake()
    {
        Sprite circle = MakeCircle();
        float d = config.GaugeDiameter;
        root.anchorMin = root.anchorMax = new Vector2(1f, 1f);
        root.pivot = new Vector2(1f, 1f);
        root.anchoredPosition = new Vector2(-config.GaugeMargin, -config.GaugeMargin);
        root.sizeDelta = new Vector2(d * 2f + config.GaugeSpacing, d + d * 0.6f);

        // 왼쪽부터 배고픔·체력
        hunger = BuildGauge("Hunger", circle, 0f, config.HungerColor, config.HungerLabel, hungerIcon);
        health = BuildGauge("Health", circle, d + config.GaugeSpacing, config.HealthColor, config.HealthLabel, healthIcon);

        speedLabel = NewText("Speed", root, Mathf.RoundToInt(d * 0.26f), TextAnchor.UpperRight);
        RectTransform rect = speedLabel.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(0f, -(d + d * 0.3f));
        rect.sizeDelta = new Vector2(d * 2f, d * 0.35f);
        speedLabel.text = string.Empty;
    }

    private void OnEnable()
    {
        if (gameSpeed != null)
        {
            gameSpeed.Changed += ShowSpeed;
        }
    }

    private void OnDisable()
    {
        if (gameSpeed != null)
        {
            gameSpeed.Changed -= ShowSpeed;
        }
    }

    private void ShowSpeed(float speed)
    {
        speedLabel.text = Mathf.Approximately(speed, 1f) ? string.Empty : "×" + speed.ToString("0.#");
    }

    // 깜빡임은 게임 시간이 아니라 화면 시간으로 센다 (빨리 감기·멈춤과 상관없이 같은 빠르기)
    private void LateUpdate()
    {
        bool blinkOn = Mathf.FloorToInt(Time.unscaledTime / config.WarningBlinkSeconds) % 2 == 0;
        Draw(hunger, stats.Hunger, blinkOn);
        Draw(health, stats.Health, blinkOn);
    }

    private void Draw(Gauge gauge, float value, bool blinkOn)
    {
        gauge.Fill.fillAmount = value / stats.Max;
        bool warn = value <= config.WarningThreshold;
        gauge.Fill.color = warn && blinkOn ? config.WarningColor : gauge.BaseColor;
        gauge.Value.text = Mathf.CeilToInt(value).ToString();
    }

    private Gauge BuildGauge(string name, Sprite circle, float x, Color color, string label, Sprite icon)
    {
        float d = config.GaugeDiameter;
        RectTransform rect = NewRect(name, root);
        rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(x, 0f);
        rect.sizeDelta = new Vector2(d, d);

        NewCircle("Back", rect, circle, backColor, 1f);
        Image fill = NewCircle("Fill", rect, circle, color, 0.94f);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Radial360;
        fill.fillOrigin = (int)Image.Origin360.Top;
        fill.fillClockwise = true;
        NewCircle("Inner", rect, circle, innerColor, innerRatio);
        if (frameSprite != null)
        {
            NewCircle("Frame", rect, frameSprite, Color.white, 1f);
        }

        Text value;
        if (icon != null)
        {
            // 가운데에는 아이콘, 숫자는 게이지 아래
            Image iconImage = NewCircle("Icon", rect, icon, Color.white, iconRatio);
            iconImage.preserveAspect = true;
            value = NewBelow(rect, "Value", Mathf.RoundToInt(d * 0.24f));
        }
        else
        {
            // 그림이 없으면 가운데 숫자, 아래에 이름 글자
            value = NewText("Value", rect, Mathf.RoundToInt(d * 0.3f), TextAnchor.MiddleCenter);
            value.rectTransform.anchorMin = Vector2.zero;
            value.rectTransform.anchorMax = Vector2.one;
            value.rectTransform.offsetMin = value.rectTransform.offsetMax = Vector2.zero;
            NewBelow(rect, "Label", Mathf.RoundToInt(d * 0.2f)).text = label;
        }
        return new Gauge { Fill = fill, Value = value, BaseColor = color };
    }

    private Text NewBelow(RectTransform gauge, string name, int size)
    {
        float d = config.GaugeDiameter;
        Text text = NewText(name, gauge, size, TextAnchor.UpperCenter);
        RectTransform rect = text.rectTransform;
        rect.anchorMin = new Vector2(0f, 0f);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -2f);
        rect.sizeDelta = new Vector2(0f, d * 0.3f);
        return text;
    }

    private Image NewCircle(string name, RectTransform parent, Sprite circle, Color color, float scale)
    {
        RectTransform rect = NewRect(name, parent);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = parent.sizeDelta * scale;
        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = circle;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private Text NewText(string name, RectTransform parent, int size, TextAnchor anchor)
    {
        RectTransform rect = NewRect(name, parent);
        Text text = rect.gameObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.alignment = anchor;
        text.color = Color.white;
        text.raycastTarget = false;
        Outline outline = rect.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
        return text;
    }

    private static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    // 가장자리를 부드럽게 한 흰 원
    private static Sprite MakeCircle()
    {
        var texture = new Texture2D(CircleSize, CircleSize, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        float r = CircleSize * 0.5f;
        var pixels = new Color32[CircleSize * CircleSize];
        for (int y = 0; y < CircleSize; y++)
        {
            for (int x = 0; x < CircleSize; x++)
            {
                float dx = x + 0.5f - r;
                float dy = y + 0.5f - r;
                float alpha = Mathf.Clamp01(r - Mathf.Sqrt(dx * dx + dy * dy));
                pixels[y * CircleSize + x] = new Color32(255, 255, 255, (byte)(alpha * 255));
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, CircleSize, CircleSize), new Vector2(0.5f, 0.5f));
    }
}
