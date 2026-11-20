using UnityEngine;
using UnityEngine.UI;

// 밤에 땅·그림을 어둡게 덮는 막 (세부 기획서 TIM-01).
// 땅과 그림은 빛을 받지 않는 재질이라 Global Light 대신 화면 덮개를 쓴다.
// 이 막은 HUD보다 정렬 순서가 낮은 캔버스에 있어 UI는 밝게 남는다. 모닥불 단계에서 빛 둘레를 뚫는다.
public class NightOverlayUI : MonoBehaviour
{
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private Image overlay;

    private void Awake()
    {
        RectTransform rect = overlay.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        overlay.raycastTarget = false;
    }

    private void LateUpdate()
    {
        Color color = timeManager.Config.NightColor;
        color.a = 1f - timeManager.Brightness;
        overlay.color = color;
    }
}
