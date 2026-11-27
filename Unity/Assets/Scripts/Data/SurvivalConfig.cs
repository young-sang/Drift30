using UnityEngine;

// 생존 수치 (세부 기획서 SUR-01, GAME_SPEC 5-4). 난이도는 이 에셋을 바꿔 끼워 만든다 (GAME_SPEC 6장).
[CreateAssetMenu(fileName = "SurvivalConfig", menuName = "Drift30/Survival Config")]
public class SurvivalConfig : ScriptableObject
{
    [Header("수치")]
    [Tooltip("배고픔·체력 최댓값이자 시작값. GAME_SPEC: 100")]
    [SerializeField] private float maxValue = 100f;

    [Tooltip("배고픔이 초당 줄어드는 양. GAME_SPEC 5-4: 0.125 (하루 60)")]
    [SerializeField] private float hungerDecay = 0.125f;

    [Tooltip("배고픔이 0일 때 체력이 초당 줄어드는 양. GAME_SPEC 5-4: 1")]
    [SerializeField] private float starveDamage = 1f;

    [Tooltip("체력 자연 회복 (초당). GAME_SPEC 5-4: 0.1")]
    [SerializeField] private float healthRegen = 0.1f;

    [Tooltip("배고픔이 이 값 이상일 때만 체력이 찬다. GAME_SPEC 5-4: 50")]
    [SerializeField] private float regenThreshold = 50f;

    [Header("배율 (난이도·재난이 바꾼다, 기본 1)")]
    [SerializeField] private float hungerMultiplier = 1f;
    [SerializeField] private float damageMultiplier = 1f;
    [SerializeField] private float regenMultiplier = 1f;

    [Header("경고")]
    [Tooltip("이 값 이하면 게이지가 빨갛게 깜빡인다. GAME_SPEC 5-4: 20")]
    [SerializeField] private float warningThreshold = 20f;

    [Tooltip("빨강 ↔ 원래 색이 바뀌는 간격 (초). SUR-01: 0.5")]
    [SerializeField] private float warningBlinkSeconds = 0.5f;

    [Header("게이지 (1920×1080 기준 픽셀)")]
    [SerializeField] private float gaugeDiameter = 80f;
    [SerializeField] private float gaugeSpacing = 12f;
    [SerializeField] private float gaugeMargin = 24f;
    [SerializeField] private Color hungerColor = new Color(0.95f, 0.6f, 0.2f);
    [SerializeField] private Color healthColor = new Color(0.45f, 0.8f, 0.35f);
    [SerializeField] private Color warningColor = new Color(0.95f, 0.2f, 0.15f);
    [SerializeField] private string hungerLabel = "배고픔";
    [SerializeField] private string healthLabel = "체력";

    [Header("빨리 감기 (테스트용, GAME_SPEC 5-1)")]
    [Tooltip("F1·F2·F3에 대응하는 배속")]
    [SerializeField] private float[] speeds = { 1f, 5f, 20f };

    [Header("먹기 (FOD-01)")]
    [Tooltip("먹었을 때 머리 위 안내. {0}: 찬 배고픔")]
    [SerializeField] private string ateFormat = "배가 좀 찼어.";

    [Header("게임 오버")]
    [SerializeField] private string gameOverTitle = "쓰러졌다";
    [Tooltip("{0}: 분, {1}: 초")]
    [SerializeField] private string survivedFormat = "{0}분 {1}초 버팀";
    [SerializeField] private string restartText = "다시 하기";

    public float MaxValue => maxValue;
    public float HungerDecay => hungerDecay * hungerMultiplier;
    public float StarveDamage => starveDamage * damageMultiplier;
    public float HealthRegen => healthRegen * regenMultiplier;
    public float RegenThreshold => regenThreshold;
    public float WarningThreshold => warningThreshold;
    public float WarningBlinkSeconds => warningBlinkSeconds;
    public float GaugeDiameter => gaugeDiameter;
    public float GaugeSpacing => gaugeSpacing;
    public float GaugeMargin => gaugeMargin;
    public Color HungerColor => hungerColor;
    public Color HealthColor => healthColor;
    public Color WarningColor => warningColor;
    public string HungerLabel => hungerLabel;
    public string HealthLabel => healthLabel;
    public float[] Speeds => speeds;
    public string AteFormat => ateFormat;
    public string GameOverTitle => gameOverTitle;
    public string SurvivedFormat => survivedFormat;
    public string RestartText => restartText;

    private void OnValidate()
    {
        maxValue = Mathf.Max(1f, maxValue);
        hungerDecay = Mathf.Max(0f, hungerDecay);
        starveDamage = Mathf.Max(0f, starveDamage);
        healthRegen = Mathf.Max(0f, healthRegen);
        regenThreshold = Mathf.Clamp(regenThreshold, 0f, maxValue);
        warningThreshold = Mathf.Clamp(warningThreshold, 0f, maxValue);
        warningBlinkSeconds = Mathf.Max(0.05f, warningBlinkSeconds);
        hungerMultiplier = Mathf.Max(0f, hungerMultiplier);
        damageMultiplier = Mathf.Max(0f, damageMultiplier);
        regenMultiplier = Mathf.Max(0f, regenMultiplier);
        gaugeDiameter = Mathf.Max(16f, gaugeDiameter);
    }
}
