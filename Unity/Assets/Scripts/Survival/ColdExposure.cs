using System;
using UnityEngine;

// 겨울 추위 (세부 기획서 WIN-01). 겨울에 타는 모닥불 둘레 밖에 있으면 체력이 줄고, 밤에는 더 빨리 준다.
// 체온 게이지는 두지 않는다(WIN-01 Q1). 추위 속에 있는지만 event로 알리고 테두리는 UI가 그린다.
// 게임 시간(Time.deltaTime)으로 재므로 빨리 감기·게임 오버 멈춤을 그대로 따른다.
public class ColdExposure : MonoBehaviour
{
    [SerializeField] private WinterCycle winter;
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private SurvivalStats stats;

    [Tooltip("은신처에서 자는 동안은 추위가 없다 (NOM-01). 비우면 보지 않는다")]
    [SerializeField] private ShelterUser sleeper;

    // 추위 속에 들어가거나 벗어날 때
    public event Action<bool> ExposedChanged;

    public bool IsExposed { get; private set; }

    private void Update()
    {
        bool sleeping = sleeper != null && sleeper.IsSleeping;
        bool exposed = winter.IsWinter && !stats.IsDead && !sleeping && !IsProtected();
        if (exposed != IsExposed)
        {
            IsExposed = exposed;
            ExposedChanged?.Invoke(exposed);
        }
        if (!exposed)
        {
            return;
        }
        WinterConfig config = winter.Config;
        float rate = timeManager.CurrentPhase == TimeManager.Phase.Night ? config.ColdNightDamage : config.ColdDamage;
        // 뒤 바퀴의 겨울일수록 춥다 (JRN-01)
        rate *= winter.ColdMultiplier;
        stats.TakeDamage(rate * Time.deltaTime, SurvivalStats.DamageCause.Cold);
    }

    // 타는 모닥불 둘레 몇 칸 안인지 (땅 위 거리)
    private bool IsProtected()
    {
        float radius = winter.Config.ProtectionRadius;
        Vector3 here = transform.position;
        foreach (Campfire fire in Campfire.Active)
        {
            if (!fire.IsBurning)
            {
                continue;
            }
            Vector3 there = fire.transform.position;
            float dx = there.x - here.x;
            float dz = there.z - here.z;
            if (dx * dx + dz * dz <= radius * radius)
            {
                return true;
            }
        }
        return false;
    }
}
