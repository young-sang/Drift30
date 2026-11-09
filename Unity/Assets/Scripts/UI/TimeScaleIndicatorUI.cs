using UnityEngine;
using UnityEngine.UI;

// 디버그 배속이 1x가 아닐 때 화면 오른쪽 위에 "×N"을 보인다.
public class TimeScaleIndicatorUI : MonoBehaviour
{
    [SerializeField] private DebugTimeScale timeScale;

    [Tooltip("게임 오버로 시간이 멈추면 배속 표시를 숨긴다")]
    [SerializeField] private GameOverController gameOver;

    [Tooltip("결말로 시간이 멈출 때도 숨긴다")]
    [SerializeField] private EndingController ending;

    [SerializeField] private Text label;

    [Tooltip("{0} = 배속")]
    [SerializeField] private string format = "×{0}";

    private void OnEnable()
    {
        timeScale.ScaleChanged += Refresh;
        gameOver.GameOver += HandleGameOver;
        ending.Ended += HandleEnded;
        Refresh(Time.timeScale);
    }

    private void OnDisable()
    {
        timeScale.ScaleChanged -= Refresh;
        gameOver.GameOver -= HandleGameOver;
        ending.Ended -= HandleEnded;
    }

    private void HandleEnded(EndingType type, int days, int crafts)
    {
        Refresh(0f);
    }

    private void HandleGameOver(int day)
    {
        Refresh(0f);
    }

    private void Refresh(float scale)
    {
        // 0배속은 디버그 배속이 아니라 멈춘 상태이므로 보이지 않는다
        bool show = scale > 0f && !Mathf.Approximately(scale, 1f);
        label.enabled = show;
        label.text = show ? string.Format(format, scale) : string.Empty;
    }
}
