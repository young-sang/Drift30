using System;
using UnityEngine;

// 플레이어 가방. 칸마다 아이템 한 종류를 최대 스택까지 담는다.
// 넣기·바꾸기는 "전부 아니면 없음"이라 반쯤 들어가 자원이 사라지는 일이 없다 (세부 기획서 003 Q3, 006).
public class Inventory : MonoBehaviour
{
    public struct Slot
    {
        public ItemData Item;
        public int Count;

        // 물병처럼 물을 담는 아이템의 남은 횟수. 그런 아이템은 한 칸에 하나라 칸에 둔다
        public int Charges;

        public bool IsEmpty => Item == null || Count <= 0;
    }

    [SerializeField] private InventoryConfig config;

    private Slot[] slots;

    // 바뀐 칸 번호. 창은 그 칸만 다시 그린다
    public event Action<int> SlotChanged;

    public int SlotCount => Slots.Length;

    // 다른 컴포넌트의 Awake·OnEnable에서 먼저 읽어도 되게 처음 쓸 때 만든다
    private Slot[] Slots => slots ??= new Slot[config.SlotCount];

    public Slot GetSlot(int index)
    {
        return Slots[index];
    }

    public bool CanAdd(ItemData item, int amount)
    {
        return CanAddTo(Slots, item, amount);
    }

    public bool TryAdd(ItemData item, int amount)
    {
        if (!CanAdd(item, amount))
        {
            return false;
        }

        Slot[] next = (Slot[])Slots.Clone();
        AddTo(next, item, amount);
        Commit(next);
        return true;
    }

    // 제작: 재료를 모두 빼고 결과물을 넣는다. 재료가 모자라거나, 뺀 뒤에도 결과물 자리가 없으면 아무것도 바꾸지 않는다.
    // 재료를 빼서 생긴 빈자리에 결과물이 들어갈 수 있으므로 반드시 뺀 다음 상태로 자리를 확인한다.
    public bool TryExchange(RecipeData.Ingredient[] costs, ItemData result, int resultCount)
    {
        Slot[] next = (Slot[])Slots.Clone();
        foreach (RecipeData.Ingredient cost in costs)
        {
            if (CountIn(next, cost.Item) < cost.Count)
            {
                return false;
            }
            RemoveFrom(next, cost.Item, cost.Count);
        }

        if (!CanAddTo(next, result, resultCount))
        {
            return false;
        }
        AddTo(next, result, resultCount);
        Commit(next);
        return true;
    }

    // 재료를 뺀 뒤 결과물이 들어갈 자리가 있는지만 본다 (제작 목록 표시·실패 이유용)
    public bool HasRoomAfterExchange(RecipeData.Ingredient[] costs, ItemData result, int resultCount)
    {
        Slot[] next = (Slot[])Slots.Clone();
        foreach (RecipeData.Ingredient cost in costs)
        {
            RemoveFrom(next, cost.Item, Mathf.Min(cost.Count, CountIn(next, cost.Item)));
        }
        return CanAddTo(next, result, resultCount);
    }

    // 칸과 상관없이 아이템을 빼야 할 때(모닥불 연료) 쓴다. 모자라면 아무것도 빼지 않는다
    public bool TryRemove(ItemData item, int count)
    {
        if (item == null || count <= 0 || GetCount(item) < count)
        {
            return false;
        }

        Slot[] next = (Slot[])Slots.Clone();
        RemoveFrom(next, item, count);
        Commit(next);
        return true;
    }

    public bool Has(ItemData item)
    {
        return GetCount(item) > 0;
    }

    public int GetCount(ItemData item)
    {
        return CountIn(Slots, item);
    }

    // 먹기처럼 특정 칸에서 빼야 할 때 쓴다. 다 빠지면 빈칸이 된다
    public bool RemoveFromSlot(int index, int count)
    {
        Slot slot = Slots[index];
        if (slot.IsEmpty || count <= 0 || slot.Count < count)
        {
            return false;
        }

        int left = slot.Count - count;
        Slots[index] = left > 0 ? new Slot { Item = slot.Item, Count = left, Charges = slot.Charges } : new Slot();
        SlotChanged?.Invoke(index);
        return true;
    }

    public void SetCharges(int index, int charges)
    {
        Slot slot = Slots[index];
        if (slot.IsEmpty || !slot.Item.IsWaterContainer)
        {
            return;
        }
        slot.Charges = Mathf.Clamp(charges, 0, slot.Item.MaxCharges);
        Slots[index] = slot;
        SlotChanged?.Invoke(index);
    }

    // 저장에서 불러올 때 칸 전체를 바꾼다. 칸 수가 다르면 앞에서부터 맞는 만큼만 넣는다 (세부 기획서 009)
    public void SetSlots(Slot[] loaded)
    {
        Slot[] next = new Slot[Slots.Length];
        for (int i = 0; i < next.Length && i < loaded.Length; i++)
        {
            next[i] = loaded[i].IsEmpty ? new Slot() : loaded[i];
        }
        Commit(next);
    }

    // 샘에서 채울 물병: 덜 찬 것 중 앞 칸 (세부 기획서 006 Q3). 없으면 -1
    public int FindContainerToFill()
    {
        for (int i = 0; i < Slots.Length; i++)
        {
            Slot slot = Slots[i];
            if (!slot.IsEmpty && slot.Item.IsWaterContainer && slot.Charges < slot.Item.MaxCharges)
            {
                return i;
            }
        }
        return -1;
    }

    private void Commit(Slot[] next)
    {
        Slot[] previous = Slots;
        slots = next;
        for (int i = 0; i < next.Length; i++)
        {
            if (previous[i].Item != next[i].Item || previous[i].Count != next[i].Count || previous[i].Charges != next[i].Charges)
            {
                SlotChanged?.Invoke(i);
            }
        }
    }

    private static int CountIn(Slot[] array, ItemData item)
    {
        int total = 0;
        foreach (Slot slot in array)
        {
            if (!slot.IsEmpty && slot.Item == item)
            {
                total += slot.Count;
            }
        }
        return total;
    }

    private static bool CanAddTo(Slot[] array, ItemData item, int amount)
    {
        if (item == null || amount <= 0)
        {
            return false;
        }

        int room = 0;
        foreach (Slot slot in array)
        {
            if (slot.IsEmpty)
            {
                room += item.MaxStack;
            }
            else if (slot.Item == item)
            {
                room += item.MaxStack - slot.Count;
            }

            if (room >= amount)
            {
                return true;
            }
        }
        return false;
    }

    // 같은 아이템 칸을 먼저 채워야 칸이 흩어지지 않는다
    private static void AddTo(Slot[] array, ItemData item, int amount)
    {
        for (int i = 0; i < array.Length && amount > 0; i++)
        {
            if (!array[i].IsEmpty && array[i].Item == item && array[i].Count < item.MaxStack)
            {
                amount = Fill(array, i, item, amount);
            }
        }
        for (int i = 0; i < array.Length && amount > 0; i++)
        {
            if (array[i].IsEmpty)
            {
                amount = Fill(array, i, item, amount);
            }
        }
    }

    // 뒤 칸부터 빼서 앞쪽 칸 배치를 덜 흔든다
    private static void RemoveFrom(Slot[] array, ItemData item, int count)
    {
        for (int i = array.Length - 1; i >= 0 && count > 0; i--)
        {
            if (array[i].IsEmpty || array[i].Item != item)
            {
                continue;
            }
            int taken = Mathf.Min(array[i].Count, count);
            int left = array[i].Count - taken;
            array[i] = left > 0 ? new Slot { Item = item, Count = left, Charges = array[i].Charges } : new Slot();
            count -= taken;
        }
    }

    // 칸에 들어가는 만큼 넣고 남은 개수를 돌려준다. 새로 넣은 물병은 비어 있다
    private static int Fill(Slot[] array, int index, ItemData item, int amount)
    {
        int current = array[index].IsEmpty ? 0 : array[index].Count;
        int added = Mathf.Min(item.MaxStack - current, amount);
        array[index] = new Slot { Item = item, Count = current + added, Charges = array[index].IsEmpty ? 0 : array[index].Charges };
        return amount - added;
    }
}
