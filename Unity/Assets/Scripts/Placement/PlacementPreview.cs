using UnityEngine;

// 놓기 모드 동안 마우스 칸에 설치물 그림을 반투명하게 보인다. 놓을 수 있으면 초록, 없으면 빨강 (세부 기획서 007 Q1).
public class PlacementPreview : MonoBehaviour
{
    [SerializeField] private PlacementController controller;
    [SerializeField] private PlaceablesConfig config;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private ItemData shownItem;

    private void OnEnable()
    {
        controller.PreviewChanged += HandlePreviewChanged;
        controller.PlacingChanged += HandlePlacingChanged;
        spriteRenderer.enabled = false;
    }

    private void OnDisable()
    {
        controller.PreviewChanged -= HandlePreviewChanged;
        controller.PlacingChanged -= HandlePlacingChanged;
    }

    private void HandlePlacingChanged(bool placing)
    {
        spriteRenderer.enabled = placing;
        shownItem = null;
    }

    private void HandlePreviewChanged(Vector3 position, ItemData item, bool valid)
    {
        if (item != shownItem)
        {
            // 프리팹의 그림과 그림 위치를 그대로 빌려 놓았을 때와 같은 모습으로 보인다
            SpriteRenderer source = item.PlaceablePrefab.GetComponentInChildren<SpriteRenderer>();
            spriteRenderer.sprite = source.sprite;
            spriteRenderer.transform.localPosition = source.transform.localPosition;
            shownItem = item;
        }

        transform.position = position;
        spriteRenderer.color = valid ? config.PreviewValidColor : config.PreviewInvalidColor;
    }
}
