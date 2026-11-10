using System;
using UnityEngine;

// 하루의 시간대 (GAME_SPEC 5-5)
public enum DayPhase
{
    Dawn,
    Day,
    Dusk,
    Night
}

// 하루 480초를 새벽 → 낮 → 해질녘 → 밤으로 흘리고 날짜를 센다 (GAME_SPEC 5-5, 세부 기획서 008).
// 체온·밝기·화면 표시·재난(011)은 이 컴포넌트의 event와 상태만 읽는다 (GAME_SPEC 6장).
// 스케일된 시간을 쓰므로 디버그 배속과 게임 오버(timeScale 0)를 그대로 따른다.
public class TimeManager : MonoBehaviour
{
    [SerializeField] private SurvivalConfig config;

    private float elapsed;
    private bool started;

    // 마지막 날 밤이 끝나 결말을 기다리는 중. 더는 시간이 흐르지 않는다
    public bool IsFinished { get; private set; }

    // 1일째 새벽부터 흐른 초. 저장(009)이 쓴다
    public float ElapsedSeconds => elapsed;

    // 1일째부터
    public int Day { get; private set; } = 1;
    public DayPhase Phase { get; private set; } = DayPhase.Dawn;

    // 하루 안에서 지난 초 (0 ~ 하루 길이)
    public float TimeOfDay => elapsed - (Day - 1) * config.DayLengthSeconds;

    // 지금 시간대가 끝날 때까지 남은 비율 (1 → 0). 오른쪽 위 남은 막대가 쓴다
    public float PhaseRemaining01
    {
        get
        {
            GetPhaseRange(Phase, out float start, out float end);
            float length = end - start;
            return length <= 0f ? 0f : Mathf.Clamp01((end - TimeOfDay) / length);
        }
    }

    // 전역 조명 세기: 새벽에 밝아지고 해질녘에 어두워진다
    public float Brightness
    {
        get
        {
            GetPhaseRange(Phase, out float start, out float end);
            float t = end > start ? Mathf.Clamp01((TimeOfDay - start) / (end - start)) : 1f;
            switch (Phase)
            {
                case DayPhase.Dawn: return Mathf.Lerp(config.DawnStartBrightness, config.DayBrightness, t);
                case DayPhase.Dusk: return Mathf.Lerp(config.DayBrightness, config.NightBrightness, t);
                case DayPhase.Night: return config.NightBrightness;
                default: return config.DayBrightness;
            }
        }
    }

    // 새벽마다 (1일째 시작 포함). 인자는 새 날짜
    public event Action<int> DayStarted;
    public event Action<DayPhase> PhaseChanged;
    public event Action NightStarted;

    // 마지막 날(30일째) 밤이 끝나는 순간. 새 날은 시작하지 않는다 (GAME_SPEC 5-6)
    public event Action FinalNightEnded;

    private void Start()
    {
        // 구독자가 OnEnable에서 붙은 뒤에 1일째 새벽을 알린다 (세부 기획서 008 Q1)
        started = true;
        DayStarted?.Invoke(Day);
        PhaseChanged?.Invoke(Phase);
    }

    private void Update()
    {
        Advance(Time.deltaTime);
    }

    // 측정·디버그에서 시간을 건너뛸 때도 경계마다 event가 빠짐없이 나가게 한 경로로 흘린다
    public void Advance(float deltaTime)
    {
        if (!started || IsFinished || deltaTime <= 0f)
        {
            return;
        }
        elapsed += deltaTime;

        // 큰 deltaTime(배속·건너뛰기)으로 여러 경계를 한 번에 넘어도 순서대로 알린다
        while (true)
        {
            int day = Mathf.FloorToInt(elapsed / config.DayLengthSeconds) + 1;
            if (day > Day)
            {
                // 지난 날의 남은 시간대(해질녘·밤)를 먼저 거친 뒤 새 날로 넘어간다
                if (Phase != DayPhase.Night)
                {
                    SetPhase(Phase + 1);
                    continue;
                }
                if (Day >= config.SurvivalDays)
                {
                    // 마지막 밤의 끝에 멈춘다. "31일째"는 뜨지 않는다
                    elapsed = Day * config.DayLengthSeconds;
                    IsFinished = true;
                    FinalNightEnded?.Invoke();
                    return;
                }
                Day++;
                SetPhase(DayPhase.Dawn);
                DayStarted?.Invoke(Day);
                continue;
            }

            DayPhase target = PhaseAt(TimeOfDay);
            if (target > Phase)
            {
                SetPhase(Phase + 1);
                continue;
            }
            break;
        }
    }

    // 디버그 F4: 지금 시간대가 끝나는 순간 바로 뒤로 건너뛴다 (세부 기획서 009 Q5)
    public void SkipToNextPhase()
    {
        GetPhaseRange(Phase, out float start, out float end);
        Advance(end - TimeOfDay + 0.01f);
    }

    // 저장에서 불러온 시각으로 옮기고, 화면·체온이 새 날짜·시간대를 알도록 다시 알린다
    public void LoadElapsed(float seconds)
    {
        elapsed = Mathf.Max(0f, seconds);
        IsFinished = false;
        Day = Mathf.FloorToInt(elapsed / config.DayLengthSeconds) + 1;
        Phase = PhaseAt(TimeOfDay);
        DayStarted?.Invoke(Day);
        PhaseChanged?.Invoke(Phase);
    }

    private void SetPhase(DayPhase phase)
    {
        Phase = phase;
        PhaseChanged?.Invoke(phase);
        if (phase == DayPhase.Night)
        {
            NightStarted?.Invoke();
        }
    }

    private DayPhase PhaseAt(float timeOfDay)
    {
        if (timeOfDay < config.DawnEndSeconds) return DayPhase.Dawn;
        if (timeOfDay < config.DayEndSeconds) return DayPhase.Day;
        if (timeOfDay < config.DuskEndSeconds) return DayPhase.Dusk;
        return DayPhase.Night;
    }

    private void GetPhaseRange(DayPhase phase, out float start, out float end)
    {
        switch (phase)
        {
            case DayPhase.Dawn: start = 0f; end = config.DawnEndSeconds; break;
            case DayPhase.Day: start = config.DawnEndSeconds; end = config.DayEndSeconds; break;
            case DayPhase.Dusk: start = config.DayEndSeconds; end = config.DuskEndSeconds; break;
            default: start = config.DuskEndSeconds; end = config.DayLengthSeconds; break;
        }
    }
}
