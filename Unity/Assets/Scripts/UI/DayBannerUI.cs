using UnityEngine;
using UnityEngine.UI;

// 새벽마다 "N일째", 해질녘에 "해가 진다"를 화면 위쪽 가운데에 잠깐 띄운다 (세부 기획서 TIM-01).
// 빨리 감기에서도 읽을 수 있게 화면 시간(unscaled)으로 보여 준다.
// 겨울 첫날에는 "N일째"가 사라진 뒤 "겨울이 왔다"를, 겨울 다음 날에는 "겨울이 지나갔다"를 이어 띄운다 (WIN-01, JRN-01).
public class DayBannerUI : MonoBehaviour
{
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private Text label;

    [Tooltip("겨울 알림(WIN-01). 비우면 받지 않는다")]
    [SerializeField] private WinterCycle winter;

    private float hideAt;
    private string pending;

    private void OnEnable()
    {
        timeManager.DayStarted += ShowDay;
        timeManager.DuskStarted += ShowDusk;
        if (winter != null)
        {
            winter.WinterStarted += QueueWinter;
            winter.WinterEnded += QueueWinterEnd;
        }
        label.enabled = false;
    }

    private void OnDisable()
    {
        timeManager.DayStarted -= ShowDay;
        timeManager.DuskStarted -= ShowDusk;
        if (winter != null)
        {
            winter.WinterStarted -= QueueWinter;
            winter.WinterEnded -= QueueWinterEnd;
        }
    }

    // 같은 새벽의 "N일째"와 겹치지 않게 그다음에 띄운다(구독 순서와 상관없이)
    private void QueueWinter()
    {
        pending = winter.Config.WinterBanner;
    }

    private void QueueWinterEnd()
    {
        pending = winter.Config.WinterEndBanner;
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
            if (pending != null)
            {
                Show(pending);
                pending = null;
            }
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
