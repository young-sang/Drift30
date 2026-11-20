using UnityEngine;

// 낮과 밤 수치 (세부 기획서 TIM-01, GAME_SPEC 5-1·5-5). 난이도는 이 에셋을 바꿔 끼우거나 배율로 바꾼다.
[CreateAssetMenu(fileName = "TimeConfig", menuName = "Drift30/Time Config")]
public class TimeConfig : ScriptableObject
{
    [Header("하루 (게임 시간 초)")]
    [Tooltip("하루 길이. GAME_SPEC 5-1: 480")]
    [SerializeField] private float dayLength = 480f;

    [Tooltip("하루 길이 배율 (난이도·재난용, 기본 1)")]
    [SerializeField] private float lengthMultiplier = 1f;

    [Tooltip("새벽이 끝나는 시각. GAME_SPEC 5-5: 40")]
    [SerializeField] private float dawnEnd = 40f;

    [Tooltip("낮이 끝나는 시각. GAME_SPEC 5-5: 280")]
    [SerializeField] private float dayEnd = 280f;

    [Tooltip("해질녘이 끝나는 시각. GAME_SPEC 5-5: 340")]
    [SerializeField] private float duskEnd = 340f;

    [Header("밝기")]
    [Tooltip("새벽이 시작할 때 밝기. GAME_SPEC 5-5: 0.3")]
    [SerializeField] private float dawnStartBrightness = 0.3f;

    [Tooltip("밤 밝기. GAME_SPEC 5-5: 0.15")]
    [SerializeField] private float nightBrightness = 0.15f;

    [Tooltip("어두울 때 덮는 색. 밝기만 줄이지 않고 푸른 빛을 섞는다")]
    [SerializeField] private Color nightColor = new Color(0.02f, 0.03f, 0.12f);

    [Header("시계 (1920×1080 기준 픽셀)")]
    [SerializeField] private float clockDiameter = 96f;
    [SerializeField] private Color dawnColor = new Color(0.95f, 0.72f, 0.45f);
    [SerializeField] private Color dayColor = new Color(0.95f, 0.85f, 0.35f);
    [SerializeField] private Color duskColor = new Color(0.9f, 0.45f, 0.25f);
    [SerializeField] private Color nightSegmentColor = new Color(0.2f, 0.25f, 0.5f);

    [Header("시계 아래 시간대 글자")]
    [SerializeField] private string dawnLabel = "새벽";
    [SerializeField] private string dayLabel = "아침";
    [SerializeField] private string duskLabel = "저녁";
    [SerializeField] private string nightLabel = "밤";

    [Header("알림")]
    [Tooltip("{0}: 날짜")]
    [SerializeField] private string dayFormat = "{0}일째";
    [SerializeField] private string duskMessage = "해가 진다";
    [Tooltip("{0}: 날짜")]
    [SerializeField] private string fellFormat = "{0}일째에 쓰러졌다";
    [SerializeField] private float bannerSeconds = 2f;
    [SerializeField] private float bannerFadeSeconds = 0.5f;

    public float DayLength => dayLength * lengthMultiplier;
    // 구간 경계는 하루 길이에 대한 비율로 늘고 준다
    public float DawnEnd => dawnEnd * lengthMultiplier;
    public float DayEnd => dayEnd * lengthMultiplier;
    public float DuskEnd => duskEnd * lengthMultiplier;
    public float DawnStartBrightness => dawnStartBrightness;
    public float NightBrightness => nightBrightness;
    public Color NightColor => nightColor;
    public float ClockDiameter => clockDiameter;
    public Color DawnColor => dawnColor;
    public Color DayColor => dayColor;
    public Color DuskColor => duskColor;
    public Color NightSegmentColor => nightSegmentColor;
    public string DayFormat => dayFormat;

    public string PhaseLabel(TimeManager.Phase phase)
    {
        switch (phase)
        {
            case TimeManager.Phase.Dawn:
                return dawnLabel;
            case TimeManager.Phase.Day:
                return dayLabel;
            case TimeManager.Phase.Dusk:
                return duskLabel;
            default:
                return nightLabel;
        }
    }

    public string DuskMessage => duskMessage;
    public string FellFormat => fellFormat;
    public float BannerSeconds => bannerSeconds;
    public float BannerFadeSeconds => bannerFadeSeconds;

    private void OnValidate()
    {
        dayLength = Mathf.Max(10f, dayLength);
        lengthMultiplier = Mathf.Max(0.05f, lengthMultiplier);
        dawnEnd = Mathf.Clamp(dawnEnd, 0f, dayLength);
        dayEnd = Mathf.Clamp(dayEnd, dawnEnd, dayLength);
        duskEnd = Mathf.Clamp(duskEnd, dayEnd, dayLength);
        dawnStartBrightness = Mathf.Clamp01(dawnStartBrightness);
        nightBrightness = Mathf.Clamp01(nightBrightness);
        bannerSeconds = Mathf.Max(0.1f, bannerSeconds);
        bannerFadeSeconds = Mathf.Clamp(bannerFadeSeconds, 0f, bannerSeconds);
    }
}
