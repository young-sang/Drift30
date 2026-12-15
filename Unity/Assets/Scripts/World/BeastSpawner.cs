using System;
using System.Collections.Generic;
using UnityEngine;

// 사흘마다 들개를 부른다 (세부 기획서 THR-01).
// 방문 날 해질녘에 징조(으르렁 혼잣말)를 알리고, 밤이 시작될 때 플레이어에게서 먼 섬 가장자리에 한 마리를 내놓는다.
// 들개는 떠나지 않으므로 살아 있는 채 다음 방문 날이 오면 한 마리가 더 온다(최대 수까지).
// 죽으면 그 자리에 고기·가죽을 떨군다. 화면·혼잣말·잠 막기는 이 스크립트의 event와 AliveCount만 본다.
public class BeastSpawner : MonoBehaviour
{
    [SerializeField] private BeastConfig config;
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private IslandBuilder builder;
    [SerializeField] private Transform player;
    [SerializeField] private SurvivalStats stats;

    [Tooltip("들개를 담을 부모")]
    [SerializeField] private Transform beastParent;

    [Header("죽었을 때 떨군 고기·가죽")]
    [SerializeField] private Transform groundItemParent;
    [SerializeField] private CameraConfig cameraConfig;
    [SerializeField] private Material itemMaterial;

    private readonly List<Beast> alive = new List<Beast>();

    // 방문 날 해질녘 징조 혼잣말
    public event Action<string> Growled;

    public event Action<Beast> Spawned;

    // 들개가 물었을 때. 인자는 깎은 체력
    public event Action<float> Bitten;

    public event Action<Beast> Killed;

    public int AliveCount => alive.Count;
    public bool AnyAlive => alive.Count > 0;
    public IReadOnlyList<Beast> Alive => alive;
    public BeastConfig Config => config;

    private void OnEnable()
    {
        timeManager.DuskStarted += HandleDusk;
        timeManager.NightStarted += HandleNight;
    }

    private void OnDisable()
    {
        timeManager.DuskStarted -= HandleDusk;
        timeManager.NightStarted -= HandleNight;
    }

    private void HandleDusk()
    {
        if (config.IsVisitDay(timeManager.Day) && alive.Count < config.MaxAlive && !stats.IsDead)
        {
            Growled?.Invoke(config.GrowlLine);
        }
    }

    private void HandleNight()
    {
        if (config.IsVisitDay(timeManager.Day) && !stats.IsDead)
        {
            Spawn();
        }
    }

    // 저장에서 되살린다 (THR-01 저장). 위치는 저장하지 않으므로 새로 먼 곳에 나타난다
    public void Restore(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Spawn();
        }
    }

    // 한 마리를 내놓는다. 최대 수면 내놓지 않고 null
    public Beast Spawn()
    {
        if (alive.Count >= config.MaxAlive || config.Prefab == null)
        {
            return null;
        }
        Vector3 position = PickSpawnPosition();
        GameObject spawned = Instantiate(config.Prefab, position, Quaternion.identity, beastParent);
        spawned.name = config.Prefab.name;
        Beast beast = spawned.GetComponent<Beast>();
        beast.Init(config, player, stats, builder != null ? builder.Layout : null);
        beast.Bit += HandleBit;
        beast.Died += HandleDied;
        alive.Add(beast);
        Spawned?.Invoke(beast);
        return beast;
    }

    private void HandleBit(Beast beast, float amount)
    {
        Bitten?.Invoke(amount);
    }

    private void HandleDied(Beast beast)
    {
        beast.Bit -= HandleBit;
        beast.Died -= HandleDied;
        alive.Remove(beast);
        Vector3 ground = beast.transform.position;
        ground.y = 0f;
        // 두 아이템이 한자리에 겹치지 않게 조금 벌려 놓는다
        if (config.MeatItem != null)
        {
            WorldItem.Spawn(config.MeatItem, ground + new Vector3(-0.2f, 0f, 0f), cameraConfig, itemMaterial, groundItemParent);
        }
        if (config.HideItem != null)
        {
            WorldItem.Spawn(config.HideItem, ground + new Vector3(0.2f, 0f, 0f), cameraConfig, itemMaterial, groundItemParent);
        }
        Killed?.Invoke(beast);
    }

    // 섬 가장자리(바다와 맞닿은 땅) 중 플레이어에게서 정해진 거리보다 먼 곳을 고른다.
    // 그런 곳이 없으면(작은 섬) 가장 먼 가장자리를 쓴다
    private Vector3 PickSpawnPosition()
    {
        Vector3 from = player.position;
        IslandLayout layout = builder != null ? builder.Layout : null;
        if (layout == null)
        {
            // 시험 섬: 지도가 없으니 정해진 거리만큼 떨어진 아무 방향
            Vector2 dir = UnityEngine.Random.insideUnitCircle.normalized;
            return new Vector3(from.x + dir.x * (config.SpawnMinDistance + 1f), 0f, from.z + dir.y * (config.SpawnMinDistance + 1f));
        }
        var far = new List<Vector3>();
        Vector3 farthest = from;
        float farthestDistance = -1f;
        float minSqr = config.SpawnMinDistance * config.SpawnMinDistance;
        for (int x = 0; x < layout.Width; x++)
        {
            for (int z = 0; z < layout.Height; z++)
            {
                if (!layout.IsLand(x, z) || !IsCoast(layout, x, z))
                {
                    continue;
                }
                Vector3 cell = new Vector3(x + 0.5f, 0f, z + 0.5f);
                float dx = cell.x - from.x;
                float dz = cell.z - from.z;
                float sqr = dx * dx + dz * dz;
                if (sqr > minSqr)
                {
                    far.Add(cell);
                }
                if (sqr > farthestDistance)
                {
                    farthestDistance = sqr;
                    farthest = cell;
                }
            }
        }
        return far.Count > 0 ? far[UnityEngine.Random.Range(0, far.Count)] : farthest;
    }

    private static bool IsCoast(IslandLayout layout, int x, int z)
    {
        return !layout.IsLand(x + 1, z) || !layout.IsLand(x - 1, z) || !layout.IsLand(x, z + 1) || !layout.IsLand(x, z - 1);
    }
}
