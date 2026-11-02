using System;
using UnityEngine;

// 가방 칸의 아이템을 쓴다 (GAME_SPEC 5-3·5-4).
// 음식·붕대는 1개를 빼고 회복량만큼 올리고, 물병은 남은 횟수 1을 줄이고 갈증을 올린다(빈 물병은 남는다).
// 수치가 가득이어도 쓸 수 있다 (세부 기획서 005 Q2).
public class ItemConsumer : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private SurvivalStats stats;

    public event Action<ItemData> Consumed;

    public bool TryConsume(int slotIndex)
    {
        Inventory.Slot slot = inventory.GetSlot(slotIndex);
        if (slot.IsEmpty || stats.IsDead)
        {
            return false;
        }

        ItemData item = slot.Item;
        if (item.IsWaterContainer)
        {
            if (slot.Charges <= 0)
            {
                return false;
            }
            inventory.SetCharges(slotIndex, slot.Charges - 1);
            stats.Restore(StatType.Thirst, item.ChargeThirstRestore);
            Consumed?.Invoke(item);
            return true;
        }

        if (!item.IsConsumable)
        {
            return false;
        }
        inventory.RemoveFromSlot(slotIndex, 1);
        stats.Restore(StatType.Hunger, item.HungerRestore);
        stats.Restore(StatType.Thirst, item.ThirstRestore);
        stats.Restore(StatType.Health, item.HealthRestore);
        Consumed?.Invoke(item);
        return true;
    }
}
