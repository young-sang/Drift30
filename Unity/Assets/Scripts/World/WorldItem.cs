using UnityEngine;

// 땅에 떨어진 아이템 하나 (세부 기획서 GAT-01). 지금은 보이기만 한다. 줍기는 다음 단계에서 이 위에 붙인다.
// 그림 기준점이 가운데여도 아래끝이 땅에 닿도록 그림을 위로 올리고, 카메라 기울기만큼 세운다.
public class WorldItem : MonoBehaviour
{
    [SerializeField] private ItemData item;
    [SerializeField] private SpriteRenderer spriteRenderer;

    public ItemData Item => item;

    // 런타임에 떨어뜨릴 때 쓴다. 씬에 미리 놓을 때는 인스펙터 값으로 같은 모습을 만든다
    public static WorldItem Spawn(ItemData data, Vector3 groundPosition, CameraConfig cameraConfig, Material material, Transform parent)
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
