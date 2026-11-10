using System;
using UnityEngine;

// 섬 위 자원 한 자리의 상태(채집 가능 / 빔)와 남은 타격 수만 맡는다.
// 도구 확인은 채집하는 쪽(ResourceGatherer), 다시 생기기는 ResourceRespawner, 그림은 ResourceNodeVisual이 한다.
public class ResourceNode : Interactable
{
    [SerializeField] private ResourceNodeData data;

    [Tooltip("사라지는 자원(돌무더기)이 빈 동안 끌 충돌체. 감지용 트리거도 함께 넣는다")]
    [SerializeField] private Collider2D[] collidersToDisableWhenGone;

    private int hitsLeft;
    private bool isAvailable = true;

    public event Action<ResourceNode> Hit;
    public event Action<ResourceNode> Depleted;
    public event Action<ResourceNode> Restored;
    // 저장에서 상태를 불러온 뒤. 다시 생기기 시간은 건드리지 않고 그림만 다시 그리게 Depleted와 나눈다
    public event Action<ResourceNode> StateLoaded;

    public ResourceNodeData Data => data;
    public override bool IsAvailable => isAvailable;
    public int HitsLeft => hitsLeft;

    // 프리팹 루트를 밑동에 두므로 거리 비교와 E 표시 기준점은 루트 위치다
    public Vector2 Position => transform.position;

    private void Awake()
    {
        hitsLeft = data.HitsRequired;
    }

    // 한 번 친다. 다 캤으면 얻은 개수, 아직 남았으면 0을 돌려준다.
    // 큰 나무를 치다 떠나도 남은 타격은 이 노드에 남아 돌아와서 이어 칠 수 있다.
    public int Strike()
    {
        if (!IsAvailable)
        {
            return 0;
        }

        hitsLeft--;
        Hit?.Invoke(this);

        if (hitsLeft > 0)
        {
            return 0;
        }

        isAvailable = false;
        if (data.VanishWhenDepleted)
        {
            SetCollidersEnabled(false);
        }
        Depleted?.Invoke(this);
        return data.RollDropAmount();
    }

    public void LoadState(int loadedHitsLeft, bool available)
    {
        isAvailable = available;
        hitsLeft = available ? Mathf.Clamp(loadedHitsLeft, 1, data.HitsRequired) : 0;
        SetCollidersEnabled(available || !data.VanishWhenDepleted);
        StateLoaded?.Invoke(this);
    }

    public void Restore()
    {
        if (IsAvailable)
        {
            return;
        }

        isAvailable = true;
        hitsLeft = data.HitsRequired;
        SetCollidersEnabled(true);
        Restored?.Invoke(this);
    }

    private void SetCollidersEnabled(bool enabled)
    {
        foreach (Collider2D col in collidersToDisableWhenGone)
        {
            col.enabled = enabled;
        }
    }
}
