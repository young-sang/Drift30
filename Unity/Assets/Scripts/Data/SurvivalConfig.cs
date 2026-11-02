using UnityEngine;

// 난이도 단위로 바꿔 끼우는 생존 설정 (GAME_SPEC 5-7, 6장).
// 002에서는 자원 재생성에 필요한 값만 있고, 생존 수치·시간대는 004·008에서 추가한다.
[CreateAssetMenu(fileName = "SurvivalConfig", menuName = "Drift30/Survival Config")]
public class SurvivalConfig : ScriptableObject
{
    private const float MinMultiplier = 0.01f;

    [Header("시간")]
    [Tooltip("하루 길이 (초). GAME_SPEC 5-1: 480")]
    [SerializeField] private float dayLengthSeconds = 480f;

    [Header("배율 (재난·난이도가 바꾼다)")]
    [Tooltip("자원 재생성 시간 배율. 1 = 평소, 2 = 두 배 느리게")]
    [SerializeField] private float resourceRespawnMultiplier = 1f;

    public float DayLengthSeconds => dayLengthSeconds;

    // 0이 되면 채집하자마자 되살아나 무한 채집이 되므로 읽을 때도 한 번 더 막는다
    public float ResourceRespawnMultiplier => Mathf.Max(MinMultiplier, resourceRespawnMultiplier);

    private void OnValidate()
    {
        dayLengthSeconds = Mathf.Max(1f, dayLengthSeconds);
        resourceRespawnMultiplier = Mathf.Max(MinMultiplier, resourceRespawnMultiplier);
    }
}
