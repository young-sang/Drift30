using System;
using UnityEngine;

// 플레이어 가방. 칸마다 아이템 한 종류를 최대 스택까지 담는다.
// 넣기는 "전부 아니면 없음"이라 반쯤 들어가 자원이 사라지는 일이 없다 (세부 기획서 003 Q3).
public class Inventory : MonoBehaviour
{
    public struct Slot
    {
        public ItemData Item;
        public int Count;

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
        if (item == null || amount <= 0)
        {
            return false;
        }

        int room = 0;
        foreach (Slot slot in Slots)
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

    public bool TryAdd(ItemData item, int amount)
    {
        if (!CanAdd(item, amount))
        {
            return false;
        }

        // 같은 아이템 칸을 먼저 채워야 칸이 흩어지지 않는다
        for (int i = 0; i < Slots.Length && amount > 0; i++)
        {
            if (!Slots[i].IsEmpty && Slots[i].Item == item && Slots[i].Count < item.MaxStack)
            {
                amount = FillSlot(i, item, amount);
            }
        }
        for (int i = 0; i < Slots.Length && amount > 0; i++)
        {
            if (Slots[i].IsEmpty)
            {
                amount = FillSlot(i, item, amount);
            }
        }
        return true;
    }

    public bool Has(ItemData item)
    {
        return GetCount(item) > 0;
    }

    public int GetCount(ItemData item)
    {
        int total = 0;
        foreach (Slot slot in Slots)
        {
            if (!slot.IsEmpty && slot.Item == item)
            {
                total += slot.Count;
            }
        }
        return total;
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
        Slots[index] = left > 0 ? new Slot { Item = slot.Item, Count = left } : new Slot();
        SlotChanged?.Invoke(index);
        return true;
    }

    // 칸에 들어가는 만큼 넣고 남은 개수를 돌려준다
    private int FillSlot(int index, ItemData item, int amount)
    {
        int current = Slots[index].IsEmpty ? 0 : Slots[index].Count;
        int added = Mathf.Min(item.MaxStack - current, amount);
        Slots[index] = new Slot { Item = item, Count = current + added };
        SlotChanged?.Invoke(index);
        return amount - added;
    }
}
