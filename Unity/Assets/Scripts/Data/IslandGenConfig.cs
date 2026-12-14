using System;
using UnityEngine;

// 섬에 놓는 자원 종류 (세부 기획서 MAP-01)
public enum ResourceKind
{
    Tree,
    StonePile,
    BerryBush,
    TwigBush,
    Hay,
    Twig,
    Pebble,
    // NOM-02 섬유풀. 저장된 에셋은 enum을 숫자로 적으므로 새 종류는 맨 끝에만 더한다
    FiberGrass
}

// 섬의 구역 (세부 기획서 MAP-01)
public enum IslandZone
{
    Sea,
    Beach,
    Grassland,
    Forest,
    Rocky
}

// 섬 생성 수치 (세부 기획서 MAP-01). 크기·잡음·구역 기준·구역별 밀도와 비율·최소 보장·간격·배율.
// 섬을 키우거나 자원 양을 바꿀 때는 이 에셋만 바꾼다. 자원별 배율은 나중 난이도·월드 설정용 확장 지점이다.
[CreateAssetMenu(fileName = "IslandGenConfig", menuName = "Drift30/Island Gen Config")]
public class IslandGenConfig : ScriptableObject
{
    [Serializable]
    public struct Entry
    {
        public ResourceKind Kind;
        [Tooltip("구역 안에서 이 자원이 뽑힐 비율 (상대값)")]
        public float Weight;
    }

    [Serializable]
    public struct ZoneRule
    {
        public IslandZone Zone;
        [Tooltip("구역 칸 중 자원이 놓이는 비율 (0~1)")]
        public float Density;
        public Entry[] Entries;
    }

    [Serializable]
    public struct Minimum
    {
        public ResourceKind Kind;
        public int Count;
    }

    [Serializable]
    public struct KindSource
    {
        public ResourceKind Kind;
        [Tooltip("놓을 프리팹 (나무·돌무더기·덤불·건초)")]
        public GameObject Prefab;
        [Tooltip("땅에 떨어진 아이템으로 놓을 때 (나뭇가지·조약돌). 프리팹이 없을 때만 쓴다")]
        public ItemData Item;
        [Tooltip("자원 양 배율. 기본 1")]
        public float Multiplier;
    }

    [Header("크기 (칸)")]
    [SerializeField] private int width = 32;
    [SerializeField] private int height = 24;
    [Tooltip("섬 둘레에 항상 두는 바다 폭")]
    [SerializeField] private int seaMargin = 2;

    [Header("섬 모양")]
    [Tooltip("모양 잡음 크기. 작을수록 해안선이 완만하다")]
    [SerializeField] private float shapeNoiseScale = 0.15f;
    [Tooltip("잡음이 모양에 끼치는 정도")]
    [SerializeField] private float shapeNoiseWeight = 0.45f;
    [Tooltip("높이(가운데 1 → 가장자리 0, 잡음 더함)가 이 값을 넘으면 땅. 낮을수록 섬이 꽉 찬다")]
    [SerializeField] private float landThreshold = 0f;

    [Header("구역")]
    [Tooltip("바다에서 이 칸 수 안쪽은 해변")]
    [SerializeField] private int beachWidth = 2;
    [SerializeField] private float zoneNoiseScale = 0.12f;
    [Tooltip("구역 잡음이 이 값보다 작으면 숲")]
    [SerializeField] private float forestBelow = 0.42f;
    [Tooltip("구역 잡음이 이 값보다 크면 돌밭")]
    [SerializeField] private float rockyAbove = 0.58f;

    [Header("자원")]
    [SerializeField] private ZoneRule[] zoneRules = new ZoneRule[0];
    [SerializeField] private Minimum[] minimums = new Minimum[0];
    [SerializeField] private KindSource[] sources = new KindSource[0];
    [Tooltip("자원끼리·시작 자리와 띄우는 거리 (칸)")]
    [SerializeField] private float spacing = 1.5f;
    [Tooltip("칸 가운데에서 흔드는 거리 (칸). 줄 맞춰 보이지 않게")]
    [SerializeField] private float jitter = 0.2f;

    [Header("시작")]
    [Tooltip("시작 자리에서 이 거리 안에 시작 재료를 둔다 (칸)")]
    [SerializeField] private float startRadius = 4f;
    [SerializeField] private int startTwigs = 4;
    [SerializeField] private int startPebbles = 3;

    [Header("시드")]
    [Tooltip("0이면 매번 새 시드. 0이 아니면 이 시드로 고정 (테스트용)")]
    [SerializeField] private int fixedSeed;
    [Tooltip("보장을 못 지키면 시드를 바꿔 다시 만드는 최대 횟수")]
    [SerializeField] private int maxAttempts = 20;

    public int Width => width;
    public int Height => height;
    public int SeaMargin => seaMargin;
    public float ShapeNoiseScale => shapeNoiseScale;
    public float ShapeNoiseWeight => shapeNoiseWeight;
    public float LandThreshold => landThreshold;
    public int BeachWidth => beachWidth;
    public float ZoneNoiseScale => zoneNoiseScale;
    public float ForestBelow => forestBelow;
    public float RockyAbove => rockyAbove;
    public ZoneRule[] ZoneRules => zoneRules;
    public Minimum[] Minimums => minimums;
    public KindSource[] Sources => sources;
    public float Spacing => spacing;
    public float Jitter => jitter;
    public float StartRadius => startRadius;
    public int StartTwigs => startTwigs;
    public int StartPebbles => startPebbles;
    public int FixedSeed => fixedSeed;
    public int MaxAttempts => maxAttempts;

    public float MultiplierOf(ResourceKind kind)
    {
        foreach (KindSource source in sources)
        {
            if (source.Kind == kind)
            {
                return source.Multiplier;
            }
        }
        return 1f;
    }

    public KindSource SourceOf(ResourceKind kind)
    {
        foreach (KindSource source in sources)
        {
            if (source.Kind == kind)
            {
                return source;
            }
        }
        return default;
    }

    private void OnValidate()
    {
        width = Mathf.Max(8, width);
        height = Mathf.Max(8, height);
        seaMargin = Mathf.Clamp(seaMargin, 1, Mathf.Min(width, height) / 4);
        beachWidth = Mathf.Max(0, beachWidth);
        spacing = Mathf.Max(0.5f, spacing);
        jitter = Mathf.Clamp(jitter, 0f, 0.45f);
        startRadius = Mathf.Max(1f, startRadius);
        maxAttempts = Mathf.Max(1, maxAttempts);
    }
}
