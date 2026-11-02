using UnityEngine;
using UnityEngine.UI;

// 생존 수치 바 하나. 채운 길이로 값을 보이고, 경고 값 이하이면 빨강과 원래 색을 오간다 (GAME_SPEC 5-4).
public class StatBarUI : MonoBehaviour
{
    [SerializeField] private SurvivalStats stats;
    [SerializeField] private SurvivalConfig config;
    [SerializeField] private StatType statType;

    [Tooltip("가로로 늘었다 줄어드는 채움 이미지. 앵커 오른쪽 끝을 값 비율로 옮긴다")]
    [SerializeField] private Image fill;

    [SerializeField] private Color normalColor = Color.green;
    [SerializeField] private Color warningColor = Color.red;

    private void OnEnable()
    {
        stats.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        stats.Changed -= Refresh;
    }

    // 게임 오버로 시간이 멈춰도 경고는 계속 보이게 깜빡임은 실제 시간으로 돈다
    private void Update()
    {
        fill.color = CurrentColor();
    }

    private void Refresh()
    {
        float ratio = Mathf.Clamp01(stats.GetValue(statType) / config.MaxValue);
        RectTransform rect = fill.rectTransform;
        rect.anchorMax = new Vector2(ratio, rect.anchorMax.y);
        fill.color = CurrentColor();
    }

    private Color CurrentColor()
    {
        if (stats.GetValue(statType) > config.WarningThreshold)
        {
            return normalColor;
        }
        bool red = Mathf.FloorToInt(Time.unscaledTime / config.WarningFlashInterval) % 2 == 0;
        return red ? warningColor : normalColor;
    }
}
