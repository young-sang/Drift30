using System;
using UnityEngine;

// 플레이어 전용 칸(손·모자·옷·가방) 상태 (세부 기획서 INV-02). 칸마다 아이템 하나를 가진다.
// 인벤토리 칸에서 꺼내 전용 칸으로 옮기고, 원래 있던 것은 방금 빈 그 칸에 돌려놓는다.
// 방금 비운 칸으로 돌려놓으므로 인벤토리가 가득 차도 바꿔 들 수 있다.
public class PlayerEquipment : MonoBehaviour
{
    [SerializeField] private Inventory inventory;

    [Tooltip("휘두르는 동안에는 바꾸지 않는다")]
    [SerializeField] private PlayerToolUse toolUse;

    [Tooltip("줍기·채집 동안에는 바꾸지 않는다")]
    [SerializeField] private PlayerPickup pickup;

    [Tooltip("제작대 놓기 중의 우클릭은 놓기 취소에만 쓴다 (FIX-01)")]
    [SerializeField] private PlayerPlacer placer;

    // EquipSlot 값을 번호로 쓴다 (손·모자·옷·가방)
    private readonly ItemData[] slots = new ItemData[4];

    // 바뀐 전용 칸. UI와 손 그림이 구독한다
    public event Action<EquipSlot> Changed;

    // 내려놓을 인벤토리 자리가 없을 때
    public event Action Full;

    public ItemData Get(EquipSlot slot)
    {
        return IsValid(slot) ? slots[(int)slot] : null;
    }

    // 손에 든 도구 종류. 휘두르기(ACT-01)와 손 그림이 읽는다
    public PlayerToolCarry.Tool HandTool
    {
        get
        {
            ItemData hand = slots[(int)EquipSlot.Hand];
            return hand != null ? hand.ToolKind : PlayerToolCarry.Tool.EmptyHand;
        }
    }

    // 인벤토리 칸의 아이템을 맞는 전용 칸으로 옮긴다. 재료처럼 들어갈 칸이 없으면 아무 일도 없다
    public bool TryEquipFromInventory(int index)
    {
        if (IsBusy() || index < 0 || index >= inventory.SlotCount)
        {
            return false;
        }
        Inventory.Slot source = inventory.GetSlot(index);
        if (source.IsEmpty || !IsValid(source.Item.EquipSlot))
        {
            return false;
        }
        EquipSlot target = source.Item.EquipSlot;
        ItemData previous = slots[(int)target];
        ItemData item = inventory.TakeOne(index);
        if (previous != null && !inventory.TryPutAt(index, previous) && !inventory.TryAdd(previous, 1))
        {
            // 한 칸에 여러 개 쌓인 아이템이라 칸이 비지 않았고 다른 자리도 없을 때: 되돌린다
            inventory.TryAdd(item, 1);
            Full?.Invoke();
            return false;
        }
        slots[(int)target] = item;
        Changed?.Invoke(target);
        return true;
    }

    // 전용 칸의 아이템을 인벤토리로 돌려놓는다. 자리가 없으면 그대로 두고 알린다
    public bool TryUnequip(EquipSlot slot)
    {
        if (IsBusy() || !IsValid(slot) || slots[(int)slot] == null)
        {
            return false;
        }
        if (!inventory.TryAdd(slots[(int)slot], 1))
        {
            Full?.Invoke();
            return false;
        }
        slots[(int)slot] = null;
        Changed?.Invoke(slot);
        return true;
    }

    // 저장에서 되살린다 (SAV-01)
    public void Restore(EquipSlot slot, ItemData item)
    {
        if (!IsValid(slot))
        {
            return;
        }
        slots[(int)slot] = item;
        Changed?.Invoke(slot);
    }

    private bool IsBusy()
    {
        return (toolUse != null && toolUse.IsSwinging) || (pickup != null && pickup.IsPicking)
            || (placer != null && placer.BlocksRightClick);
    }

    private bool IsValid(EquipSlot slot)
    {
        return slot >= 0 && (int)slot < slots.Length;
    }
}
