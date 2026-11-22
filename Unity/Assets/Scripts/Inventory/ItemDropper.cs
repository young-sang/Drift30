using System;
using UnityEngine;

// 인벤토리 칸을 통째로 플레이어 발밑에 떨어뜨린다 (세부 기획서 FIX-01).
// 떨어진 것은 땅 아이템(WorldItem) 한 더미라 스페이스로 다시 주우면 한 번에 다 들어온다.
public class ItemDropper : MonoBehaviour
{
    private const int MaxTries = 8;

    [SerializeField] private Inventory inventory;
    [SerializeField] private InventoryConfig config;
    [SerializeField] private CameraConfig cameraConfig;

    [Tooltip("땅 아이템 그림 재질. 3D 렌더러에서 보이는 Sprites-Default")]
    [SerializeField] private Material itemMaterial;

    [Tooltip("떨어진 아이템을 담을 부모")]
    [SerializeField] private Transform dropParent;

    [Tooltip("버린 아이템이 발밑에서 포물선으로 떨어지는 움직임 (UX-02). 비우면 바로 놓인다")]
    [SerializeField] private FeelConfig feel;

    // 버린 아이템 (아이템, 개수)
    public event Action<ItemData, int> Dropped;

    public bool TryDrop(int index)
    {
        Inventory.Slot slot = inventory.TakeAll(index);
        if (slot.IsEmpty)
        {
            return false;
        }
        Drop(slot.Item, slot.Count, slot.Used);
        return true;
    }

    // 인벤토리 밖(커서에 든 것, FOD-01)에 있던 아이템을 발밑에 한 더미로 떨어뜨린다
    // used: 쓰던 횃불의 닳은 시간 (LIT-01)
    public void Drop(ItemData item, int count, float used = 0f)
    {
        if (item == null || count <= 0)
        {
            return;
        }
        WorldItem dropped = WorldItem.Spawn(item, FindDropPosition(), cameraConfig, itemMaterial, dropParent, count);
        dropped.Used = used;
        dropped.PlayDrop(transform.position, feel);
        Dropped?.Invoke(item, count);
    }

    // 발밑 둘레에서 비어 있는 땅을 고른다. 해안 상자·나무 위에 떨어지면 줍지 못하기 때문이다
    private Vector3 FindDropPosition()
    {
        Vector3 center = transform.position;
        center.y = 0f;
        float start = UnityEngine.Random.Range(0f, 360f);
        Vector3 candidate = center;
        for (int attempt = 0; attempt < MaxTries; attempt++)
        {
            float angle = (start + attempt * 45f) * Mathf.Deg2Rad;
            float distance = UnityEngine.Random.Range(config.DropDistanceMin, config.DropDistanceMax);
            candidate = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * distance;
            if (!IsBlocked(candidate))
            {
                return candidate;
            }
        }
        // 둘레가 다 막혔으면 서 있는 자리에 둔다
        return center;
    }

    private static bool IsBlocked(Vector3 position)
    {
        Collider[] hits = Physics.OverlapSphere(position + Vector3.up * 0.5f, 0.15f, ~0, QueryTriggerInteraction.Ignore);
        foreach (Collider hit in hits)
        {
            // 플레이어처럼 움직이는 몸은 비켜 가므로 막힌 것으로 치지 않는다
            if (hit.attachedRigidbody == null)
            {
                return true;
            }
        }
        return false;
    }
}
