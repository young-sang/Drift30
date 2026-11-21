using System;
using UnityEngine;

// 플레이어 전용 칸(손·모자·옷·가방) 상태 (세부 기획서 INV-02). 칸마다 아이템 하나를 가진다.
// 인벤토리 칸에서 꺼내 전용 칸으로 옮기고, 원래 있던 것은 방금 빈 그 칸에 돌려놓는다.
// 방금 비운 칸으로 돌려놓으므로 인벤토리가 가득 차도 바꿔 들 수 있다.
// 쓰던 횃불처럼 닳은 시간이 있는 아이템은 그 값도 함께 옮긴다 (LIT-01).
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
    private readonly Inventory.Slot[] slots = new Inventory.Slot[4];

    // 바뀐 전용 칸. UI와 손 그림이 구독한다
    public event Action<EquipSlot> Changed;

    // 닳은 시간만 바뀐 칸. 막대만 다시 그리면 되므로 Changed(깜빡임)와 나눈다
    public event Action<EquipSlot> UsedChanged;

    // 내려놓을 인벤토리 자리가 없을 때
    public event Action Full;

    public ItemData Get(EquipSlot slot)
    {
        return IsValid(slot) ? slots[(int)slot].Item : null;
    }

    // 닳은 시간 (초). 닳지 않는 아이템은 0
    public float GetUsed(EquipSlot slot)
    {
        return IsValid(slot) ? slots[(int)slot].Used : 0f;
    }

    // 손에 든 도구 종류. 휘두르기(ACT-01)와 손 그림이 읽는다
    public PlayerToolCarry.Tool HandTool
    {
        get
        {
            ItemData hand = slots[(int)EquipSlot.Hand].Item;
            return hand != null ? hand.ToolKind : PlayerToolCarry.Tool.EmptyHand;
        }
    }

    // 손에 든 동안 닳게 한다 (TorchBurner). 바뀐 값을 UI가 그리도록 알린다
    public void AddUsed(EquipSlot slot, float seconds)
    {
        if (!IsValid(slot) || slots[(int)slot].IsEmpty)
        {
            return;
        }
        slots[(int)slot].Used += seconds;
        UsedChanged?.Invoke(slot);
    }

    // 다 닳은 것을 칸에서 없앤다 (다 탄 횃불)
    public void Remove(EquipSlot slot)
    {
        if (!IsValid(slot) || slots[(int)slot].IsEmpty)
        {
            return;
        }
        slots[(int)slot] = new Inventory.Slot();
        Changed?.Invoke(slot);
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
        Inventory.Slot previous = slots[(int)target];
        Inventory.Slot item = inventory.TakeOneSlot(index);
        if (!previous.IsEmpty && !inventory.TryPutSlotAt(index, previous) && !inventory.TryAddSlot(previous))
        {
            // 한 칸에 여러 개 쌓인 아이템이라 칸이 비지 않았고 다른 자리도 없을 때: 되돌린다
            inventory.TryAddSlot(item);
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
        if (IsBusy() || !IsValid(slot) || slots[(int)slot].IsEmpty)
        {
            return false;
        }
        if (!inventory.TryAddSlot(slots[(int)slot]))
        {
            Full?.Invoke();
            return false;
        }
        slots[(int)slot] = new Inventory.Slot();
        Changed?.Invoke(slot);
        return true;
    }

    // 저장에서 되살린다 (SAV-01·LIT-01)
    public void Restore(EquipSlot slot, ItemData item, float used = 0f)
    {
        if (!IsValid(slot))
        {
            return;
        }
        slots[(int)slot] = item != null ? new Inventory.Slot { Item = item, Count = 1, Used = used } : new Inventory.Slot();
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
