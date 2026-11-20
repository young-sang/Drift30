using UnityEngine;
using UnityEngine.UI;

// 새벽마다 "N일째", 해질녘에 "해가 진다"를 화면 위쪽 가운데에 잠깐 띄운다 (세부 기획서 TIM-01).
// 빨리 감기에서도 읽을 수 있게 화면 시간(unscaled)으로 보여 준다.
public class DayBannerUI : MonoBehaviour
{
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private Text label;

    private float hideAt;

    private void OnEnable()
    {
        timeManager.DayStarted += ShowDay;
        timeManager.DuskStarted += ShowDusk;
        label.enabled = false;
    }

    private void OnDisable()
    {
        timeManager.DayStarted -= ShowDay;
        timeManager.DuskStarted -= ShowDusk;
    }

    private void ShowDay(int day)
    {
        Show(string.Format(timeManager.Config.DayFormat, day));
    }

    private void ShowDusk()
    {
        Show(timeManager.Config.DuskMessage);
    }

    private void Show(string text)
    {
        label.text = text;
        label.enabled = true;
        hideAt = Time.unscaledTime + timeManager.Config.BannerSeconds;
    }

    private void LateUpdate()
    {
        if (!label.enabled)
        {
            return;
        }
        float left = hideAt - Time.unscaledTime;
        if (left <= 0f)
        {
            label.enabled = false;
            return;
        }
        float fade = timeManager.Config.BannerFadeSeconds;
        Color color = label.color;
        color.a = fade > 0f ? Mathf.Clamp01(left / fade) : 1f;
        label.color = color;
    }
}
