using UnityEngine;

// 난이도 단위로 바꿔 끼우는 생존 설정 (GAME_SPEC 5-7, 6장).
// 쉬움/보통/어려움은 이 에셋을 여러 개 만들어 시작할 때 고르는 것으로 끝난다.
[CreateAssetMenu(fileName = "SurvivalConfig", menuName = "Drift30/Survival Config")]
public class SurvivalConfig : ScriptableObject
{
    private const float MinMultiplier = 0.01f;

    [Header("시간")]
    [Tooltip("하루 길이 (초). GAME_SPEC 5-1: 480")]
    [SerializeField] private float dayLengthSeconds = 480f;

    [Tooltip("버틸 날 수. 이 날의 밤이 끝나면 결말이 난다. GAME_SPEC 5-1: 30")]
    [SerializeField] private int survivalDays = 30;

    [Tooltip("새벽이 끝나는 시각 (하루 안 초). GAME_SPEC 5-5: 40")]
    [SerializeField] private float dawnEndSeconds = 40f;

    [Tooltip("낮이 끝나고 해질녘이 시작되는 시각. GAME_SPEC 5-5: 280")]
    [SerializeField] private float dayEndSeconds = 280f;

    [Tooltip("해질녘이 끝나고 밤이 시작되는 시각. GAME_SPEC 5-5: 340")]
    [SerializeField] private float duskEndSeconds = 340f;

    [Header("밝기 (GAME_SPEC 5-5, 전역 조명 세기)")]
    [Tooltip("새벽이 시작될 때 밝기. 새벽 동안 낮 밝기까지 오른다")]
    [SerializeField] private float dawnStartBrightness = 0.3f;

    [SerializeField] private float dayBrightness = 1f;

    [Tooltip("밤 밝기. 해질녘 동안 이 값까지 내려간다")]
    [SerializeField] private float nightBrightness = 0.15f;

    [Header("생존 수치 (GAME_SPEC 5-4)")]
    [Tooltip("수치 최댓값이자 시작값. GAME_SPEC 5-1: 100")]
    [SerializeField] private float maxValue = 100f;

    [SerializeField] private float hungerDecayPerSecond = 0.125f;
    [SerializeField] private float thirstDecayPerSecond = 0.175f;

    [Tooltip("낮에 체온이 오르는 속도")]
    [SerializeField] private float temperatureDayGainPerSecond = 0.5f;

    [Tooltip("해질녘에 야외에서 체온이 떨어지는 속도. 세부 기획서 008: 밤의 절반으로 서서히")]
    [SerializeField] private float temperatureDuskLossPerSecond = 0.4f;

    [Tooltip("밤에 야외에서 체온이 떨어지는 속도")]
    [SerializeField] private float temperatureNightLossPerSecond = 0.8f;

    [Tooltip("불 붙은 모닥불 근처에서 체온이 오르는 속도. GAME_SPEC 5-4: +2")]
    [SerializeField] private float fireWarmthPerSecond = 2f;

    [Tooltip("0인 수치 하나당 체력이 줄어드는 속도. 여러 개면 더한다")]
    [SerializeField] private float zeroStatDamagePerSecond = 1f;

    [SerializeField] private float healthRegenPerSecond = 0.1f;

    [Tooltip("배고픔·갈증이 둘 다 이 값 이상이어야 체력이 회복된다")]
    [SerializeField] private float healthRegenThreshold = 50f;

    [Header("거처에서 쉬기 (세부 기획서 008)")]
    [Tooltip("쉬는 동안 체력이 오르는 속도. 배고픔·갈증 조건과 상관없다(0인 수치가 있으면 피해가 먼저)")]
    [SerializeField] private float restHealthPerSecond = 0.5f;

    [Tooltip("쉬는 동안 배고픔이 줄어드는 배수. 회복의 대가")]
    [SerializeField] private float restHungerMultiplier = 2f;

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

    [Tooltip("해질녘·밤 체온 감소 배율. 3 = 한파")]
    [SerializeField] private float temperatureMultiplier = 1f;

    [SerializeField] private float healthRegenMultiplier = 1f;

    [Header("디버그 (GAME_SPEC 5-1)")]
    [Tooltip("켜면 체온을 늘 밤으로 계산한다(밝기는 실제 시간대). 모닥불·거처 효과 확인용")]
    [SerializeField] private bool debugAlwaysNight;

    [Tooltip("F1, F2, F3에 차례로 대응하는 배속")]
    [SerializeField] private float[] debugTimeScales = { 1f, 5f, 20f };

    public float DayLengthSeconds => dayLengthSeconds;
    public int SurvivalDays => survivalDays;
    public float DawnEndSeconds => dawnEndSeconds;
    public float DayEndSeconds => dayEndSeconds;
    public float DuskEndSeconds => duskEndSeconds;
    public float DawnStartBrightness => dawnStartBrightness;
    public float DayBrightness => dayBrightness;
    public float NightBrightness => nightBrightness;
    public float TemperatureDuskLossPerSecond => temperatureDuskLossPerSecond * temperatureMultiplier;
    public float RestHealthPerSecond => restHealthPerSecond * healthRegenMultiplier;
    public float RestHungerMultiplier => restHungerMultiplier;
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
        survivalDays = Mathf.Max(1, survivalDays);
        // 경계는 새벽 끝 ≤ 낮 끝 ≤ 해질녘 끝 ≤ 하루 순서여야 시간대가 꼬이지 않는다
        dawnEndSeconds = Mathf.Clamp(dawnEndSeconds, 0f, dayLengthSeconds);
        dayEndSeconds = Mathf.Clamp(dayEndSeconds, dawnEndSeconds, dayLengthSeconds);
        duskEndSeconds = Mathf.Clamp(duskEndSeconds, dayEndSeconds, dayLengthSeconds);
        restHungerMultiplier = Mathf.Max(0f, restHungerMultiplier);
        maxValue = Mathf.Max(1f, maxValue);
        warningFlashInterval = Mathf.Max(0.05f, warningFlashInterval);
        resourceRespawnMultiplier = Mathf.Max(MinMultiplier, resourceRespawnMultiplier);
        hungerMultiplier = Mathf.Max(0f, hungerMultiplier);
        thirstMultiplier = Mathf.Max(0f, thirstMultiplier);
        temperatureMultiplier = Mathf.Max(0f, temperatureMultiplier);
        healthRegenMultiplier = Mathf.Max(0f, healthRegenMultiplier);
    }
}
