using System.Collections.Generic;
using UnityEngine;

// 땅에 떨어진 아이템 하나 (세부 기획서 GAT-01). 줍기(INV-01)는 PlayerPickup이 이 목록에서 가까운 것을 찾는다.
// 그림 기준점이 가운데여도 아래끝이 땅에 닿도록 그림을 위로 올리고, 카메라 기울기만큼 세운다.
public class WorldItem : MonoBehaviour
{
    [SerializeField] private ItemData item;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Tooltip("이 묶음에 든 개수. 떨어뜨릴 때는 1개씩")]
    [SerializeField] private int count = 1;

    // 켜져 있는 떨어진 아이템 전부. 장면 전체를 뒤지지 않고 가까운 것을 고르려고 둔다
    private static readonly List<WorldItem> active = new List<WorldItem>();

    public static IReadOnlyList<WorldItem> Active => active;
    public ItemData Item => item;
    public int Count => count;

    // 쓰던 횃불이 땅에 떨어져도 닳은 시간을 잊지 않는다 (LIT-01)
    public float Used { get; set; }

    public Inventory.Slot ToSlot()
    {
        return new Inventory.Slot { Item = item, Count = count, Used = Used };
    }

    private void OnEnable()
    {
        active.Add(this);
    }

    private void OnDisable()
    {
        active.Remove(this);
    }

    // 주워서 땅에서 없앤다
    public void Collect()
    {
        active.Remove(this);
        Destroy(gameObject);
    }

    // 런타임에 떨어뜨릴 때 쓴다. 씬에 미리 놓을 때는 인스펙터 값으로 같은 모습을 만든다
    // count: 한 더미에 든 개수. 인벤토리에서 한 칸을 통째로 버릴 때(FIX-01) 1보다 크다
    public static WorldItem Spawn(ItemData data, Vector3 groundPosition, CameraConfig cameraConfig, Material material, Transform parent, int count = 1)
    {
        GameObject root = new GameObject("Item_" + data.Id);
        root.transform.SetParent(parent, true);
        root.transform.position = groundPosition;

        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(root.transform, false);
        SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
        if (material != null)
        {
            renderer.sharedMaterial = material;
        }

        CameraFacingSprite facing = root.AddComponent<CameraFacingSprite>();
        facing.SetConfig(cameraConfig);

        WorldItem worldItem = root.AddComponent<WorldItem>();
        worldItem.item = data;
        worldItem.count = Mathf.Max(1, count);
        worldItem.spriteRenderer = renderer;
        worldItem.Apply();
        return worldItem;
    }

    private void OnValidate()
    {
        if (item != null && spriteRenderer != null)
        {
            Apply();
        }
    }

    private void Apply()
    {
        spriteRenderer.sprite = item.WorldSprite;
        if (item.WorldSprite == null)
        {
            return;
        }
        // 그림 폭을 아이템에 정한 칸 수로 맞추고, 그림 아래끝이 기준점(땅)에 오게 올린다
        Bounds bounds = item.WorldSprite.bounds;
        float scale = item.WorldWidth / Mathf.Max(0.0001f, bounds.size.x);
        Transform visual = spriteRenderer.transform;
        visual.localScale = Vector3.one * scale;
        visual.localPosition = new Vector3(0f, -bounds.min.y * scale, 0f);
    }
}
