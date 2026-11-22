using UnityEngine;

// 스페이스를 누르면 반응할 대상 하나를 살짝 밝힌다 (세부 기획서 UX-01 R1·R2, 굶지마식).
// 대상은 PlayerToolUse가 고르는 규칙 그대로 계산만 해서 받는다(누르기 전에 알 수 있게).
// 밝히기는 그림(Sprites-Default)의 _Color에 배율을 곱하는 방식이라 새 그림이 필요 없고,
// 렌더러 색(SpriteRenderer.color)은 건드리지 않아 다른 연출과 겹치지 않는다.
public class InteractionHighlighter : MonoBehaviour
{
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    [SerializeField] private PlayerToolUse toolUse;
    [SerializeField] private InventoryConfig config;

    private Component current;
    private SpriteRenderer[] renderers = new SpriteRenderer[0];
    private MaterialPropertyBlock block;

    private void Awake()
    {
        block = new MaterialPropertyBlock();
    }

    private void LateUpdate()
    {
        Component target = toolUse.isActiveAndEnabled ? toolUse.PeekTarget() : null;
        if (target == current)
        {
            return;
        }
        SetBrightness(1f);
        current = target;
        renderers = target != null ? target.GetComponentsInChildren<SpriteRenderer>() : new SpriteRenderer[0];
        SetBrightness(config.HighlightBrightness);
    }

    private void OnDisable()
    {
        SetBrightness(1f);
        current = null;
        renderers = new SpriteRenderer[0];
    }

    private void SetBrightness(float brightness)
    {
        // 에디터에서 플레이 중 다시 컴파일되면 Awake에서 만든 블록이 비어 있을 수 있어 여기서도 만든다
        if (block == null)
        {
            block = new MaterialPropertyBlock();
        }
        if (renderers == null)
        {
            return;
        }
        foreach (SpriteRenderer renderer in renderers)
        {
            // 그사이 사라진 대상(주워진 아이템 등)은 건너뛴다
            if (renderer == null)
            {
                continue;
            }
            renderer.GetPropertyBlock(block);
            block.SetColor(ColorId, new Color(brightness, brightness, brightness, 1f));
            renderer.SetPropertyBlock(block);
        }
    }
}
