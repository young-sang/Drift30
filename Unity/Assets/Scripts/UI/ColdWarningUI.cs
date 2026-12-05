using UnityEngine;
using UnityEngine.UI;

// 겨울 추위 속에 있는 동안 화면 가장자리를 차가운 색으로 두른다 (세부 기획서 WIN-01, 문구 없음).
// 움직임 연출 없이 켜고 끄기만 한다. 밤 덮개 위, HUD 게이지 아래에 둔다.
public class ColdWarningUI : MonoBehaviour
{
    [SerializeField] private ColdExposure cold;
    [SerializeField] private WinterConfig config;
    [SerializeField] private Image edge;

    private void Awake()
    {
        RectTransform rect = edge.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        edge.sprite = UiShapes.Vignette;
        edge.raycastTarget = false;
        edge.color = config.ColdEdgeColor;
        edge.enabled = false;
    }

    private void OnEnable()
    {
        cold.ExposedChanged += HandleExposedChanged;
        HandleExposedChanged(cold.IsExposed);
    }

    private void OnDisable()
    {
        cold.ExposedChanged -= HandleExposedChanged;
    }

    private void HandleExposedChanged(bool exposed)
    {
        edge.color = config.ColdEdgeColor;
        edge.enabled = exposed;
    }
}
