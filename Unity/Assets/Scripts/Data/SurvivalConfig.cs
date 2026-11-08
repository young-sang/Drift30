using UnityEngine;

// 난이도 단위로 바꿔 끼우는 생존 설정 (GAME_SPEC 5-7, 6장).
// 쉬움/보통/어려움은 이 에셋을 여러 개 만들어 시작할 때 고르는 것으로 끝난다. 시간대 구간은 008에서 추가한다.
[CreateAssetMenu(fileName = "SurvivalConfig", menuName = "Drift30/Survival Config")]
public class SurvivalConfig : ScriptableObject
{
    private const float MinMultiplier = 0.01f;

    [Header("시간")]
    [Tooltip("하루 길이 (초). GAME_SPEC 5-1: 480")]
    [SerializeField] private float dayLengthSeconds = 480f;

    [Header("생존 수치 (GAME_SPEC 5-4)")]
    [Tooltip("수치 최댓값이자 시작값. GAME_SPEC 5-1: 100")]
    [SerializeField] private float maxValue = 100f;

    [SerializeField] private float hungerDecayPerSecond = 0.125f;
    [SerializeField] private float thirstDecayPerSecond = 0.175f;

    [Tooltip("낮에 체온이 오르는 속도")]
    [SerializeField] private float temperatureDayGainPerSecond = 0.5f;

    [Tooltip("밤에 야외에서 체온이 떨어지는 속도")]
    [SerializeField] private float temperatureNightLossPerSecond = 0.8f;

    [Tooltip("불 붙은 모닥불 근처에서 체온이 오르는 속도. GAME_SPEC 5-4: +2")]
    [SerializeField] private float fireWarmthPerSecond = 2f;

    [Tooltip("0인 수치 하나당 체력이 줄어드는 속도. 여러 개면 더한다")]
    [SerializeField] private float zeroStatDamagePerSecond = 1f;

    [SerializeField] private float healthRegenPerSecond = 0.1f;

    [Tooltip("배고픔·갈증이 둘 다 이 값 이상이어야 체력이 회복된다")]
    [SerializeField] private float healthRegenThreshold = 50f;

    [Tooltip("샘물 한 모금에 오르는 갈증. GAME_SPEC 5-4: 25")]
    [SerializeField] private float springSipThirst = 25f;

    [Header("경고")]
    [Tooltip("이 값 이하인 수치의 바가 빨갛게 깜빡인다")]
    [SerializeField] private float warningThreshold = 20f;

    [Tooltip("빨강 ↔ 원래 색이 바뀌는 간격 (초)")]
    [SerializeField] private float warningFlashInterval = 0.5f;

    [Header("배율 (재난·난이도가 바꾼다)")]
    [Tooltip("자원 재생성 시간 배율. 1 = 평소, 2 = 두 배 느리게")]
    [SerializeField] private float resourceRespawnMultiplier = 1f;

    [SerializeField] private float hungerMultiplier = 1f;
    [SerializeField] private float thirstMultiplier = 1f;

    [Tooltip("밤 체온 감소 배율. 3 = 한파")]
    [SerializeField] private float temperatureMultiplier = 1f;

    [SerializeField] private float healthRegenMultiplier = 1f;

    [Header("디버그 (GAME_SPEC 5-1)")]
    [Tooltip("켜면 낮/밤(008) 전에도 늘 밤으로 계산한다. 모닥불·거처 효과 확인용")]
    [SerializeField] private bool debugAlwaysNight;

    [Tooltip("F1, F2, F3에 차례로 대응하는 배속")]
    [SerializeField] private float[] debugTimeScales = { 1f, 5f, 20f };

    public float DayLengthSeconds => dayLengthSeconds;
    public float MaxValue => maxValue;
    public float HungerDecayPerSecond => hungerDecayPerSecond * hungerMultiplier;
    public float ThirstDecayPerSecond => thirstDecayPerSecond * thirstMultiplier;
    public float TemperatureDayGainPerSecond => temperatureDayGainPerSecond;
    public float TemperatureNightLossPerSecond => temperatureNightLossPerSecond * temperatureMultiplier;
    public float FireWarmthPerSecond => fireWarmthPerSecond;
    public float ZeroStatDamagePerSecond => zeroStatDamagePerSecond;
    public float HealthRegenPerSecond => healthRegenPerSecond * healthRegenMultiplier;
    public float HealthRegenThreshold => healthRegenThreshold;
    public float SpringSipThirst => springSipThirst;
    public float WarningThreshold => warningThreshold;
    public float WarningFlashInterval => warningFlashInterval;
    public float[] DebugTimeScales => debugTimeScales;
    public bool DebugAlwaysNight => debugAlwaysNight;

    // 0이 되면 채집하자마자 되살아나 무한 채집이 되므로 읽을 때도 한 번 더 막는다
    public float ResourceRespawnMultiplier => Mathf.Max(MinMultiplier, resourceRespawnMultiplier);

    private void OnValidate()
    {
        dayLengthSeconds = Mathf.Max(1f, dayLengthSeconds);
        maxValue = Mathf.Max(1f, maxValue);
        warningFlashInterval = Mathf.Max(0.05f, warningFlashInterval);
        resourceRespawnMultiplier = Mathf.Max(MinMultiplier, resourceRespawnMultiplier);
        hungerMultiplier = Mathf.Max(0f, hungerMultiplier);
        thirstMultiplier = Mathf.Max(0f, thirstMultiplier);
        temperatureMultiplier = Mathf.Max(0f, temperatureMultiplier);
        healthRegenMultiplier = Mathf.Max(0f, healthRegenMultiplier);
    }
}
