using UnityEngine;
using UnityEngine.UI;

// 징조·겨울 동안 화면 전체에 차가운 색을 옅게 깐다 (세부 기획서 WIN-01).
// 날마다 진해져 "얼마 남았나"를 색으로 읽게 한다. 남은 날 수는 숫자로 보여 주지 않는다.
// 움직임 연출 없이 새벽에 한 번 바뀐다. 밤 덮개 아래에 둔다.
public class WinterTintUI : MonoBehaviour
{
    [SerializeField] private WinterCycle winter;
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private Image tint;

    private void Awake()
    {
        RectTransform rect = tint.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        tint.raycastTarget = false;
        tint.enabled = false;
    }

    private void OnEnable()
    {
        // WinterCycle이 먼저 상태를 정한 뒤에 읽도록 같은 새벽 신호를 받는다
        timeManager.DayStarted += HandleDayStarted;
    }

    private void OnDisable()
    {
        timeManager.DayStarted -= HandleDayStarted;
    }

    private void HandleDayStarted(int day)
    {
        Refresh();
    }

    private void LateUpdate()
    {
        // 구독 순서와 상관없이 같은 프레임 안에 맞춘다
        Refresh();
    }

    private void Refresh()
    {
        float alpha = winter.TintAlpha;
        tint.enabled = alpha > 0f;
        Color color = winter.Config.TintColor;
        color.a = alpha;
        tint.color = color;
    }
}
