using System;
using UnityEngine;

// 마우스 커서에 든 인벤토리 칸 하나 (세부 기획서 FOD-01).
// 칸을 클릭하면 그 칸이 통째로 커서로 오고, 다른 칸에 놓기·합치기·바꾸기, 원래 칸으로 되돌리기,
// 땅에 버리기, 먹을 수 있으면 하나 먹기를 한다. 어디를 눌렀는지 판단은 UI가 하고 여기는 결과만 맡는다.
public class HeldItem : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private ItemDropper dropper;
    [SerializeField] private SurvivalStats stats;

    private Inventory.Slot held;
    private int origin = -1;

    public event Action Changed;

    // 먹은 아이템과 실제로 더해 준 배고픔 양(넘쳐 버려진 몫 포함한 아이템 값)
    public event Action<ItemData, float> Ate;

    // 붕대를 감은 아이템과 그 회복량 (SUR-04)
    public event Action<ItemData, float> Healed;

    // 체력이 가득이라 감지 않았을 때 (SUR-04)
    public event Action HealRefused;

    public bool HasItem => !held.IsEmpty;
    public ItemData Item => held.Item;
    public int Count => held.Count;

    // 제작 재료를 셀 때 커서에 든 몫 (인벤토리에서 잠시 꺼낸 것뿐이라 함께 센다)
    public int CountOf(ItemData item)
    {
        return HasItem && held.Item == item ? held.Count : 0;
    }

    // 저장에서 되살린다 (SAV-01). 원래 칸은 알 수 없으므로 되돌리면 빈 칸으로 간다
    public void Restore(ItemData item, int count, float used = 0f)
    {
        held = item != null && count > 0 ? new Inventory.Slot { Item = item, Count = count, Used = used } : new Inventory.Slot();
        origin = -1;
        Changed?.Invoke();
    }

    public bool PickUp(int index)
    {
        if (HasItem)
        {
            return false;
        }
        Inventory.Slot slot = inventory.TakeAll(index);
        if (slot.IsEmpty)
        {
            return false;
        }
        held = slot;
        origin = index;
        Changed?.Invoke();
        return true;
    }

    // 빈 칸이면 놓고, 같은 아이템이면 합치고(넘치면 커서에 남음), 다른 아이템이면 서로 바꾼다
    public bool PlaceAt(int index)
    {
        if (!HasItem || index < 0 || index >= inventory.SlotCount)
        {
            return false;
        }
        Inventory.Slot target = inventory.GetSlot(index);
        if (target.IsEmpty)
        {
            inventory.SetSlot(index, held);
            Clear();
            return true;
        }
        if (target.Item == held.Item)
        {
            int moved = Mathf.Min(held.Item.MaxStack - target.Count, held.Count);
            if (moved <= 0)
            {
                return false;
            }
            inventory.SetSlot(index, new Inventory.Slot { Item = target.Item, Count = target.Count + moved });
            held.Count -= moved;
            if (held.Count <= 0)
            {
                Clear();
            }
            else
            {
                Changed?.Invoke();
            }
            return true;
        }
        inventory.SetSlot(index, held);
        held = target;
        origin = index;
        Changed?.Invoke();
        return true;
    }

    // 원래 칸이 비어 있으면 거기로, 아니면 인벤토리에 넣는다. 들어갈 자리가 없으면 그대로 든다
    public bool ReturnToOrigin()
    {
        if (!HasItem)
        {
            return false;
        }
        if (origin >= 0 && origin < inventory.SlotCount && inventory.GetSlot(origin).IsEmpty)
        {
            inventory.SetSlot(origin, held);
            Clear();
            return true;
        }
        // 쓰던 횃불은 닳은 시간째 넣는다 (LIT-01)
        if (inventory.TryAddSlot(held))
        {
            Clear();
            return true;
        }
        return false;
    }

    public void DropAll()
    {
        if (!HasItem)
        {
            return;
        }
        dropper.Drop(held.Item, held.Count, held.Used);
        Clear();
    }

    // 저장에 적을 닳은 시간 (LIT-01)
    public float Used => HasItem ? held.Used : 0f;

    // 커서에 든 것에서 하나를 쓴다 (씨앗 심기, RES-01). 다른 아이템이면 쓰지 않는다
    public bool ConsumeOne(ItemData item)
    {
        if (!HasItem || held.Item != item)
        {
            return false;
        }
        held.Count--;
        if (held.Count <= 0)
        {
            Clear();
        }
        else
        {
            Changed?.Invoke();
        }
        return true;
    }

    // 배고픔이 가득이어도 먹는다. 넘치는 만큼은 버려진다 (FOD-01 Q2)
    public bool EatOne()
    {
        if (!HasItem || !held.Item.IsFood || stats == null || stats.IsDead)
        {
            return false;
        }
        ItemData food = held.Item;
        stats.AddHunger(food.HungerRestore);
        held.Count--;
        Ate?.Invoke(food, food.HungerRestore);
        if (held.Count <= 0)
        {
            Clear();
        }
        else
        {
            Changed?.Invoke();
        }
        return true;
    }

    // 플레이어를 클릭했을 때: 먹을 수 있으면 먹고(FOD-01), 감을 수 있으면 감는다(SUR-04)
    public bool UseOnPlayer()
    {
        if (!HasItem)
        {
            return false;
        }
        if (held.Item.IsFood)
        {
            return EatOne();
        }
        return HealOne();
    }

    // 먹기와 달리 체력이 가득이면 쓰지 않는다. 붕대는 만들어 둔 준비물이라 헛되이 줄면 안 된다 (SUR-04)
    public bool HealOne()
    {
        if (!HasItem || !held.Item.IsHealing || stats == null || stats.IsDead)
        {
            return false;
        }
        if (stats.IsHealthFull)
        {
            HealRefused?.Invoke();
            return false;
        }
        ItemData bandage = held.Item;
        stats.Heal(bandage.HealthRestore);
        held.Count--;
        Healed?.Invoke(bandage, bandage.HealthRestore);
        if (held.Count <= 0)
        {
            Clear();
        }
        else
        {
            Changed?.Invoke();
        }
        return true;
    }

    private void Clear()
    {
        held = new Inventory.Slot();
        origin = -1;
        Changed?.Invoke();
    }
}
