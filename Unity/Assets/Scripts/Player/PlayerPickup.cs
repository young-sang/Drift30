using System;
using UnityEngine;

// 손이 닿는 거리의 떨어진 아이템 중 가장 가까운 것 하나를 인벤토리에 넣는다 (세부 기획서 INV-01).
// 입력은 PlayerToolUse가 받는다: 스페이스는 줍기가 먼저이고, 주울 것이 없을 때만 휘두른다.
public class PlayerPickup : MonoBehaviour
{
    [SerializeField] private InventoryConfig config;
    [SerializeField] private Inventory inventory;

    public event Action<ItemData, int> PickedUp;

    // 주울 것은 있는데 인벤토리에 자리가 없을 때
    public event Action Full;

    // 주울 것이 있으면 줍기를 시도하고 true. 가득 차서 못 주워도 true(스페이스가 휘두르기로 넘어가지 않게)
    public bool TryPickupNearest()
    {
        WorldItem nearest = FindNearest();
        if (nearest == null)
        {
            return false;
        }
        if (inventory.TryAdd(nearest.Item, nearest.Count))
        {
            ItemData item = nearest.Item;
            int count = nearest.Count;
            nearest.Collect();
            PickedUp?.Invoke(item, count);
        }
        else
        {
            Full?.Invoke();
        }
        return true;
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
