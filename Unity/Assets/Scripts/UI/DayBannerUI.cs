using UnityEngine;
using UnityEngine.UI;

// 새벽마다 "N일째", 해질녘에 "해가 진다"를 화면 가운데에 잠깐 띄운다 (GAME_SPEC 5-5, 세부 기획서 008).
// 디버그 배속에서도 읽을 수 있게 실제 시간(unscaled)으로 보인다.
public class DayBannerUI : MonoBehaviour
{
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private Text label;

    [Tooltip("{0} = 날짜")]
    [SerializeField] private string dayFormat = "{0}일째";
    [SerializeField] private string duskText = "해가 진다";

    [Tooltip("보이는 시간 (실제 초). 세부 기획서 008: 2")]
    [SerializeField] private float showSeconds = 2f;

    [Tooltip("끝에서 흐려지는 시간 (실제 초)")]
    [SerializeField] private float fadeSeconds = 0.5f;

    private float shownAt = float.NegativeInfinity;
    private string pendingText;

    private void Awake()
    {
        label.enabled = false;
    }

    private void OnEnable()
    {
        timeManager.DayStarted += HandleDayStarted;
        timeManager.PhaseChanged += HandlePhaseChanged;
    }

    private void OnDisable()
    {
        timeManager.DayStarted -= HandleDayStarted;
        timeManager.PhaseChanged -= HandlePhaseChanged;
    }

    private void HandleDayStarted(int day)
    {
        Show(string.Format(dayFormat, day));
    }

    private void HandlePhaseChanged(DayPhase phase)
    {
        if (phase == DayPhase.Dusk)
        {
            Show(duskText);
        }
    }

    private void Show(string text)
    {
        // 시작 화면처럼 시간이 멈춘 동안 들어온 알림은 게임이 다시 흐를 때 띄운다 (세부 기획서 009)
        pendingText = text;
    }

    private void Update()
    {
        if (pendingText != null && Time.timeScale > 0f)
        {
            label.text = pendingText;
            pendingText = null;
            shownAt = Time.unscaledTime;
            label.enabled = true;
        }
        if (!label.enabled)
        {
            return;
        }
        float age = Time.unscaledTime - shownAt;
        if (age >= showSeconds)
        {
            label.enabled = false;
            return;
        }
        Color color = label.color;
        color.a = Mathf.Clamp01((showSeconds - age) / Mathf.Max(0.01f, fadeSeconds));
        label.color = color;
    }
}
