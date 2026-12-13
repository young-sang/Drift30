using System;
using UnityEngine;

// 이동 날 땅 흔들림 (세부 기획서 JRN-01). 생물이 걷는 날에는 하루 시각 기준으로 일정 간격마다 땅이 흔들린다.
// 흔들리는 동안 플레이어는 느리게 걷고 휘두르기·줍기·뜯기를 못 한다. 죽지는 않는다.
// 화면 흔들림·코드 연출은 넣지 않는다(거절된 결정). 보이는 신호는 흔들리기 전 혼잣말뿐이다.
// 흔들림 구간은 하루 시각에서 계산하므로 저장하지 않아도 이어하면 같은 자리에서 이어진다.
public class GroundShake : MonoBehaviour
{
    [SerializeField] private WinterCycle journey;
    [SerializeField] private TimeManager timeManager;

    // 플레이어 스크립트가 장면 참조 없이 읽는다(Player 오브젝트를 고치지 않으려고)
    public static bool IsShaking { get; private set; }
    public static float MoveSpeedFactor { get; private set; } = 1f;

    // 흔들리기 조금 전 혼잣말
    public event Action<string> Warned;

    // 흔들림이 시작되거나 끝날 때
    public event Action<bool> ShakingChanged;

    // 이미 예고한 흔들림 (날짜·몇 번째 흔들림). 같은 흔들림을 두 번 알리지 않게
    private long warnedKey = -1;

    private void OnDisable()
    {
        // 장면이 끝나면 다른 판에 남지 않게 되돌린다
        IsShaking = false;
        MoveSpeedFactor = 1f;
    }

    private void Update()
    {
        WinterConfig config = journey.Config;
        bool moving = journey.Current == JourneyStage.Moving;
        float interval = config.ShakeInterval;
        float t = timeManager.TimeOfDay;
        int index = Mathf.FloorToInt(t / interval);
        float within = t - index * interval;
        float shakeFrom = interval - config.ShakeSeconds;
        float warnFrom = shakeFrom - config.ShakeWarnSeconds;
        // 다음 날로 넘어가는 마지막 토막은 하루 안에 다 들어오지 않으면 흔들지 않는다
        bool fits = (index + 1) * interval <= timeManager.Config.DayLength;

        SetShaking(moving && fits && within >= shakeFrom);

        if (moving && fits && within >= warnFrom && within < shakeFrom)
        {
            long key = (long)timeManager.Day * 1000 + index;
            if (key != warnedKey)
            {
                warnedKey = key;
                Warned?.Invoke(config.ShakeWarnLine);
            }
        }
    }

    private void SetShaking(bool shaking)
    {
        MoveSpeedFactor = shaking ? journey.Config.ShakeMoveFactor : 1f;
        if (shaking == IsShaking)
        {
            return;
        }
        IsShaking = shaking;
        ShakingChanged?.Invoke(shaking);
    }
}
