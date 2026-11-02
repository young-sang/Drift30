using System;
using UnityEngine;

// 가방 칸의 음식을 먹는다: 1개를 빼고 ItemData의 회복량만큼 생존 수치를 올린다 (GAME_SPEC 5-4).
// 수치가 가득이어도 먹을 수 있다 (세부 기획서 005 Q2).
public class ItemConsumer : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private SurvivalStats stats;

    public event Action<ItemData> Consumed;

    public bool TryConsume(int slotIndex)
    {
        Inventory.Slot slot = inventory.GetSlot(slotIndex);
        if (slot.IsEmpty || !slot.Item.IsConsumable || stats.IsDead)
        {
            return false;
        }

        ItemData item = slot.Item;
        inventory.RemoveFromSlot(slotIndex, 1);
        stats.Restore(StatType.Hunger, item.HungerRestore);
        stats.Restore(StatType.Thirst, item.ThirstRestore);
        stats.Restore(StatType.Health, item.HealthRestore);
        Consumed?.Invoke(item);
        return true;
    }
}
