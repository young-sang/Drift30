using System;
using UnityEngine;

public enum StatType
{
    Health,
    Hunger,
    Thirst,
    Temperature
}

// 생존 수치 4개를 시간에 따라 바꾼다 (GAME_SPEC 5-4). 화면은 Changed를 구독하는 UI가 그린다.
// 스케일된 시간을 쓰므로 디버그 배속과 게임 오버(timeScale 0)를 그대로 따른다.
public class SurvivalStats : MonoBehaviour
{
    [SerializeField] private SurvivalConfig config;

    [Tooltip("시간대 바뀜을 구독해 해질녘·밤 체온을 정한다 (세부 기획서 008)")]
    [SerializeField] private TimeManager timeManager;

    public float Health { get; private set; }
    public float Hunger { get; private set; }
    public float Thirst { get; private set; }
    public float Temperature { get; private set; }

    // TimeManager.PhaseChanged로만 바뀐다
    public DayPhase Phase { get; private set; } = DayPhase.Dawn;

    // EnvironmentSensor가 매 프레임 바꾼다 (세부 기획서 007)
    public bool IsNearFire { get; set; }
    public bool IsSheltered { get; set; }

    // ShelterRest가 쉬기를 켜고 끈다 (세부 기획서 008)
    public bool IsResting { get; set; }

    // 설정 에셋의 "늘 밤" 디버그는 낮에도 모닥불·거처 효과를 확인하려고 둔다
    public bool IsNightNow => Phase == DayPhase.Night || config.DebugAlwaysNight;
    public bool IsDead { get; private set; }

    public event Action Changed;
    public event Action Died;

    private void Awake()
    {
        Health = config.MaxValue;
        Hunger = config.MaxValue;
        Thirst = config.MaxValue;
        Temperature = config.MaxValue;
    }

    private void OnEnable()
    {
        timeManager.PhaseChanged += HandlePhaseChanged;
    }

    private void OnDisable()
    {
        timeManager.PhaseChanged -= HandlePhaseChanged;
    }

    private void HandlePhaseChanged(DayPhase phase)
    {
        Phase = phase;
    }

    private void Update()
    {
        Tick(Time.deltaTime);
    }

    public float GetValue(StatType type)
    {
        switch (type)
        {
            case StatType.Hunger: return Hunger;
            case StatType.Thirst: return Thirst;
            case StatType.Temperature: return Temperature;
            default: return Health;
        }
    }

    // 저장에서 불러올 때 쓴다 (세부 기획서 009)
    public void SetValues(float health, float hunger, float thirst, float temperature)
    {
        Health = Clamp(health);
        Hunger = Clamp(hunger);
        Thirst = Clamp(thirst);
        Temperature = Clamp(temperature);
        Changed?.Invoke();
    }

    // 먹기·마시기(005), 붕대(006) 등 회복 수단이 쓴다. 최댓값을 넘는 만큼은 버린다 (세부 기획서 005 Q2)
    public void Restore(StatType type, float amount)
    {
        if (IsDead || amount <= 0f)
        {
            return;
        }

        switch (type)
        {
            case StatType.Hunger: Hunger = Clamp(Hunger + amount); break;
            case StatType.Thirst: Thirst = Clamp(Thirst + amount); break;
            case StatType.Temperature: Temperature = Clamp(Temperature + amount); break;
            default: Health = Clamp(Health + amount); break;
        }
        Changed?.Invoke();
    }

    private void Tick(float deltaTime)
    {
        // 쓰러진 뒤에는 수치도, Died 알림도 다시 나오지 않게 한다
        if (IsDead || deltaTime <= 0f)
        {
            return;
        }
        // 쉬는 동안 체력을 되찾는 대가로 배가 빨리 고프다 (세부 기획서 008 Q2-3)
        float hungerRate = config.HungerDecayPerSecond * (IsResting ? config.RestHungerMultiplier : 1f);
        Hunger = Clamp(Hunger - hungerRate * deltaTime);
        Thirst = Clamp(Thirst - config.ThirstDecayPerSecond * deltaTime);
        Temperature = Clamp(Temperature + TemperatureRate() * deltaTime);

        // 0인 수치마다 피해가 더해진다. 피해를 받는 동안에는 회복하지 않는다(체온만 0일 때도)
        int zeroCount = (Hunger <= 0f ? 1 : 0) + (Thirst <= 0f ? 1 : 0) + (Temperature <= 0f ? 1 : 0);
        if (zeroCount > 0)
        {
            Health = Clamp(Health - zeroCount * config.ZeroStatDamagePerSecond * deltaTime);
        }
        else if (IsResting)
        {
            // 쉬기는 배고픔·갈증 50 조건과 상관없이 찬다
            Health = Clamp(Health + config.RestHealthPerSecond * deltaTime);
        }
        else if (Hunger >= config.HealthRegenThreshold && Thirst >= config.HealthRegenThreshold)
        {
            Health = Clamp(Health + config.HealthRegenPerSecond * deltaTime);
        }

        Changed?.Invoke();

        if (Health <= 0f)
        {
            IsDead = true;
            Died?.Invoke();
        }
    }

    // 모닥불 근처가 가장 먼저(+2), 그다음 해질녘·밤이면 거처 밖만 줄고, 새벽·낮에는 오른다 (GAME_SPEC 5-4)
    private float TemperatureRate()
    {
        if (IsNearFire)
        {
            return config.FireWarmthPerSecond;
        }
        if (IsNightNow)
        {
            return IsSheltered ? 0f : -config.TemperatureNightLossPerSecond;
        }
        if (Phase == DayPhase.Dusk)
        {
            return IsSheltered ? 0f : -config.TemperatureDuskLossPerSecond;
        }
        return config.TemperatureDayGainPerSecond;
    }

    private float Clamp(float value)
    {
        return Mathf.Clamp(value, 0f, config.MaxValue);
    }
}
