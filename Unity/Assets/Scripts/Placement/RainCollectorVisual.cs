using UnityEngine;

// 빗물받이 그림: 물이 1회분이라도 고여 있으면 찬 그림, 비어 있으면 빈 그림 (ART-01).
// 고이는 규칙은 RainCollector가 맡고, 이 스크립트는 보여 주기만 한다.
public class RainCollectorVisual : MonoBehaviour
{
    [SerializeField] private RainCollector rainCollector;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite emptySprite;
    [SerializeField] private Sprite filledSprite;

    private void LateUpdate()
    {
        // 물 양은 시간과 채집으로만 바뀌어 이벤트가 없다. 그림 한 장 바꾸는 비용이라 매 프레임 확인한다
        spriteRenderer.sprite = rainCollector.Charges > 0 ? filledSprite : emptySprite;
    }
}
