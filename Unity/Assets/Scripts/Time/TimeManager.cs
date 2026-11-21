using System;
using UnityEngine;

// 게임 시간과 날짜 (세부 기획서 TIM-01, GAME_SPEC 5-5·6장).
// 새벽 → 낮 → 해질녘 → 밤이 돌고, 새벽마다 날짜가 늘어난다. 시간대가 바뀌는 순간을 C# event로 알린다.
// 재난·난이도·모닥불 등은 이 이벤트만 받아 붙인다 (CLAUDE.md 확장 대비 원칙).
// 게임 시간(Time.deltaTime)으로 재므로 빨리 감기·게임 오버 멈춤을 그대로 따른다.
public class TimeManager : MonoBehaviour
{
    public enum Phase
    {
        Dawn,
        Day,
        Dusk,
        Night
    }

    [SerializeField] private TimeConfig config;

    private bool started;

    // 하루 시작(새벽). 인자는 날짜(1부터)
    public event Action<int> DayStarted;

    // 시간대가 바뀔 때마다
    public event Action<Phase> PhaseStarted;

    public event Action DuskStarted;
    public event Action NightStarted;

    public int Day { get; private set; } = 1;
    public float TimeOfDay { get; private set; }
    public Phase CurrentPhase { get; private set; } = Phase.Dawn;
    public TimeConfig Config => config;

    // 하루 중 지난 비율 (0 = 새벽 시작, 1 = 다음 새벽)
    public float DayProgress => TimeOfDay / config.DayLength;

    // 지금 화면 밝기 (0~1). 새벽·해질녘은 구간 안에서 고르게 바뀐다
    public float Brightness
    {
        get
        {
            float t = TimeOfDay;
            switch (CurrentPhase)
            {
                case Phase.Dawn:
                    return Mathf.Lerp(config.DawnStartBrightness, 1f, Mathf.InverseLerp(0f, config.DawnEnd, t));
                case Phase.Day:
                    return 1f;
                case Phase.Dusk:
                    return Mathf.Lerp(1f, config.NightBrightness, Mathf.InverseLerp(config.DayEnd, config.DuskEnd, t));
                default:
                    // 밤 끝은 다음 새벽 시작 밝기로 이어진다
                    return Mathf.Lerp(config.NightBrightness, config.DawnStartBrightness,
                        Mathf.InverseLerp(config.DayLength - 1f, config.DayLength, t));
            }
        }
    }

    // 저장에서 되살린다 (SAV-01). Start보다 먼저 불러야 그 날·그 시간대로 시작한다
    public void Restore(int day, float timeOfDay)
    {
        Day = Mathf.Max(1, day);
        TimeOfDay = Mathf.Clamp(timeOfDay, 0f, config.DayLength - 0.01f);
        CurrentPhase = PhaseAt(TimeOfDay);
    }

    private void Start()
    {
        // 1일째 새벽에서 시작한다. 구독하는 쪽이 OnEnable에서 붙은 뒤에 알린다
        started = true;
        DayStarted?.Invoke(Day);
        PhaseStarted?.Invoke(CurrentPhase);
    }

    private void Update()
    {
        if (!started)
        {
            return;
        }
        TimeOfDay += Time.deltaTime;
        // 빨리 감기로 한 프레임에 하루를 넘겨도 날짜가 빠지지 않게 되풀이한다
        while (TimeOfDay >= config.DayLength)
        {
            TimeOfDay -= config.DayLength;
            Day++;
            SetPhase(Phase.Dawn);
            DayStarted?.Invoke(Day);
        }
        Phase phase = PhaseAt(TimeOfDay);
        if (phase != CurrentPhase)
        {
            SetPhase(phase);
        }
    }

    private Phase PhaseAt(float t)
    {
        if (t < config.DawnEnd)
        {
            return Phase.Dawn;
        }
        if (t < config.DayEnd)
        {
            return Phase.Day;
        }
        return t < config.DuskEnd ? Phase.Dusk : Phase.Night;
    }

    private void SetPhase(Phase phase)
    {
        if (phase == CurrentPhase && phase != Phase.Dawn)
        {
            return;
        }
        CurrentPhase = phase;
        PhaseStarted?.Invoke(phase);
        if (phase == Phase.Dusk)
        {
            DuskStarted?.Invoke();
        }
        else if (phase == Phase.Night)
        {
            NightStarted?.Invoke();
        }
    }
}
