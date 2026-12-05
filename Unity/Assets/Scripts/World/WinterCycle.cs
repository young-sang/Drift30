using System;
using UnityEngine;

// 거대 생물의 상태와 첫 겨울 (세부 기획서 WIN-01, DIR-01 4-1-1).
// 생물은 화면에 보이지 않고, 날짜에 따라 잠듦 → 깨어 걸음(징조) → 추운 곳(겨울) → 다시 잠듦으로 바뀐다.
// 상태는 날짜만으로 정해지므로 따로 저장하지 않는다(이어하면 같은 날짜에서 다시 계산).
// 새벽마다 상태를 정하고 C# event로 알린다. 화면·혼잣말·추위는 이 신호만 받는다.
public class WinterCycle : MonoBehaviour
{
    public enum Stage
    {
        Asleep,
        Waking,
        Winter,
        AfterWinter
    }

    [SerializeField] private TimeManager timeManager;
    [SerializeField] private WinterConfig config;

    // 모닥불·덤불은 실행 중에 생겨 장면 참조를 받을 수 없으므로 정적 값으로 읽게 한다
    public static float CampfireBurnRate { get; private set; } = 1f;
    public static bool RegrowPaused { get; private set; }

    // 상태가 바뀔 때마다
    public event Action<Stage> StageChanged;

    // 징조 날의 새벽 (0부터 몇 번째 징조 날인지)
    public event Action<int> OmenDayStarted;

    // 겨울 첫날 새벽
    public event Action WinterStarted;

    public Stage Current { get; private set; } = Stage.Asleep;
    public WinterConfig Config => config;
    public bool IsWinter => Current == Stage.Winter;

    // 지금 화면 색조 세기 (0~1)
    public float TintAlpha { get; private set; }

    private void OnEnable()
    {
        timeManager.DayStarted += HandleDayStarted;
    }

    private void OnDisable()
    {
        timeManager.DayStarted -= HandleDayStarted;
        // 장면이 끝나면 다른 판에 남지 않게 되돌린다
        CampfireBurnRate = 1f;
        RegrowPaused = false;
    }

    private void HandleDayStarted(int day)
    {
        Stage stage = StageFor(day);
        TintAlpha = TintFor(day, stage);
        CampfireBurnRate = stage == Stage.Winter ? config.CampfireBurnRate : 1f;
        RegrowPaused = stage == Stage.Winter;

        bool changed = stage != Current;
        Current = stage;
        if (changed)
        {
            StageChanged?.Invoke(stage);
        }
        if (stage == Stage.Waking)
        {
            OmenDayStarted?.Invoke(day - config.OmenStartDay);
        }
        else if (stage == Stage.Winter && day == config.WinterStartDay)
        {
            WinterStarted?.Invoke();
        }
    }

    public Stage StageFor(int day)
    {
        if (day < config.OmenStartDay)
        {
            return Stage.Asleep;
        }
        if (day < config.WinterStartDay)
        {
            return Stage.Waking;
        }
        // 이번엔 한 번만 (WIN-01 Q3). 끝나면 잠든 채로 남는다
        return day < config.WinterEndDay ? Stage.Winter : Stage.AfterWinter;
    }

    private float TintFor(int day, Stage stage)
    {
        switch (stage)
        {
            case Stage.Waking:
                return config.OmenTintAlpha(day - config.OmenStartDay);
            case Stage.Winter:
                return config.WinterTintAlpha;
            default:
                return 0f;
        }
    }
}
