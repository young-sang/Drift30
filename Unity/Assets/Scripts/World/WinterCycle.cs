using System;
using UnityEngine;

// 거대 생물의 여정 (세부 기획서 WIN-01 → JRN-01, DIR-01 4-1-1).
// 생물은 화면에 보이지 않고, 날짜에 따라 잠듦 → 징조 → 이동 → 겨울 → 잠듦 → 징조 → 이동 → 조용한 곳을 되풀이한다.
// 바퀴마다 겨울이 길고 추워지며, 단계 목록은 WinterConfig 데이터에 있다.
// 상태는 날짜만으로 정해지므로 따로 저장하지 않는다(이어하면 같은 날짜에서 다시 계산).
// 새벽마다 상태를 정하고 C# event로 알린다. 화면·혼잣말·추위·흔들림은 이 신호만 받는다.
// 이름은 장면 참조를 그대로 쓰려고 WinterCycle로 둔다.
public class WinterCycle : MonoBehaviour
{
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private WinterConfig config;

    // 모닥불·덤불은 실행 중에 생겨 장면 참조를 받을 수 없으므로 정적 값으로 읽게 한다
    public static float CampfireBurnRate { get; private set; } = 1f;
    public static bool RegrowPaused { get; private set; }

    // 단계 종류가 바뀔 때마다
    public event Action<JourneyStage> StageChanged;

    // 새벽 혼잣말 (징조·이동·조용한 곳)
    public event Action<string> DawnLineSpoken;

    // 겨울 첫날 새벽
    public event Action WinterStarted;

    // 겨울이 끝난 다음 날 새벽
    public event Action WinterEnded;

    public JourneyStage Current { get; private set; } = JourneyStage.Asleep;

    // 지금 몇 번째 바퀴인지 (0부터)
    public int Lap { get; private set; }

    // 지금 바퀴의 추위 배율 (난이도 배율과 곱해서 쓴다)
    public float ColdMultiplier { get; private set; } = 1f;

    public WinterConfig Config => config;
    public bool IsWinter => Current == JourneyStage.Winter;

    // 지금 화면 색조 세기 (0~1)
    public float TintAlpha { get; private set; }

    // 날짜 하나의 여정 위치
    public struct Position
    {
        public int Lap;
        public int LegIndex;
        public int DayInLeg;
        public JourneyStage Kind;
    }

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
        Position at = Locate(day);
        JourneyLeg leg = config.Leg(at.LegIndex);
        Lap = at.Lap;
        ColdMultiplier = config.ColdMultiplierAt(at.Lap);
        TintAlpha = TintFor(at, leg);
        CampfireBurnRate = at.Kind == JourneyStage.Winter ? config.CampfireBurnRate : 1f;
        RegrowPaused = at.Kind == JourneyStage.Winter;

        bool changed = at.Kind != Current;
        Current = at.Kind;
        if (changed)
        {
            StageChanged?.Invoke(at.Kind);
        }
        if (at.DayInLeg == 0)
        {
            if (at.Kind == JourneyStage.Winter)
            {
                WinterStarted?.Invoke();
            }
            else if (PreviousKind(at.LegIndex) == JourneyStage.Winter)
            {
                WinterEnded?.Invoke();
            }
        }
        string line = leg.DawnLine(at.DayInLeg);
        if (!string.IsNullOrEmpty(line))
        {
            DawnLineSpoken?.Invoke(line);
        }
    }

    // 날짜(1일째부터) → 바퀴·단계. 바퀴 길이가 날마다 다를 수 있어 앞에서부터 센다
    public Position Locate(int day)
    {
        Position at = new Position();
        int count = config.LegCount;
        if (count == 0)
        {
            return at;
        }
        int offset = Mathf.Max(0, day - 1);
        int lap = 0;
        int lapLength = config.LapLength(lap);
        // 바퀴 길이가 0이면 영원히 돌지 않게 막는다
        while (lapLength > 0 && offset >= lapLength)
        {
            offset -= lapLength;
            lap++;
            lapLength = config.LapLength(lap);
        }
        at.Lap = lap;
        for (int i = 0; i < count; i++)
        {
            int days = config.Leg(i).DaysAt(lap);
            if (offset < days)
            {
                at.LegIndex = i;
                at.DayInLeg = offset;
                at.Kind = config.Leg(i).Kind;
                return at;
            }
            offset -= days;
        }
        return at;
    }

    public JourneyStage StageFor(int day)
    {
        return Locate(day).Kind;
    }

    private JourneyStage PreviousKind(int legIndex)
    {
        int count = config.LegCount;
        return config.Leg((legIndex - 1 + count) % count).Kind;
    }

    private float TintFor(Position at, JourneyLeg leg)
    {
        switch (at.Kind)
        {
            case JourneyStage.Omen:
                return leg.Tinted ? config.OmenTintAlpha(at.DayInLeg) : 0f;
            case JourneyStage.Winter:
                return config.WinterTintAlpha;
            default:
                return 0f;
        }
    }
}
