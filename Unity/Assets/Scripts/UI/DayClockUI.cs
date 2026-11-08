using UnityEngine;
using UnityEngine.UI;

// 화면 오른쪽 위에 "3일째 · 낮"과 지금 시간대가 끝날 때까지 남은 막대를 보인다 (세부 기획서 008 Q5).
public class DayClockUI : MonoBehaviour
{
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private Text label;

    [Tooltip("막대 채움. 생존 바처럼 오른쪽 앵커를 줄여 시간대가 끝나 갈수록 짧아진다")]
    [SerializeField] private RectTransform remainingFill;

    [Tooltip("{0} = 날짜, {1} = 시간대 이름")]
    [SerializeField] private string format = "{0}일째 · {1}";

    [Tooltip("새벽, 낮, 해질녘, 밤 순서")]
    [SerializeField] private string[] phaseNames = { "새벽", "낮", "해질녘", "밤" };

    private void OnEnable()
    {
        timeManager.DayStarted += HandleDayStarted;
        timeManager.PhaseChanged += HandlePhaseChanged;
        Refresh();
    }

    private void OnDisable()
    {
        timeManager.DayStarted -= HandleDayStarted;
        timeManager.PhaseChanged -= HandlePhaseChanged;
    }

    private void HandleDayStarted(int day)
    {
        Refresh();
    }

    private void HandlePhaseChanged(DayPhase phase)
    {
        Refresh();
    }

    private void Refresh()
    {
        int index = (int)timeManager.Phase;
        string phaseName = index < phaseNames.Length ? phaseNames[index] : timeManager.Phase.ToString();
        label.text = string.Format(format, timeManager.Day, phaseName);
    }

    private void Update()
    {
        // 남은 막대는 계속 줄어드므로 매 프레임 맞춘다
        Vector2 max = remainingFill.anchorMax;
        max.x = timeManager.PhaseRemaining01;
        remainingFill.anchorMax = max;
    }
}
