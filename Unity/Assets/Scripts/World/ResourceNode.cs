using System;
using UnityEngine;

// 도구에 맞은 횟수를 세고, 다 차면 자원을 땅에 떨어뜨린 뒤 그루터기로 바꾸거나 사라진다 (세부 기획서 GAT-01).
// 맞은 횟수는 떠났다 돌아와도 이어진다. 흔들림 같은 그림 반응은 ChopHitAnimation이 따로 맡는다.
[RequireComponent(typeof(Choppable))]
public class ResourceNode : MonoBehaviour
{
    // 떨어질 자리를 다시 고르는 최대 횟수. 이만큼 실패하면 마지막 후보에 그냥 떨어뜨린다
    private const int MaxDropTries = 12;

    [SerializeField] private ResourceNodeData data;
    [SerializeField] private Choppable choppable;
    [SerializeField] private CapsuleCollider body;

    [Tooltip("대상의 그림 묶음(카메라 기울기를 맡는 부모). 다 캐서 사라질 때 함께 없앤다")]
    [SerializeField] private GameObject visualRoot;

    [Tooltip("다 캔 뒤 그림을 바꿀 SpriteRenderer (나무의 Visual)")]
    [SerializeField] private SpriteRenderer visual;

    [Tooltip("떨어진 아이템을 세울 기울기")]
    [SerializeField] private CameraConfig cameraConfig;

    [Tooltip("떨어진 아이템 그림 재질. 3D 렌더러에서 보이는 Sprites-Default")]
    [SerializeField] private Material itemMaterial;

    [Tooltip("떨어진 아이템을 담을 부모. 비우면 씬 최상위")]
    [SerializeField] private Transform dropParent;

    [Tooltip("떨어진 아이템이 밑동에서 포물선으로 날아가는 움직임 (UX-02). 비우면 바로 놓인다")]
    [SerializeField] private FeelConfig feel;

    private int hits;

    public int Hits => hits;
    public bool IsDepleted { get; private set; }

    // 마지막 타격으로 채집이 끝난 순간. 소리·연출이 나중에 구독한다
    public event Action<ResourceNode> Harvested;

    private void OnEnable()
    {
        choppable.Hit += HandleHit;
    }

    private void OnDisable()
    {
        choppable.Hit -= HandleHit;
    }

    // 저장에서 되살린다 (SAV-01). 다 캔 상태면 떨어뜨리지 않고 모습만 다 캔 것으로 바꾼다
    public void RestoreState(int savedHits, bool depleted)
    {
        hits = savedHits;
        if (depleted && !IsDepleted)
        {
            IsDepleted = true;
            Deplete();
        }
    }

    private void HandleHit()
    {
        if (IsDepleted)
        {
            return;
        }
        hits++;
        if (hits < data.HitsToHarvest)
        {
            return;
        }
        IsDepleted = true;
        DropItems();
        Deplete();
        Harvested?.Invoke(this);
    }

    private void DropItems()
    {
        if (data.DropItem == null)
        {
            return;
        }
        Vector3 center = transform.position;
        // 첫 아이템 방향을 무작위로 잡고 나머지는 고르게 돌려, 겹치지 않게 둘레에 흩는다
        float startAngle = UnityEngine.Random.Range(0f, 360f);
        for (int i = 0; i < data.DropCount; i++)
        {
            float baseAngle = startAngle + 360f * i / Mathf.Max(1, data.DropCount);
            Vector3 position = FindDropPosition(center, baseAngle);
            WorldItem.Spawn(data.DropItem, position, cameraConfig, itemMaterial, dropParent).PlayDrop(center, feel);
        }
        // 씨앗은 통나무 사이 방향으로 떨어뜨려 겹치지 않게 한다 (RES-01)
        int seeds = data.RollSeedCount();
        for (int i = 0; i < seeds; i++)
        {
            float baseAngle = startAngle + 180f / Mathf.Max(1, data.DropCount) + 360f * i / Mathf.Max(1, seeds);
            WorldItem.Spawn(data.SeedItem, FindDropPosition(center, baseAngle), cameraConfig, itemMaterial, dropParent).PlayDrop(center, feel);
        }
    }

    private Vector3 FindDropPosition(Vector3 center, float baseAngle)
    {
        Vector3 candidate = center;
        for (int attempt = 0; attempt < MaxDropTries; attempt++)
        {
            float angle = (baseAngle + attempt * 37f) * Mathf.Deg2Rad;
            float distance = UnityEngine.Random.Range(data.DropDistanceMin, data.DropDistanceMax);
            candidate = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * distance;
            // 해안 상자·다른 대상 위에 떨어지면 줍지 못하므로 비어 있는 땅을 고른다.
            // 자기 충돌체는 곧 줄어들거나 없어지므로 함께 걸러 낸다
            if (!IsBlocked(candidate))
            {
                return candidate;
            }
        }
        return candidate;
    }

    private bool IsBlocked(Vector3 position)
    {
        Collider[] hitsAround = Physics.OverlapSphere(position + Vector3.up * 0.5f, 0.15f, ~0, QueryTriggerInteraction.Ignore);
        foreach (Collider hit in hitsAround)
        {
            if (hit != body && hit.attachedRigidbody == null)
            {
                return true;
            }
        }
        return false;
    }

    private void Deplete()
    {
        choppable.enabled = false;
        if (data.DepletedSprite != null)
        {
            // 그루터기: 그림만 바꾸고 작은 충돌로 남는다. 다시 자라지 않는다(GAME_SPEC 5-2)
            visual.sprite = data.DepletedSprite;
            body.radius = data.DepletedRadius;
            return;
        }
        // 돌무더기: 한 번만 캐므로 그림과 충돌을 모두 없앤다
        if (visualRoot != null)
        {
            Destroy(visualRoot);
        }
        Destroy(gameObject);
    }
}
