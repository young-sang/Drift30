using UnityEngine;
using UnityEngine.UI;

// 어둠 피해 중 화면 가장자리를 붉게 깜빡인다 (세부 기획서 SUR-02, 문구 없음).
// 평소에는 보이지 않는다. 밤 덮개 바로 위, HUD 게이지 아래에 둔다.
public class DarknessWarningUI : MonoBehaviour
{
    [SerializeField] private DarknessDanger darkness;
    [SerializeField] private SurvivalConfig config;
    [SerializeField] private Image edge;

    private float shownAt;

    private void Awake()
    {
        edge.sprite = UiShapes.Vignette;
        edge.raycastTarget = false;
        edge.enabled = false;
    }

    private void OnEnable()
    {
        darkness.DangerChanged += HandleDangerChanged;
        HandleDangerChanged(darkness.InDanger);
    }

    private void OnDisable()
    {
        darkness.DangerChanged -= HandleDangerChanged;
    }

    private void HandleDangerChanged(bool inDanger)
    {
        edge.enabled = inDanger;
        shownAt = Time.time;
    }

    private void Update()
    {
        if (!edge.enabled)
        {
            return;
        }
        // 옅게 시작해 숨 쉬듯 0.4 ~ 1 사이를 오간다
        float phase = (Time.time - shownAt) / config.DarknessPulseSeconds * Mathf.PI * 2f;
        float pulse = 0.7f - 0.3f * Mathf.Cos(phase);
        Color color = config.DarknessEdgeColor;
        color.a *= pulse;
        edge.color = color;
    }
}
