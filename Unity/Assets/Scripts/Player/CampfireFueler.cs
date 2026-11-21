using System;
using UnityEngine;

// 커서에 든 연료(나뭇가지)로 모닥불을 누르면 한 개를 넣는다 (세부 기획서 LIT-01 Q1).
// 손이 닿지 않으면 놓기(CRF-02)처럼 걸어가서 넣는다. 걸어가는 중 직접 움직이거나 막히면 그만둔다.
// 어느 모닥불을 눌렀는지는 HeldItemCursorUI가 HandleClick으로 물어 온다(땅에 버리기보다 먼저).
public class CampfireFueler : MonoBehaviour
{
    [SerializeField] private HeldItem held;
    [SerializeField] private PlayerMover mover;
    [SerializeField] private PlacementConfig placementConfig;

    private Campfire target;
    private float bestDistance;
    private float stuckTime;

    // 넣은 모닥불과 안내 문구
    public event Action<string> Fueled;

    // 넣지 못한 이유 (불이 충분히 탄다, 갈 수 없다)
    public event Action<string> Failed;

    // 누른 화면 위치에 모닥불이 있으면 그 클릭을 맡는다(연료가 아니면 아무 일도 하지 않고 땅에 버리지도 않는다)
    public bool HandleClick(Ray ray)
    {
        Campfire campfire = FindUnder(ray);
        if (campfire == null)
        {
            return false;
        }
        if (!held.HasItem || held.Item != campfire.Data.FuelItem)
        {
            return true;
        }
        if (!campfire.CanAddFuel)
        {
            Failed?.Invoke(campfire.Data.FullMessage);
            return true;
        }
        target = campfire;
        bestDistance = Distance(campfire);
        stuckTime = 0f;
        if (bestDistance <= placementConfig.Reach)
        {
            Fuel();
        }
        return true;
    }

    private void Update()
    {
        if (target == null)
        {
            return;
        }
        // 플레이어가 직접 움직이거나, 그사이 커서의 연료가 없어지면 그만둔다
        if (mover.HasMoveInput || !held.HasItem || held.Item != target.Data.FuelItem)
        {
            Cancel();
            return;
        }
        float distance = Distance(target);
        if (distance <= placementConfig.Reach)
        {
            mover.StopAutoMove();
            Fuel();
            return;
        }
        Vector3 offset = target.transform.position - transform.position;
        mover.SetAutoMove(new Vector2(offset.x, offset.z).normalized);

        // 막혀 제자리걸음이면 그만둔다 (놓기와 같은 기준)
        if (distance < bestDistance - placementConfig.ProgressEpsilon)
        {
            bestDistance = distance;
            stuckTime = 0f;
        }
        else
        {
            stuckTime += Time.deltaTime;
            if (stuckTime > placementConfig.StuckSeconds)
            {
                Cancel();
                Failed?.Invoke(placementConfig.CantReachMessage);
            }
        }
    }

    private void Fuel()
    {
        Campfire campfire = target;
        target = null;
        if (campfire == null)
        {
            return;
        }
        if (!campfire.TryAddFuel())
        {
            Failed?.Invoke(campfire.Data.FullMessage);
            return;
        }
        held.ConsumeOne(campfire.Data.FuelItem);
        Fueled?.Invoke(string.Format(campfire.Data.FueledFormat, Mathf.RoundToInt(campfire.Data.FuelSeconds)));
    }

    private void Cancel()
    {
        if (target != null)
        {
            mover.StopAutoMove();
        }
        target = null;
    }

    // 그림이 겹치면 카메라에 가까운(앞에 그려진) 것을 고른다
    private static Campfire FindUnder(Ray ray)
    {
        Campfire best = null;
        float bestDistance = float.MaxValue;
        foreach (Campfire campfire in Campfire.Active)
        {
            if (campfire.VisualBounds.IntersectRay(ray, out float distance) && distance < bestDistance)
            {
                best = campfire;
                bestDistance = distance;
            }
        }
        return best;
    }

    // 높이는 빼고 땅 위 거리만 잰다
    private float Distance(Campfire campfire)
    {
        Vector3 d = campfire.transform.position - transform.position;
        d.y = 0f;
        return d.magnitude;
    }

    private void OnDisable()
    {
        Cancel();
    }
}
