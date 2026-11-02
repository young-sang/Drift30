using UnityEngine;

// 마실 수 있는 민물 샘 (GAME_SPEC 5-2). 무한히 마실 수 있고, 마시는 양은 SurvivalConfig에 있다.
// 연못 자체는 바다 타일맵이 막고 있으므로, 이 오브젝트는 감지용 트리거 영역만 가진다.
public class WaterSource : Interactable
{
    [Tooltip("연못을 덮는 트리거. 플레이어와 가장 가까운 가장자리를 잴 때 쓴다")]
    [SerializeField] private Collider2D area;

    // 가뭄(011)이 잠시 끌 수 있게 연다
    public bool IsFlowing { get; set; } = true;

    public override bool IsAvailable => IsFlowing;

    public override float DistanceTo(Vector2 point)
    {
        return Vector2.Distance(area.ClosestPoint(point), point);
    }

    // 연못이 3칸이라 가운데에 띄우면 화면 밖으로 밀려나기 쉬워, 플레이어 쪽 가장자리에 띄운다
    public override Vector2 GetPromptAnchor(Vector2 viewer)
    {
        return area.ClosestPoint(viewer);
    }
}
