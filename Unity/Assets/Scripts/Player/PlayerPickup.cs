using System;
using System.Collections;
using UnityEngine;

// 손이 닿는 거리의 떨어진 아이템 중 가장 가까운 것 하나를 주워 인벤토리에 넣는다 (세부 기획서 INV-01).
// 입력은 PlayerToolUse가 받는다: 스페이스는 줍기가 먼저이고, 주울 것이 없을 때만 휘두른다.
// 보고 있는 방향의 줍는 동작(정면·후면·옆 각 8프레임)을 틀고, 가장 낮게 숙인 순간 아이템이 들어간다. 줍는 동안은 움직이지 않는다.
public class PlayerPickup : MonoBehaviour
{
    private static readonly int FrontPickupState = Animator.StringToHash("Base Layer.FrontPickup");
    private static readonly int BackPickupState = Animator.StringToHash("Base Layer.BackPickup");
    private static readonly int SidePickupState = Animator.StringToHash("Base Layer.SidePickup");

    [SerializeField] private InventoryConfig config;
    [SerializeField] private Inventory inventory;
    [SerializeField] private PlayerMover mover;
    [SerializeField] private PlayerDirectionalAnimation directionalAnimation;

    public event Action<ItemData, int> PickedUp;

    // 주울 것은 있는데 인벤토리에 자리가 없을 때
    public event Action Full;

    public bool IsPicking { get; private set; }

    // 주울 것이 있으면 줍기를 시작하고 true. 줍는 중이거나 가득 차서 못 주워도 true(스페이스가 휘두르기로 넘어가지 않게)
    public bool TryPickupNearest()
    {
        if (IsPicking)
        {
            return true;
        }
        WorldItem nearest = FindNearest();
        if (nearest == null)
        {
            return false;
        }
        // 가득 찼으면 동작 없이 바로 알린다. 숙였다가 못 줍는 모습은 헛수고처럼 보여서다
        if (!inventory.CanAdd(nearest.Item, nearest.Count))
        {
            Full?.Invoke();
            return true;
        }
        StartCoroutine(Pickup(nearest));
        return true;
    }

    private IEnumerator Pickup(WorldItem target)
    {
        IsPicking = true;
        mover.enabled = false;
        directionalAnimation.PlayOverride(FrontPickupState, BackPickupState, SidePickupState);

        yield return new WaitForSeconds(config.PickupGrabSeconds);
        // 그사이 다른 경로로 사라졌을 수 있다
        if (target != null)
        {
            if (inventory.TryAdd(target.Item, target.Count))
            {
                ItemData item = target.Item;
                int count = target.Count;
                target.Collect();
                PickedUp?.Invoke(item, count);
            }
            else
            {
                Full?.Invoke();
            }
        }

        yield return new WaitForSeconds(Mathf.Max(0f, config.PickupSeconds - config.PickupGrabSeconds));
        Finish();
    }

    private void OnDisable()
    {
        if (IsPicking)
        {
            StopAllCoroutines();
            Finish();
        }
    }

    private void Finish()
    {
        directionalAnimation.EndOverride();
        mover.enabled = true;
        IsPicking = false;
    }

    private WorldItem FindNearest()
    {
        Vector3 origin = transform.position;
        WorldItem best = null;
        float bestDistance = config.PickupReach;
        foreach (WorldItem item in WorldItem.Active)
        {
            Vector3 offset = item.transform.position - origin;
            offset.y = 0f;
            float distance = offset.magnitude;
            if (distance <= bestDistance)
            {
                best = item;
                bestDistance = distance;
            }
        }
        return best;
    }
}
