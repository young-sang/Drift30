using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// 플레이어 주변의 E 대상(자원, 샘물, 모닥불, 빗물받이, 거처)을 감지해 가장 가까운 것을 고르고, E를 누르면
// 채집하거나, 마시거나 물병을 채우거나, 모닥불에 나뭇가지를 넣거나, 쉬기를 켜고 끈다 (GAME_SPEC 3장, 세부 기획서 005·007·008).
// 화면 표시는 하지 않고 event로만 알린다. UI가 구독한다.
public class ResourceGatherer : MonoBehaviour
{
    [SerializeField] private GatheringConfig config;
    [SerializeField] private Inventory inventory;

    [Tooltip("샘물을 마시면 갈증을 채운다")]
    [SerializeField] private SurvivalStats stats;
    [SerializeField] private SurvivalConfig survivalConfig;
    [SerializeField] private PlaceablesConfig placeablesConfig;

    [Tooltip("거처 안에서 E로 쉬기를 켜고 끈다 (세부 기획서 008)")]
    [SerializeField] private ShelterRest shelterRest;

    [Tooltip("Player/Interact (E). 템플릿 액션에 Hold가 걸려 있어 누른 순간만 읽는다")]
    [SerializeField] private InputActionReference interactAction;

    private readonly List<Collider2D> overlapResults = new List<Collider2D>();
    private ContactFilter2D filter;
    private float nextGatherTime;

    public event Action<Interactable> TargetChanged;
    public event Action<ItemData, int> Gathered;
    // 안내 문구가 자원 종류마다 달라("도끼가 필요하다" / "곡괭이가 필요하다") 자원 데이터를 넘긴다
    public event Action<ResourceNodeData> ToolMissing;
    public event Action<ItemData> InventoryFull;
    // 마신 양 (갈증)
    public event Action<float> Drank;
    public event Action<ItemData> ContainerFilled;
    // 짧은 안내 문구 ("+120초", "물이 없다" 등)
    public event Action<string> Feedback;

    public Interactable CurrentTarget { get; private set; }

    private void Awake()
    {
        // 덤불처럼 지나갈 수 있는 자원과 샘물 영역은 트리거라서 트리거도 잡아야 한다
        filter = ContactFilter2D.noFilter;
        filter.useTriggers = true;
    }

    private void OnEnable()
    {
        interactAction.action.Enable();
    }

    private void OnDisable()
    {
        interactAction.action.Disable();
        SetTarget(null);
    }

    private void Update()
    {
        SetTarget(FindNearestAvailable());

        if (interactAction.action.WasPressedThisFrame())
        {
            TryInteract();
        }
    }

    private Interactable FindNearestAvailable()
    {
        Vector2 origin = transform.position;
        Physics2D.OverlapCircle(origin, config.DetectRadius, filter, overlapResults);

        Interactable nearest = null;
        float nearestDistance = float.MaxValue;
        foreach (Collider2D hit in overlapResults)
        {
            Interactable target = hit.GetComponentInParent<Interactable>();
            if (target == null || !target.IsAvailable)
            {
                continue;
            }
            // 거처는 발이 안에 있을 때만 대상이다. 천막 옆을 지나가며 "쉬기"가 뜨지 않게 한다
            if (target is Shelter shelter && !shelterRest.IsInside(shelter))
            {
                continue;
            }

            // 큰 나무는 밑동까지, 넓은 연못은 가장자리까지 재야 가까운 쪽이 직관과 맞는다
            float distance = target.DistanceTo(origin);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = target;
            }
        }
        return nearest;
    }

    private void TryInteract()
    {
        // 길게 누르거나 아주 빠르게 연타해도 간격을 지킨다 (세부 기획서 002: 0.3초)
        if (CurrentTarget == null || Time.time < nextGatherTime)
        {
            return;
        }
        nextGatherTime = Time.time + config.GatherCooldown;

        if (CurrentTarget is WaterSource)
        {
            Drink();
        }
        else if (CurrentTarget is RainCollector collector)
        {
            DrinkFromCollector(collector);
        }
        else if (CurrentTarget is Campfire campfire)
        {
            FeedFire(campfire);
        }
        else if (CurrentTarget is Shelter shelter)
        {
            shelterRest.Toggle(shelter);
        }
        else if (CurrentTarget is ResourceNode node)
        {
            Gather(node);
        }
    }

    // 덜 찬 물병이 있으면 한 모금 대신 물병을 채운다 (세부 기획서 006 Q3).
    // 샘물은 무한하고 갈증이 가득이어도 마실 수 있다 (세부 기획서 005 Q2)
    private void Drink()
    {
        int container = inventory.FindContainerToFill();
        if (container >= 0)
        {
            ItemData bottle = inventory.GetSlot(container).Item;
            inventory.SetCharges(container, bottle.MaxCharges);
            ContainerFilled?.Invoke(bottle);
            return;
        }

        float amount = survivalConfig.SpringSipThirst;
        stats.Restore(StatType.Thirst, amount);
        Drank?.Invoke(amount);
    }

    // 빗물받이도 샘물과 같은 규칙이지만 고인 만큼만 쓴다 (세부 기획서 007 Q4)
    private void DrinkFromCollector(RainCollector collector)
    {
        if (collector.Charges <= 0)
        {
            Feedback?.Invoke(placeablesConfig.NoWaterText);
            return;
        }

        int container = inventory.FindContainerToFill();
        if (container >= 0)
        {
            Inventory.Slot slot = inventory.GetSlot(container);
            int taken = collector.Take(slot.Item.MaxCharges - slot.Charges);
            inventory.SetCharges(container, slot.Charges + taken);
            ContainerFilled?.Invoke(slot.Item);
            return;
        }

        collector.Take(1);
        float amount = survivalConfig.SpringSipThirst;
        stats.Restore(StatType.Thirst, amount);
        Drank?.Invoke(amount);
    }

    // 나뭇가지 1개를 넣어 연료를 늘린다. 꺼진 모닥불도 다시 붙는다 (GAME_SPEC 5-3, 세부 기획서 007 Q3)
    private void FeedFire(Campfire campfire)
    {
        if (!campfire.CanAddFuel)
        {
            Feedback?.Invoke(placeablesConfig.FuelFullText);
            return;
        }
        if (!inventory.TryRemove(placeablesConfig.CampfireFuelItem, 1))
        {
            Feedback?.Invoke(placeablesConfig.FuelMissingText);
            return;
        }
        campfire.AddFuel();
        Feedback?.Invoke(string.Format(placeablesConfig.FuelAddedFormat, placeablesConfig.CampfireFuelPerItem));
    }

    private void Gather(ResourceNode node)
    {
        ResourceNodeData data = node.Data;
        if (!HasTool(data.RequiredTool))
        {
            ToolMissing?.Invoke(data);
            return;
        }

        // 얻는 개수는 마지막 타격에서 정해지므로, 그 전에 자리를 확인해야 자원이 헛되이 사라지지 않는다.
        // 범위 드롭은 최대치로 확인해 굴림 결과와 상관없이 넘치지 않게 한다 (세부 기획서 003 Q3)
        bool lastHit = node.HitsLeft == 1;
        if (lastHit && !inventory.CanAdd(data.DropItem, data.DropMax))
        {
            InventoryFull?.Invoke(data.DropItem);
            return;
        }

        int amount = node.Strike();
        if (amount <= 0)
        {
            return;
        }

        inventory.TryAdd(data.DropItem, amount);
        Gathered?.Invoke(data.DropItem, amount);
        // 다 캔 자원은 바로 대상에서 빠진다
        SetTarget(FindNearestAvailable());
    }

    private bool HasTool(ItemData tool)
    {
        return tool == null || inventory.Has(tool);
    }

    private void SetTarget(Interactable target)
    {
        if (target == CurrentTarget)
        {
            return;
        }
        CurrentTarget = target;
        TargetChanged?.Invoke(target);
    }

    private void OnDrawGizmosSelected()
    {
        if (config == null)
        {
            return;
        }
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, config.DetectRadius);
    }
}
