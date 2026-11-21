using System.Collections.Generic;
using System.Text;
using UnityEngine;

// 만들어진 섬 한 장 (세부 기획서 MAP-01). 글자 지도·구역·시작 칸·자원 자리.
public class IslandLayout
{
    public struct Placement
    {
        public ResourceKind Kind;
        // 땅 위 위치 (X·Z, 칸 단위 = 유닛)
        public Vector2 Position;
    }

    public int Seed;
    public int Attempts;
    public int Width;
    public int Height;
    public IslandZone[,] Zones;
    public Vector2Int StartCell;
    public readonly List<Placement> Placements = new List<Placement>();

    public Vector2 StartPosition => new Vector2(StartCell.x + 0.5f, StartCell.y + 0.5f);

    public bool IsLand(int x, int z)
    {
        return x >= 0 && z >= 0 && x < Width && z < Height && Zones[x, z] != IslandZone.Sea;
    }

    public int CountOf(ResourceKind kind)
    {
        int count = 0;
        foreach (Placement placement in Placements)
        {
            if (placement.Kind == kind)
            {
                count++;
            }
        }
        return count;
    }

    // IslandMap 글자 지도로 바꾼다. 첫 줄이 북쪽(가장 큰 z). 해변 = y, 숲·초원 = g, 돌밭 = d, 바다 = ~
    public string ToRows()
    {
        var builder = new StringBuilder();
        for (int z = Height - 1; z >= 0; z--)
        {
            for (int x = 0; x < Width; x++)
            {
                builder.Append(ZoneKey(Zones[x, z]));
            }
            if (z > 0)
            {
                builder.Append('\n');
            }
        }
        return builder.ToString();
    }

    private static char ZoneKey(IslandZone zone)
    {
        switch (zone)
        {
            case IslandZone.Beach:
                return 'y';
            case IslandZone.Rocky:
                return 'd';
            case IslandZone.Grassland:
            case IslandZone.Forest:
                return 'g';
            default:
                return IslandMap.Sea;
        }
    }
}

// 시드로 섬을 만든다 (세부 기획서 MAP-01). 같은 시드와 설정이면 언제나 같은 섬이 나온다.
// 모양(잡음 + 가운데가 높은 값) → 하나로 잇기 → 구역 → 시작 칸 → 시작 재료 → 최소 보장 → 구역 밀도 순.
// 좁은 구역(돌밭 등)의 자리가 먼저 다른 자원에 막히지 않게, 최소 수를 먼저 자리 잡고 밀도로 채운다.
// 보장을 못 지키면 시드를 하나 올려 다시 만든다. 씬·Unity 오브젝트를 만지지 않는 순수 계산이라 측정하기 쉽다.
public static class IslandGenerator
{
    private static readonly Vector2Int[] Neighbours =
    {
        new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1)
    };

    public static IslandLayout Generate(IslandGenConfig config, int seed)
    {
        IslandLayout layout = null;
        for (int attempt = 0; attempt < config.MaxAttempts; attempt++)
        {
            layout = TryGenerate(config, seed + attempt);
            layout.Attempts = attempt + 1;
            if (MeetsGuarantees(config, layout))
            {
                return layout;
            }
        }
        // 끝까지 못 지켜도 마지막 섬으로 시작한다(빈 섬보다 낫다). 호출 쪽이 로그로 알린다
        return layout;
    }

    public static bool MeetsGuarantees(IslandGenConfig config, IslandLayout layout)
    {
        foreach (IslandGenConfig.Minimum minimum in config.Minimums)
        {
            if (layout.CountOf(minimum.Kind) < minimum.Count)
            {
                return false;
            }
        }
        return CountNear(layout, ResourceKind.Twig, config.StartRadius) >= config.StartTwigs
            && CountNear(layout, ResourceKind.Pebble, config.StartRadius) >= config.StartPebbles;
    }

    private static int CountNear(IslandLayout layout, ResourceKind kind, float radius)
    {
        int count = 0;
        foreach (IslandLayout.Placement placement in layout.Placements)
        {
            if (placement.Kind == kind && Vector2.Distance(placement.Position, layout.StartPosition) <= radius)
            {
                count++;
            }
        }
        return count;
    }

    private static IslandLayout TryGenerate(IslandGenConfig config, int seed)
    {
        var random = new System.Random(seed);
        int width = config.Width;
        int height = config.Height;
        var layout = new IslandLayout { Seed = seed, Width = width, Height = height };

        bool[,] land = MakeShape(config, random, width, height);
        KeepLargestIsland(land, width, height);
        FillLakes(land, width, height);
        layout.Zones = MakeZones(config, random, land, width, height);
        layout.StartCell = FindStart(layout);
        PlaceStartItems(config, random, layout);
        PlaceMinimums(config, random, layout);
        PlaceByDensity(config, random, layout);
        return layout;
    }

    // 가운데가 높고 가장자리로 갈수록 낮은 값에 잡음을 섞어, 기준을 넘는 칸을 땅으로 한다
    private static bool[,] MakeShape(IslandGenConfig config, System.Random random, int width, int height)
    {
        float offsetX = (float)random.NextDouble() * 1000f;
        float offsetZ = (float)random.NextDouble() * 1000f;
        int margin = config.SeaMargin;
        float halfW = width * 0.5f - margin;
        float halfH = height * 0.5f - margin;
        var land = new bool[width, height];
        for (int x = margin; x < width - margin; x++)
        {
            for (int z = margin; z < height - margin; z++)
            {
                float dx = (x + 0.5f - width * 0.5f) / halfW;
                float dz = (z + 0.5f - height * 0.5f) / halfH;
                float falloff = 1f - Mathf.Sqrt(dx * dx + dz * dz);
                float noise = Mathf.PerlinNoise(offsetX + x * config.ShapeNoiseScale, offsetZ + z * config.ShapeNoiseScale);
                float value = falloff + (noise - 0.5f) * config.ShapeNoiseWeight * 2f;
                land[x, z] = value > config.LandThreshold;
            }
        }
        return land;
    }

    // 떨어진 작은 섬은 지워 하나로 이어진 섬만 남긴다
    private static void KeepLargestIsland(bool[,] land, int width, int height)
    {
        var label = new int[width, height];
        int best = 0;
        int bestSize = 0;
        int next = 0;
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                if (!land[x, z] || label[x, z] != 0)
                {
                    continue;
                }
                next++;
                int size = Flood(land, label, x, z, next, true, width, height);
                if (size > bestSize)
                {
                    bestSize = size;
                    best = next;
                }
            }
        }
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                land[x, z] = land[x, z] && label[x, z] == best;
            }
        }
    }

    // 바깥 바다와 이어지지 않은 물(호수)은 땅으로 메운다
    private static void FillLakes(bool[,] land, int width, int height)
    {
        var label = new int[width, height];
        Flood(land, label, 0, 0, 1, false, width, height);
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                if (!land[x, z] && label[x, z] != 1)
                {
                    land[x, z] = true;
                }
            }
        }
    }

    private static int Flood(bool[,] land, int[,] label, int sx, int sz, int id, bool value, int width, int height)
    {
        var queue = new Queue<Vector2Int>();
        queue.Enqueue(new Vector2Int(sx, sz));
        label[sx, sz] = id;
        int size = 0;
        while (queue.Count > 0)
        {
            Vector2Int cell = queue.Dequeue();
            size++;
            foreach (Vector2Int step in Neighbours)
            {
                int nx = cell.x + step.x;
                int nz = cell.y + step.y;
                if (nx < 0 || nz < 0 || nx >= width || nz >= height || label[nx, nz] != 0 || land[nx, nz] != value)
                {
                    continue;
                }
                label[nx, nz] = id;
                queue.Enqueue(new Vector2Int(nx, nz));
            }
        }
        return size;
    }

    // 바다에서 해변 폭 안쪽은 해변, 그 안은 구역 잡음으로 숲·초원·돌밭
    private static IslandZone[,] MakeZones(IslandGenConfig config, System.Random random, bool[,] land, int width, int height)
    {
        float offsetX = (float)random.NextDouble() * 1000f;
        float offsetZ = (float)random.NextDouble() * 1000f;
        var zones = new IslandZone[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                if (!land[x, z])
                {
                    zones[x, z] = IslandZone.Sea;
                    continue;
                }
                if (NearSea(land, x, z, config.BeachWidth, width, height))
                {
                    zones[x, z] = IslandZone.Beach;
                    continue;
                }
                float noise = Mathf.PerlinNoise(offsetX + x * config.ZoneNoiseScale, offsetZ + z * config.ZoneNoiseScale);
                zones[x, z] = noise < config.ForestBelow ? IslandZone.Forest
                    : noise > config.RockyAbove ? IslandZone.Rocky
                    : IslandZone.Grassland;
            }
        }
        return zones;
    }

    private static bool NearSea(bool[,] land, int x, int z, int range, int width, int height)
    {
        for (int dx = -range; dx <= range; dx++)
        {
            for (int dz = -range; dz <= range; dz++)
            {
                int nx = x + dx;
                int nz = z + dz;
                if (nx < 0 || nz < 0 || nx >= width || nz >= height || !land[nx, nz])
                {
                    return true;
                }
            }
        }
        return false;
    }

    // 남쪽(작은 z) 해변 중 가운데에 가까운 칸. 둘레 3×3이 모두 땅인 곳(바다 끝에 서지 않고 시작 재료 둘 땅이 있게)
    private static Vector2Int FindStart(IslandLayout layout)
    {
        Vector2Int best = new Vector2Int(layout.Width / 2, layout.Height / 2);
        float bestScore = float.MaxValue;
        for (int x = 0; x < layout.Width; x++)
        {
            for (int z = 0; z < layout.Height; z++)
            {
                if (layout.Zones[x, z] != IslandZone.Beach || !AllLandAround(layout, x, z))
                {
                    continue;
                }
                float score = z * 4f + Mathf.Abs(x + 0.5f - layout.Width * 0.5f);
                if (score < bestScore)
                {
                    bestScore = score;
                    best = new Vector2Int(x, z);
                }
            }
        }
        return best;
    }

    private static bool AllLandAround(IslandLayout layout, int x, int z)
    {
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dz = -1; dz <= 1; dz++)
            {
                if (!layout.IsLand(x + dx, z + dz))
                {
                    return false;
                }
            }
        }
        return true;
    }

    private static void PlaceStartItems(IslandGenConfig config, System.Random random, IslandLayout layout)
    {
        List<Vector2Int> cells = CellsWhere(layout, cell =>
            Vector2.Distance(Center(cell), layout.StartPosition) <= config.StartRadius - 0.5f);
        Shuffle(cells, random);
        PlaceSome(config, random, layout, cells, ResourceKind.Twig, config.StartTwigs);
        PlaceSome(config, random, layout, cells, ResourceKind.Pebble, config.StartPebbles);
    }

    // 구역마다 밀도만큼 칸을 골라 비율대로 자원을 뽑는다
    private static void PlaceByDensity(IslandGenConfig config, System.Random random, IslandLayout layout)
    {
        foreach (IslandGenConfig.ZoneRule rule in config.ZoneRules)
        {
            List<Vector2Int> cells = CellsWhere(layout, cell => layout.Zones[cell.x, cell.y] == rule.Zone);
            Shuffle(cells, random);
            int target = Mathf.RoundToInt(cells.Count * rule.Density);
            // 최소 보장으로 이 구역에 먼저 놓인 것도 밀도에 센다(보장이 양을 부풀리지 않게)
            int placed = 0;
            foreach (IslandLayout.Placement existing in layout.Placements)
            {
                Vector2Int cell = new Vector2Int(Mathf.FloorToInt(existing.Position.x), Mathf.FloorToInt(existing.Position.y));
                if (layout.Zones[cell.x, cell.y] == rule.Zone)
                {
                    placed++;
                }
            }
            foreach (Vector2Int cell in cells)
            {
                if (placed >= target)
                {
                    break;
                }
                if (!PickKind(config, random, rule, out ResourceKind kind))
                {
                    break;
                }
                // 배율이 1보다 작으면 그만큼 건너뛰어 양을 줄인다(1보다 크면 아래 최소 보장처럼 더하지 않고 비율로만 늘림)
                float multiplier = config.MultiplierOf(kind);
                if (multiplier < 1f && random.NextDouble() > multiplier)
                {
                    placed++;
                    continue;
                }
                if (TryPlace(config, random, layout, cell, kind))
                {
                    placed++;
                }
            }
        }
    }

    // 최소 수에 못 미친 자원은 그 자원이 나오는 구역(없으면 해변 아닌 땅)에 더 놓는다
    private static void PlaceMinimums(IslandGenConfig config, System.Random random, IslandLayout layout)
    {
        foreach (IslandGenConfig.Minimum minimum in config.Minimums)
        {
            int missing = minimum.Count - layout.CountOf(minimum.Kind);
            if (missing <= 0)
            {
                continue;
            }
            List<Vector2Int> cells = CellsWhere(layout, cell => ZoneAllows(config, layout.Zones[cell.x, cell.y], minimum.Kind));
            if (cells.Count == 0)
            {
                cells = CellsWhere(layout, cell => layout.Zones[cell.x, cell.y] != IslandZone.Beach);
            }
            Shuffle(cells, random);
            PlaceSome(config, random, layout, cells, minimum.Kind, missing);
        }
    }

    private static bool ZoneAllows(IslandGenConfig config, IslandZone zone, ResourceKind kind)
    {
        foreach (IslandGenConfig.ZoneRule rule in config.ZoneRules)
        {
            if (rule.Zone != zone || rule.Entries == null)
            {
                continue;
            }
            foreach (IslandGenConfig.Entry entry in rule.Entries)
            {
                if (entry.Kind == kind && entry.Weight > 0f)
                {
                    return true;
                }
            }
        }
        return false;
    }

    private static void PlaceSome(IslandGenConfig config, System.Random random, IslandLayout layout,
        List<Vector2Int> cells, ResourceKind kind, int count)
    {
        int placed = 0;
        foreach (Vector2Int cell in cells)
        {
            if (placed >= count)
            {
                return;
            }
            if (TryPlace(config, random, layout, cell, kind))
            {
                placed++;
            }
        }
    }

    // 시작 자리와 다른 자원에서 간격만큼 떨어진 칸에만 놓는다. 시작 재료는 시작 자리 바로 옆도 괜찮다
    private static bool TryPlace(IslandGenConfig config, System.Random random, IslandLayout layout, Vector2Int cell, ResourceKind kind)
    {
        float jitter = config.Jitter;
        Vector2 position = Center(cell) + new Vector2(
            ((float)random.NextDouble() * 2f - 1f) * jitter,
            ((float)random.NextDouble() * 2f - 1f) * jitter);
        bool startItem = kind == ResourceKind.Twig || kind == ResourceKind.Pebble;
        if (!startItem && Vector2.Distance(position, layout.StartPosition) < config.Spacing)
        {
            return false;
        }
        if (startItem && Vector2.Distance(position, layout.StartPosition) < 0.8f)
        {
            return false;
        }
        // 작은 땅 아이템끼리는 좁게 놓아도 겹쳐 보이지 않으므로 간격을 줄인다
        foreach (IslandLayout.Placement other in layout.Placements)
        {
            bool bothSmall = startItem && (other.Kind == ResourceKind.Twig || other.Kind == ResourceKind.Pebble);
            if (Vector2.Distance(other.Position, position) < (bothSmall ? Mathf.Min(1f, config.Spacing) : config.Spacing))
            {
                return false;
            }
        }
        layout.Placements.Add(new IslandLayout.Placement { Kind = kind, Position = position });
        return true;
    }

    private static bool PickKind(IslandGenConfig config, System.Random random, IslandGenConfig.ZoneRule rule, out ResourceKind kind)
    {
        kind = default;
        if (rule.Entries == null || rule.Entries.Length == 0)
        {
            return false;
        }
        float total = 0f;
        foreach (IslandGenConfig.Entry entry in rule.Entries)
        {
            total += Mathf.Max(0f, entry.Weight);
        }
        if (total <= 0f)
        {
            return false;
        }
        double roll = random.NextDouble() * total;
        foreach (IslandGenConfig.Entry entry in rule.Entries)
        {
            roll -= Mathf.Max(0f, entry.Weight);
            if (roll <= 0)
            {
                kind = entry.Kind;
                return true;
            }
        }
        kind = rule.Entries[rule.Entries.Length - 1].Kind;
        return true;
    }

    private static List<Vector2Int> CellsWhere(IslandLayout layout, System.Predicate<Vector2Int> match)
    {
        var cells = new List<Vector2Int>();
        for (int x = 0; x < layout.Width; x++)
        {
            for (int z = 0; z < layout.Height; z++)
            {
                var cell = new Vector2Int(x, z);
                if (layout.Zones[x, z] != IslandZone.Sea && match(cell))
                {
                    cells.Add(cell);
                }
            }
        }
        return cells;
    }

    private static void Shuffle(List<Vector2Int> cells, System.Random random)
    {
        for (int i = cells.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            Vector2Int temp = cells[i];
            cells[i] = cells[j];
            cells[j] = temp;
        }
    }

    private static Vector2 Center(Vector2Int cell)
    {
        return new Vector2(cell.x + 0.5f, cell.y + 0.5f);
    }
}
