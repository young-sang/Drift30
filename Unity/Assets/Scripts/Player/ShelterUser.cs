using System;
using UnityEngine;

// 펼친 은신처를 쓴다 (세부 기획서 NOM-01): 해질녘·밤엔 들어가 자고, 새벽·낮엔 거둔다.
// E 키는 WorkbenchUser가 읽고, 제작대보다 은신처가 가까우면 Use()를 부른다(같은 키를 한 곳에서만 읽게).
// 자는 동안: 움직일 수 없고(이동 끔), 추위가 없고(ColdExposure가 IsSleeping을 읽음), 시간이 빨리 흐른다.
// 시간은 Time.timeScale로 빨리 흐르게 해, 배고픔·모닥불·덤불·자동 저장이 흐른 시간만큼 그대로 따라온다.
// 빌드에서도 동작한다. 에디터 전용 빨리 감기(GameSpeed)가 자는 중에 배율을 바꾸면 잠 배율로 되돌리고, 깨면 GameSpeed 값으로 돌아간다.
public class ShelterUser : MonoBehaviour
{
    [SerializeField] private CraftingConfig config;
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private Inventory inventory;
    [SerializeField] private SurvivalStats stats;
    [SerializeField] private PlayerMover mover;

    [Tooltip("펼칠 때 인벤토리의 닳은 값을 은신처로 옮긴다")]
    [SerializeField] private PlayerPlacer placer;

    [Tooltip("들개가 살아 있으면 잠들 수 없다 (THR-01 Q4). 비우면 보지 않는다")]
    [SerializeField] private BeastSpawner beasts;

    [Tooltip("깨면 돌아갈 빨리 감기 배율 (에디터 전용). 비우면 1")]
    [SerializeField] private GameSpeed gameSpeed;

    private Shelter nearest;
    private Shelter sleepingIn;
    private ShelterData sleepingData;

    // 손 닿는 거리(제작대와 같음) 안의 가장 가까운 은신처
    public Shelter Nearest => nearest;
    public bool IsSleeping => sleepingData != null;
    public ShelterData SleepingData => sleepingData;

    // 땅 위 거리 (가까운 은신처가 없으면 무한대). 제작대와 어느 쪽이 가까운지 고를 때 쓴다
    public float NearestDistance => nearest != null ? FlatDistance(nearest) : float.MaxValue;

    // 지금 E를 누르면 잘지 (아니면 거둔다)
    public bool CanSleepNow => timeManager.CurrentPhase == TimeManager.Phase.Dusk
        || timeManager.CurrentPhase == TimeManager.Phase.Night;

    public event Action<bool> SleepChanged;

    // 혼잣말. interrupt = 방금 누른 것에 대한 대답이면 true, 앞 말 뒤에 이어 할 말이면 false
    public event Action<string, bool> Said;

    private void OnEnable()
    {
        timeManager.PhaseStarted += HandlePhaseStarted;
        stats.Died += HandleDied;
        placer.Placed += HandlePlaced;
    }

    private void OnDisable()
    {
        timeManager.PhaseStarted -= HandlePhaseStarted;
        stats.Died -= HandleDied;
        placer.Placed -= HandlePlaced;
        if (IsSleeping)
        {
            EndSleep(false);
        }
    }

    private void Update()
    {
        nearest = IsSleeping ? null : FindNearest();
        if (!IsSleeping)
        {
            return;
        }
        // 잠자리가 사라졌으면(있을 수 없지만 안전하게) 깬다
        if (sleepingIn == null)
        {
            EndSleep(true);
            return;
        }
        // 멈춤 메뉴(0)는 그대로 두고, 그 밖에 배율이 바뀌었으면 잠 배율로 되돌린다
        if (Time.timeScale > 0f && !Mathf.Approximately(Time.timeScale, sleepingData.SleepTimeScale))
        {
            Time.timeScale = sleepingData.SleepTimeScale;
        }
    }

    public void Use(Shelter shelter)
    {
        if (shelter == null || IsSleeping || stats.IsDead)
        {
            return;
        }
        if (CanSleepNow)
        {
            // 거두기(새벽·낮)는 그대로 두고, 잠만 막는다
            if (beasts != null && beasts.AnyAlive)
            {
                Said?.Invoke(beasts.Config.SleepBlockedLine, true);
                return;
            }
            Sleep(shelter);
        }
        else
        {
            Pack(shelter);
        }
    }

    private void Pack(Shelter shelter)
    {
        ShelterData data = shelter.Data;
        var slot = new Inventory.Slot { Item = data.Item, Count = 1, Used = shelter.Used };
        if (!inventory.TryAddSlot(slot))
        {
            Said?.Invoke(data.FullText, true);
            return;
        }
        Destroy(shelter.gameObject);
        nearest = null;
        Said?.Invoke(data.PackedText, true);
    }

    private void Sleep(Shelter shelter)
    {
        sleepingIn = shelter;
        sleepingData = shelter.Data;
        placer.Cancel();
        mover.enabled = false;
        Time.timeScale = sleepingData.SleepTimeScale;
        SleepChanged?.Invoke(true);
    }

    // 새벽이 시작되면 깬다. PhaseStarted(Dawn)는 같은 프레임의 DayStarted(자동 저장)보다 먼저 불려
    // 닳은 횟수·부서짐이 새벽 저장에 들어간다
    private void HandlePhaseStarted(TimeManager.Phase phase)
    {
        if (phase != TimeManager.Phase.Dawn || !IsSleeping)
        {
            return;
        }
        ShelterData data = sleepingData;
        Shelter shelter = sleepingIn;
        EndSleep(true);
        Said?.Invoke(data.WokeText, true);
        if (shelter == null)
        {
            return;
        }
        shelter.AddNight();
        if (shelter.IsWornOut)
        {
            Destroy(shelter.gameObject);
            Said?.Invoke(data.CollapsedText, false);
        }
    }

    private void HandleDied()
    {
        // 게임 오버가 시간을 멈추므로 배율은 건드리지 않는다
        if (IsSleeping)
        {
            EndSleep(false);
        }
    }

    private void EndSleep(bool restoreTime)
    {
        sleepingIn = null;
        sleepingData = null;
        if (restoreTime)
        {
            Time.timeScale = gameSpeed != null ? gameSpeed.Current : 1f;
        }
        if (!stats.IsDead)
        {
            mover.enabled = true;
        }
        SleepChanged?.Invoke(false);
    }

    // 커서에서 펼친 은신처에 접혀 있던 닳은 값을 잇는다
    private void HandlePlaced(GameObject placed)
    {
        Shelter shelter = placed.GetComponent<Shelter>();
        if (shelter != null)
        {
            shelter.SetUsed(placer.LastPlacedUsed);
        }
    }

    private Shelter FindNearest()
    {
        Shelter best = null;
        float bestDistance = float.MaxValue;
        foreach (Shelter shelter in Shelter.Active)
        {
            float distance = FlatDistance(shelter);
            if (distance <= config.WorkbenchReach && distance < bestDistance)
            {
                best = shelter;
                bestDistance = distance;
            }
        }
        return best;
    }

    private float FlatDistance(Shelter shelter)
    {
        Vector3 d = shelter.transform.position - transform.position;
        d.y = 0f;
        return d.magnitude;
    }
}
