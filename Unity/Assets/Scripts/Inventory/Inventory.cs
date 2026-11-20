using System;
using UnityEngine;

// 플레이어 인벤토리 (세부 기획서 INV-01). 칸마다 아이템 한 종류와 개수를 가진다.
// 같은 아이템은 있던 칸에 먼저 쌓고, 넘치면 앞에서부터 첫 빈 칸에 쌓는다.
// 다 들어갈 때만 넣는다: 일부만 들어가면 땅에 남은 몫이 헷갈리므로 통째로 거절한다.
public class Inventory : MonoBehaviour
{
    [Serializable]
    public struct Slot
    {
        public ItemData Item;
        public int Count;

        public bool IsEmpty => Item == null || Count <= 0;
    }

    [SerializeField] private InventoryConfig config;

    private Slot[] slots;

    // 바뀐 칸 번호. UI는 이것만 구독해 그린다
    public event Action<int> Changed;

    public int SlotCount => Slots.Length;

    private Slot[] Slots
    {
        get
        {
            if (slots == null)
            {
                slots = new Slot[config.SlotCount];
            }
            return slots;
        }
    }

    public Slot GetSlot(int index)
    {
        return Slots[index];
    }

    public bool CanAdd(ItemData item, int count)
    {
        return Room(item) >= count;
    }

    public bool TryAdd(ItemData item, int count)
    {
        if (item == null || count <= 0 || !CanAdd(item, count))
        {
            return false;
        }
        int left = count;
        // 이미 있는 칸을 먼저 채운다
        for (int i = 0; i < Slots.Length && left > 0; i++)
        {
            if (Slots[i].Item == item && Slots[i].Count < item.MaxStack)
            {
                left = Put(i, item, left);
            }
        }
        // 남으면 앞에서부터 빈 칸
        for (int i = 0; i < Slots.Length && left > 0; i++)
        {
            if (Slots[i].IsEmpty)
            {
                left = Put(i, item, left);
            }
        }
        return true;
    }

    // 모든 칸을 합친 개수 (제작 재료 확인, CRF-01)
    public int CountOf(ItemData item)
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

    // 다 있을 때만 뺀다. 뒤 칸부터 빼서 앞쪽에 모인 칸이 덜 흐트러지게 한다
    public bool TryRemove(ItemData item, int count)
    {
        if (item == null || count <= 0 || CountOf(item) < count)
        {
            return false;
        }
        int left = count;
        for (int i = Slots.Length - 1; i >= 0 && left > 0; i--)
        {
            if (Slots[i].IsEmpty || Slots[i].Item != item)
            {
                continue;
            }
            int taken = Mathf.Min(left, Slots[i].Count);
            int remain = Slots[i].Count - taken;
            Slots[i] = remain > 0 ? new Slot { Item = item, Count = remain } : new Slot();
            left -= taken;
            Changed?.Invoke(i);
        }
        return true;
    }

    // 이 아이템을 더 넣을 수 있는 개수
    private int Room(ItemData item)
    {
        if (item == null)
        {
            return 0;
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
        }
        return room;
    }

    private int Put(int index, ItemData item, int amount)
    {
        int current = Slots[index].IsEmpty ? 0 : Slots[index].Count;
        int added = Mathf.Min(amount, item.MaxStack - current);
        Slots[index] = new Slot { Item = item, Count = current + added };
        Changed?.Invoke(index);
        return amount - added;
    }
}
