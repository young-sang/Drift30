using System;
using UnityEngine;
using UnityEngine.InputSystem;

// 제작대 곁에서 E로 제작대 창을 여닫는다 (세부 기획서 CRF-04).
// 창이 열려 있어도 시간이 흐르고 움직일 수 있다. 열린 제작대에서 멀어지거나 쓰러지면 저절로 닫힌다.
// Esc로 닫기는 Esc를 함께 쓰는 PauseMenuUI가 Close()를 불러 처리한다 (멈춤 메뉴보다 창 닫기가 먼저).
// 펼친 은신처(NOM-01)도 같은 E를 쓴다. 둘 다 손 닿는 거리 안이면 더 가까운 쪽을 고르고, 은신처면 ShelterUser에 넘긴다.
// 자는 동안에는 E를 받지 않는다.
// 구조 표식(END-01 → SYS-04, 코드 이름은 Rift)도 같은 E를 쓴다. 표식이 제작대·은신처보다 가까우면 EndingController에 확인 창을 맡긴다.
// 베틀(NOM-03)도 Workbench 컴포넌트라 같은 규칙으로 찾고 연다. 시설마다 거리는 config.ReachFor로 다르게 둘 수 있다.
public class WorkbenchUser : MonoBehaviour
{
    [SerializeField] private CraftingConfig config;
    [SerializeField] private SurvivalStats stats;

    [Tooltip("펼친 은신처 자기·거두기 (NOM-01). 비우면 제작대만 본다")]
    [SerializeField] private ShelterUser shelterUser;

    [Tooltip("구조 표식 (END-01 → SYS-04). 비우면 표식을 보지 않는다")]
    [SerializeField] private DeepRift rift;
    [SerializeField] private EndingController ending;

    private Workbench nearest;
    private Workbench current;

    // 손 닿는 거리 안의 가장 가까운 제작대 ([E] 안내)
    public Workbench Nearest => nearest;
    public bool IsOpen => current != null;

    // 지금 창을 연 시설 (창 UI가 자기 목록의 시설인지 본다)
    public Workbench Current => current;
    public ShelterUser ShelterUser => shelterUser;

    // E를 누르면 은신처를 쓸지 (제작대보다 은신처가 가깝거나 제작대가 없을 때)
    public bool ShelterIsTarget => shelterUser != null && !shelterUser.IsSleeping && shelterUser.Nearest != null
        && (nearest == null || shelterUser.NearestDistance < FlatDistance(nearest));

    public DeepRift Rift => rift;

    // E를 누르면 구조 표식에서 배를 부를지 (표식이 생겼고 손 거리 안이며, 제작대·은신처보다 가까울 때)
    public bool RiftIsTarget
    {
        get
        {
            if (rift == null || ending == null || !rift.InReach(transform.position))
            {
                return false;
            }
            float distance = rift.DistanceTo(transform.position);
            bool benchCloser = nearest != null && FlatDistance(nearest) < distance;
            bool shelterCloser = shelterUser != null && shelterUser.Nearest != null && shelterUser.NearestDistance < distance;
            return !benchCloser && !shelterCloser;
        }
    }

    public event Action<Workbench> NearestChanged;
    public event Action<bool> OpenChanged;

    private void Update()
    {
        SetNearest(FindNearest());

        if (current != null && (!current.isActiveAndEnabled || stats.IsDead || !InReach(current)))
        {
            Close();
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.eKey.wasPressedThisFrame || stats.IsDead
            || (shelterUser != null && shelterUser.IsSleeping))
        {
            return;
        }
        if (current != null)
        {
            Close();
        }
        else if (RiftIsTarget)
        {
            ending.RequestConfirm();
        }
        else if (ShelterIsTarget)
        {
            shelterUser.Use(shelterUser.Nearest);
        }
        else if (nearest != null)
        {
            current = nearest;
            OpenChanged?.Invoke(true);
        }
    }

    public void Close()
    {
        if (current == null)
        {
            return;
        }
        current = null;
        OpenChanged?.Invoke(false);
    }

    private Workbench FindNearest()
    {
        Workbench best = null;
        float bestDistance = float.MaxValue;
        foreach (Workbench bench in Workbench.Active)
        {
            float distance = FlatDistance(bench);
            if (distance <= config.ReachFor(bench.Source) && distance < bestDistance)
            {
                best = bench;
                bestDistance = distance;
            }
        }
        return best;
    }

    private bool InReach(Workbench bench)
    {
        return FlatDistance(bench) <= config.ReachFor(bench.Source);
    }

    // 높이는 빼고 땅 위 거리만 잰다
    private float FlatDistance(Workbench bench)
    {
        Vector3 d = bench.transform.position - transform.position;
        d.y = 0f;
        return d.magnitude;
    }

    private void SetNearest(Workbench bench)
    {
        if (nearest == bench)
        {
            return;
        }
        nearest = bench;
        NearestChanged?.Invoke(bench);
    }

    private void OnDisable()
    {
        Close();
    }
}
