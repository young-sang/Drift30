using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// 플레이어 주변 자원을 감지해 대상을 고르고, E를 누르면 채집한다 (GAME_SPEC 3장).
// 화면 표시는 하지 않고 event로만 알린다. UI가 구독한다.
public class ResourceGatherer : MonoBehaviour
{
    [SerializeField] private GatheringConfig config;
    [SerializeField] private Inventory inventory;

    [Tooltip("Player/Interact (E). 템플릿 액션에 Hold가 걸려 있어 누른 순간만 읽는다")]
    [SerializeField] private InputActionReference interactAction;

    private readonly List<Collider2D> overlapResults = new List<Collider2D>();
    private ContactFilter2D filter;
    private float nextGatherTime;

    public event Action<ResourceNode> TargetChanged;
    public event Action<ItemData, int> Gathered;
    // 안내 문구가 자원 종류마다 달라("도끼가 필요하다" / "곡괭이가 필요하다") 자원 데이터를 넘긴다
    public event Action<ResourceNodeData> ToolMissing;
    public event Action<ItemData> InventoryFull;

    public ResourceNode CurrentTarget { get; private set; }

    private void Awake()
    {
        // 덤불처럼 지나갈 수 있는 자원은 트리거라서 트리거도 잡아야 한다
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
            TryGather();
        }
    }

    private ResourceNode FindNearestAvailable()
    {
        Vector2 origin = transform.position;
        Physics2D.OverlapCircle(origin, config.DetectRadius, filter, overlapResults);

        ResourceNode nearest = null;
        float nearestSqr = float.MaxValue;
        foreach (Collider2D hit in overlapResults)
        {
            ResourceNode node = hit.GetComponentInParent<ResourceNode>();
            if (node == null || !node.IsAvailable)
            {
                continue;
            }

            // 큰 나무처럼 충돌체가 커도 '밑동까지의 거리'로 비교해야 가까운 쪽이 직관과 맞는다
            float sqr = (node.Position - origin).sqrMagnitude;
            if (sqr < nearestSqr)
            {
                nearestSqr = sqr;
                nearest = node;
            }
        }
        return nearest;
    }

    private void TryGather()
    {
        // 길게 누르거나 아주 빠르게 연타해도 간격을 지킨다 (세부 기획서 002: 0.3초)
        if (CurrentTarget == null || Time.time < nextGatherTime)
        {
            return;
        }
        nextGatherTime = Time.time + config.GatherCooldown;

        ResourceNodeData data = CurrentTarget.Data;
        if (!HasTool(data.RequiredTool))
        {
            ToolMissing?.Invoke(data);
            return;
        }

        // 얻는 개수는 마지막 타격에서 정해지므로, 그 전에 자리를 확인해야 자원이 헛되이 사라지지 않는다.
        // 범위 드롭은 최대치로 확인해 굴림 결과와 상관없이 넘치지 않게 한다 (세부 기획서 003 Q3)
        bool lastHit = CurrentTarget.HitsLeft == 1;
        if (lastHit && !inventory.CanAdd(data.DropItem, data.DropMax))
        {
            InventoryFull?.Invoke(data.DropItem);
            return;
        }

        int amount = CurrentTarget.Strike();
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

    private void SetTarget(ResourceNode target)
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
