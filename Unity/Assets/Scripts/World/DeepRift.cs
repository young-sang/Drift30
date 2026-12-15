using System;
using UnityEngine;

// 구조 표식 (세부 기획서 END-01 → SYS-04 구조선 엔딩). 막대에 천 조각을 묶은 깃발로, 곁에서 E로 배를 부른다.
// 열리는 날 새벽이 되면 시작 자리에서 가장 먼 해변 칸(바다와 맞닿은 땅)에 표식을 놓고 C# event로 알린다.
// 이름(DeepRift·Rift)은 END-01의 틈에서 고쳐 쓴 것이다. 장면·프리팹·에셋 참조를 그대로 쓰려고 바꾸지 않았다.
// 열렸는지는 날짜만으로 다시 계산하고 자리는 섬 시드(IslandBuilder.Layout)에서 다시 계산하므로 따로 저장하지 않는다.
// 이어하기·열린 뒤 시작이면 첫 DayStarted에서 혼잣말 없이 조용히 놓는다(그 새벽 말은 이미 들었으니까).
public class DeepRift : MonoBehaviour
{
    [SerializeField] private EndingConfig config;
    [SerializeField] private TimeManager timeManager;

    [Tooltip("섬 배치(시드로 다시 만들어짐)에서 자리를 계산한다")]
    [SerializeField] private IslandBuilder builder;

    [Tooltip("표식을 담을 부모")]
    [SerializeField] private Transform parent;

    private GameObject rift;
    private bool sawFirstDay;
    private Vector3 spanStart;
    private Vector3 spanEnd;

    // 열리는 새벽에만 (혼잣말 줄)
    public event Action<string> Opened;

    public bool IsOpen => rift != null;
    public EndingConfig Config => config;

    // 표식 한가운데 (땅 높이)
    public Vector3 Center => (spanStart + spanEnd) * 0.5f;
    public Vector3 PromptPoint => Center + Vector3.up * config.PromptHeight;

    private void OnEnable()
    {
        timeManager.DayStarted += HandleDayStarted;
    }

    private void OnDisable()
    {
        timeManager.DayStarted -= HandleDayStarted;
    }

    private void HandleDayStarted(int day)
    {
        bool first = !sawFirstDay;
        sawFirstDay = true;
        if (IsOpen || day < config.OpenDay)
        {
            return;
        }
        if (!Place())
        {
            return;
        }
        // 시작·이어하기로 이미 열린 날에 들어왔으면 말하지 않는다
        if (!first)
        {
            Opened?.Invoke(config.OpenLine);
        }
    }

    // 표식이 차지한 칸들의 가운데선(선분)까지 땅 위 거리. 폭이 1칸이면 한 점까지 거리와 같다
    public float DistanceTo(Vector3 point)
    {
        if (!IsOpen)
        {
            return float.MaxValue;
        }
        Vector2 p = new Vector2(point.x, point.z);
        Vector2 a = new Vector2(spanStart.x, spanStart.z);
        Vector2 b = new Vector2(spanEnd.x, spanEnd.z);
        Vector2 ab = b - a;
        float t = ab.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
        return Vector2.Distance(p, a + ab * t);
    }

    public bool InReach(Vector3 point)
    {
        return DistanceTo(point) <= config.Reach;
    }

    private bool Place()
    {
        if (builder == null || builder.Layout == null || config.RiftPrefab == null)
        {
            Debug.LogWarning("구조 표식을 놓을 수 없다: 생성 섬 배치나 표식 프리팹이 없다");
            return false;
        }
        Vector2Int cell;
        if (!FindSpot(builder.Layout, config.RiftWidth, config.ResourceGap, config.ClearSouth, out cell))
        {
            Debug.LogWarning("구조 표식을 놓을 땅을 찾지 못했다");
            return false;
        }
        int width = config.RiftWidth;
        // 칸 (x, z)의 가운데는 (x + 0.5, z + 0.5)
        spanStart = new Vector3(cell.x + 0.5f, 0f, cell.y + 0.5f);
        spanEnd = new Vector3(cell.x + width - 0.5f, 0f, cell.y + 0.5f);
        rift = Instantiate(config.RiftPrefab, Center, Quaternion.identity, parent);
        rift.name = config.RiftPrefab.name;
        return true;
    }

    // 가로로 width칸 붙은 땅 중 바다와 맞닿은(해변) 자리 가운데 시작 칸에서 가장 먼 것. 왼쪽 칸 좌표를 돌려준다.
    // 자원과 gap 이상 떨어지고 남쪽 clearSouth칸 안에 나무가 없는 해변이 없으면 → 조건 없이 가장 먼 해변 → 그래도 없으면 가장 먼 땅.
    // 같은 배치면 늘 같은 답이다
    public static bool FindSpot(IslandLayout layout, int width, float gap, float clearSouth, out Vector2Int best)
    {
        return FindSpot(layout, width, gap, clearSouth, true, true, out best)
            || FindSpot(layout, width, gap, clearSouth, false, true, out best)
            || FindSpot(layout, width, gap, clearSouth, false, false, out best);
    }

    private static bool FindSpot(IslandLayout layout, int width, float gap, float clearSouth, bool keepRules, bool coastOnly, out Vector2Int best)
    {
        best = default;
        float bestDistance = -1f;
        Vector2 start = layout.StartPosition;
        for (int z = 0; z < layout.Height; z++)
        {
            for (int x = 0; x + width - 1 < layout.Width; x++)
            {
                if (!AllLand(layout, x, z, width))
                {
                    continue;
                }
                Vector2 center = new Vector2(x + width * 0.5f, z + 0.5f);
                float distance = Vector2.Distance(center, start);
                if (distance <= bestDistance)
                {
                    continue;
                }
                if (coastOnly && !TouchesSea(layout, x, z, width))
                {
                    continue;
                }
                if (keepRules && (!FarFromResources(layout, x, z, width, gap) || TreeInFront(layout, x, z, width, clearSouth)))
                {
                    continue;
                }
                best = new Vector2Int(x, z);
                bestDistance = distance;
            }
        }
        return bestDistance >= 0f;
    }

    private static bool AllLand(IslandLayout layout, int x, int z, int width)
    {
        for (int i = 0; i < width; i++)
        {
            if (!layout.IsLand(x + i, z))
            {
                return false;
            }
        }
        return true;
    }

    // 차지한 칸 중 하나라도 위·아래·옆(4방향)이 바다(섬 밖 포함)면 해변이다. 배를 부르려면 바다 곁이어야 하니까
    private static bool TouchesSea(IslandLayout layout, int x, int z, int width)
    {
        for (int i = 0; i < width; i++)
        {
            int cx = x + i;
            if (!layout.IsLand(cx + 1, z) || !layout.IsLand(cx - 1, z) || !layout.IsLand(cx, z + 1) || !layout.IsLand(cx, z - 1))
            {
                return true;
            }
        }
        return false;
    }

    // 카메라는 남쪽에서 북쪽을 본다. 표식 폭(양옆 반 칸 더) 안에서 남쪽 clearSouth칸 안에 나무가 있으면 가린다
    private static bool TreeInFront(IslandLayout layout, int x, int z, int width, float clearSouth)
    {
        float rowZ = z + 0.5f;
        foreach (IslandLayout.Placement placement in layout.Placements)
        {
            if (placement.Kind != ResourceKind.Tree)
            {
                continue;
            }
            Vector2 p = placement.Position;
            bool inColumns = p.x >= x - 0.5f && p.x <= x + width + 0.5f;
            bool inFront = p.y < rowZ && p.y >= rowZ - clearSouth;
            if (inColumns && inFront)
            {
                return true;
            }
        }
        return false;
    }

    // 표식이 차지한 칸 가운데마다 자원과 gap 이상
    private static bool FarFromResources(IslandLayout layout, int x, int z, int width, float gap)
    {
        foreach (IslandLayout.Placement placement in layout.Placements)
        {
            for (int i = 0; i < width; i++)
            {
                Vector2 cellCenter = new Vector2(x + i + 0.5f, z + 0.5f);
                if (Vector2.Distance(cellCenter, placement.Position) < gap)
                {
                    return false;
                }
            }
        }
        return true;
    }
}
