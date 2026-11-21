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

        // 손에 들고 있어 닳은 시간 (초, LIT-01 횃불). 닳는 아이템은 한 칸에 1개라 칸마다 하나의 값이면 된다
        public float Used;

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

    // 정한 칸에서 하나를 꺼낸다 (전용 칸으로 옮기기, INV-02). 빈 칸이면 null
    public ItemData TakeOne(int index)
    {
        return TakeOneSlot(index).Item;
    }

    // 하나를 닳은 시간과 함께 꺼낸다 (쓰던 횃불을 손 칸으로, LIT-01). 빈 칸이면 빈 Slot
    public Slot TakeOneSlot(int index)
    {
        if (index < 0 || index >= Slots.Length || Slots[index].IsEmpty)
        {
            return new Slot();
        }
        Slot source = Slots[index];
        int remain = source.Count - 1;
        Slots[index] = remain > 0 ? new Slot { Item = source.Item, Count = remain, Used = source.Used } : new Slot();
        Changed?.Invoke(index);
        return new Slot { Item = source.Item, Count = 1, Used = source.Used };
    }

    // 닳은 시간을 지닌 채 넣는다. 닳지 않은 것은 보통처럼 쌓고, 쓰던 것은 빈 칸에 따로 둔다 (LIT-01)
    public bool TryAddSlot(Slot slot)
    {
        if (slot.IsEmpty)
        {
            return false;
        }
        if (slot.Used <= 0f)
        {
            return TryAdd(slot.Item, slot.Count);
        }
        for (int i = 0; i < Slots.Length; i++)
        {
            if (Slots[i].IsEmpty)
            {
                SetSlot(i, slot);
                return true;
            }
        }
        return false;
    }

    // 정한 칸이 비어 있을 때만 닳은 시간째 넣는다
    public bool TryPutSlotAt(int index, Slot slot)
    {
        if (slot.IsEmpty || index < 0 || index >= Slots.Length || !Slots[index].IsEmpty)
        {
            return false;
        }
        SetSlot(index, slot);
        return true;
    }

    // 칸 내용을 그대로 바꾼다 (커서에 든 것 놓기·바꾸기, FOD-01). 개수는 최대 스택을 넘지 않게 부르는 쪽이 맞춘다
    public void SetSlot(int index, Slot slot)
    {
        if (index < 0 || index >= Slots.Length)
        {
            return;
        }
        Slots[index] = slot.IsEmpty ? new Slot() : slot;
        Changed?.Invoke(index);
    }

    // 정한 칸을 통째로 꺼낸다 (버리기, FIX-01). 빈 칸이면 빈 Slot
    public Slot TakeAll(int index)
    {
        if (index < 0 || index >= Slots.Length || Slots[index].IsEmpty)
        {
            return new Slot();
        }
        Slot taken = Slots[index];
        Slots[index] = new Slot();
        Changed?.Invoke(index);
        return taken;
    }

    // 정한 칸이 비어 있을 때만 하나를 넣는다 (바꿔 든 도구를 방금 빈 칸에 돌려놓기, INV-02)
    public bool TryPutAt(int index, ItemData item)
    {
        if (item == null || index < 0 || index >= Slots.Length || !Slots[index].IsEmpty)
        {
            return false;
        }
        Put(index, item, 1);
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
