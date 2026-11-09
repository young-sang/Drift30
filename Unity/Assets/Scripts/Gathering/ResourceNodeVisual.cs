using UnityEngine;

// 노드 상태를 그림으로 보여 준다: 가득 찬 모습 / 빈 모습(그루터기·빈 덤불) / 사라짐, 맞을 때 흔들림.
// 흔들림은 그림(자식)만 움직여 충돌체와 감지 위치는 그대로 둔다.
public class ResourceNodeVisual : MonoBehaviour
{
    [SerializeField] private ResourceNode node;
    [SerializeField] private GatheringConfig config;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite fullSprite;

    [Tooltip("다 캔 뒤 모습. 사라지는 자원은 비워 둔다")]
    [SerializeField] private Sprite depletedSprite;

    private Vector3 restLocalPosition;
    private float shakeTimeLeft;

    private void Awake()
    {
        restLocalPosition = spriteRenderer.transform.localPosition;
    }

    private void OnEnable()
    {
        node.Hit += HandleHit;
        node.Depleted += HandleStateChanged;
        node.Restored += HandleStateChanged;
        node.StateLoaded += HandleStateChanged;
        Refresh();
    }

    private void OnDisable()
    {
        node.Hit -= HandleHit;
        node.Depleted -= HandleStateChanged;
        node.Restored -= HandleStateChanged;
        node.StateLoaded -= HandleStateChanged;
    }

    private void HandleHit(ResourceNode hitNode)
    {
        // 한 번에 끝나는 자원은 곧바로 모습이 바뀌므로 흔들 필요가 없다
        if (hitNode.HitsLeft > 0)
        {
            shakeTimeLeft = config.HitShakeDuration;
        }
    }

    private void HandleStateChanged(ResourceNode changedNode)
    {
        shakeTimeLeft = 0f;
        Refresh();
    }

    private void Refresh()
    {
        if (node.IsAvailable)
        {
            spriteRenderer.enabled = true;
            spriteRenderer.sprite = fullSprite;
        }
        else
        {
            bool vanish = node.Data.VanishWhenDepleted || depletedSprite == null;
            spriteRenderer.enabled = !vanish;
            spriteRenderer.sprite = depletedSprite;
        }
        spriteRenderer.transform.localPosition = restLocalPosition;
    }

    private void LateUpdate()
    {
        if (shakeTimeLeft <= 0f)
        {
            return;
        }

        shakeTimeLeft -= Time.deltaTime;
        float offset = 0f;
        if (shakeTimeLeft > 0f)
        {
            // 좌우로 두 번 왕복. 픽셀 아트라 1픽셀 단위로 반올림한다
            float progress = 1f - shakeTimeLeft / config.HitShakeDuration;
            float wave = Mathf.Sin(progress * Mathf.PI * 4f);
            offset = Mathf.Round(wave) * config.HitShakeAmplitude;
        }
        spriteRenderer.transform.localPosition = restLocalPosition + new Vector3(offset, 0f, 0f);
    }
}
