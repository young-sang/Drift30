using UnityEngine;

// 빈 노드를 정해진 시간 뒤 되살린다 (GAME_SPEC 3장 "ResourceSpawner").
// 시간 × 배율을 비는 순간에 계산하므로, 재난이 배율을 바꾸면 그 뒤에 빈 자원부터 반영된다.
[RequireComponent(typeof(ResourceNode))]
public class ResourceRespawner : MonoBehaviour
{
    [SerializeField] private ResourceNode node;
    [SerializeField] private SurvivalConfig survivalConfig;

    private float timeLeft;
    private bool waiting;

    // 저장(009)·디버그에서 남은 시간을 읽을 수 있게 연다
    public bool IsWaiting => waiting;
    public float TimeLeft => timeLeft;

    public void LoadState(bool isWaiting, float secondsLeft)
    {
        waiting = isWaiting;
        timeLeft = secondsLeft;
    }

    private void OnEnable()
    {
        node.Depleted += HandleDepleted;
    }

    private void OnDisable()
    {
        node.Depleted -= HandleDepleted;
    }

    private void HandleDepleted(ResourceNode depletedNode)
    {
        // 큰 나무·돌무더기는 한 번만 캔다 (세부 기획서 002 Q2)
        if (!node.Data.Respawns)
        {
            return;
        }

        timeLeft = node.Data.GetRespawnDuration(
            survivalConfig.DayLengthSeconds,
            survivalConfig.ResourceRespawnMultiplier);
        waiting = true;
    }

    private void Update()
    {
        if (!waiting)
        {
            return;
        }

        // 배속(008)을 따라가도록 스케일된 시간을 쓴다
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            waiting = false;
            node.Restore();
        }
    }
}
