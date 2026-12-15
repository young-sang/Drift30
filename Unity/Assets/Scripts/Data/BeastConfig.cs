using UnityEngine;

// 사흘마다 찾아오는 들개 수치·문구·그림 (세부 기획서 THR-01).
// 난이도는 이 에셋을 바꿔 끼우거나 배율 값으로 바꾼다 (CLAUDE.md 확장 대비 원칙).
[CreateAssetMenu(fileName = "BeastConfig", menuName = "Drift30/Beast Config")]
public class BeastConfig : ScriptableObject
{
    [Header("오는 때 (THR-01 3·4장)")]
    [Tooltip("며칠마다 오는지. 이 수로 나누어떨어지는 날 밤에 온다. THR-01: 3 (3·6·9일째)")]
    [SerializeField] private int visitEveryDays = 3;

    [Tooltip("한꺼번에 살아 있을 수 있는 최대 수. 넘으면 방문 날이어도 더 오지 않는다. THR-01: 4")]
    [SerializeField] private int maxAlive = 4;

    [Tooltip("나타나는 곳이 플레이어에게서 이 거리(칸)보다 멀어야 한다. 밤이 깜깜해 옆에 갑자기 나타나지 않게. THR-01: 10")]
    [SerializeField] private float spawnMinDistance = 10f;

    [Header("쫓기·물기")]
    [Tooltip("플레이어 걷기 속도를 읽어 와 비율을 곱한다")]
    [SerializeField] private PlayerMovementConfig playerMovement;

    [Tooltip("플레이어 속도에 대한 비율. 달아날 수는 있지만 계속 쫓기게. THR-01: 0.8")]
    [SerializeField] private float speedRatio = 0.8f;

    [Tooltip("이 거리(칸, 땅 위 중심 사이) 안이면 문다. THR-01: 1")]
    [SerializeField] private float biteRange = 1f;

    [Tooltip("한 번 물 때 깎는 체력. THR-01: 15")]
    [SerializeField] private float biteDamage = 15f;

    [Tooltip("무는 간격 (초). 닿자마자 한 번, 그 뒤 이 간격마다. THR-01: 2")]
    [SerializeField] private float biteInterval = 2f;

    [Tooltip("물기 피해 배율 (난이도용, 기본 1)")]
    [SerializeField] private float damageMultiplier = 1f;

    [Tooltip("켜진 모닥불 둘레 몇 칸 안으로 못 들어오는지. 겨울 보호 반경을 그대로 다시 쓴다 (THR-01 4장)")]
    [SerializeField] private WinterConfig winterConfig;

    [Header("싸움")]
    [Tooltip("돌창으로 몇 번 맞히면 죽는지. THR-01 Q3: 3")]
    [SerializeField] private int hitsToKill = 3;

    [Header("죽었을 때 떨어지는 것 (THR-01 Q5)")]
    [SerializeField] private ItemData meatItem;
    [SerializeField] private ItemData hideItem;

    [Header("그림")]
    [SerializeField] private GameObject prefab;

    [Tooltip("걷기 프레임 (오른쪽을 본 그림, 왼쪽은 뒤집는다)")]
    [SerializeField] private Sprite[] walkFrames = new Sprite[0];

    [Tooltip("물기 프레임 (오른쪽을 본 그림)")]
    [SerializeField] private Sprite[] biteFrames = new Sprite[0];

    [Tooltip("걷기 프레임 넘김 빠르기 (초당 장 수)")]
    [SerializeField] private float walkFramesPerSecond = 8f;

    [Tooltip("물기 프레임 넘김 빠르기 (초당 장 수)")]
    [SerializeField] private float biteFramesPerSecond = 6f;

    [Tooltip("그림 가로 폭 (칸). 그림 해상도와 상관없이 이 폭으로 맞춘다")]
    [SerializeField] private float widthInCells = 1.3f;

    [Header("문구")]
    [Tooltip("방문 날 해질녘 혼잣말 (징조)")]
    [SerializeField] private string growlLine = "…어디선가 으르렁거리는 소리가 나.";

    [Tooltip("물렸을 때 짧은 반응")]
    [SerializeField] private string bitLine = "앗!";

    [Tooltip("들개가 살아 있는데 은신처에서 자려 할 때 (THR-01 Q4)")]
    [SerializeField] private string sleepBlockedLine = "밖에 뭔가 있어. 잘 수 없어.";

    public int VisitEveryDays => visitEveryDays;
    public int MaxAlive => maxAlive;
    public float SpawnMinDistance => spawnMinDistance;
    public float MoveSpeed => (playerMovement != null ? playerMovement.MoveSpeed : 4f) * speedRatio;
    public float BiteRange => biteRange;
    public float BiteDamage => biteDamage * damageMultiplier;
    public float BiteInterval => biteInterval;
    public float CampfireBlockRadius => winterConfig != null ? winterConfig.ProtectionRadius : 3f;
    public int HitsToKill => hitsToKill;
    public ItemData MeatItem => meatItem;
    public ItemData HideItem => hideItem;
    public GameObject Prefab => prefab;
    public Sprite[] WalkFrames => walkFrames;
    public Sprite[] BiteFrames => biteFrames;
    public float WalkFramesPerSecond => walkFramesPerSecond;
    public float BiteFramesPerSecond => biteFramesPerSecond;
    public float WidthInCells => widthInCells;
    public string GrowlLine => growlLine;
    public string BitLine => bitLine;
    public string SleepBlockedLine => sleepBlockedLine;

    // 이 날 밤이 방문 날인지 (3·6·9…일째)
    public bool IsVisitDay(int day) => visitEveryDays > 0 && day > 0 && day % visitEveryDays == 0;

    private void OnValidate()
    {
        visitEveryDays = Mathf.Max(1, visitEveryDays);
        maxAlive = Mathf.Max(1, maxAlive);
        spawnMinDistance = Mathf.Max(0f, spawnMinDistance);
        speedRatio = Mathf.Max(0f, speedRatio);
        biteRange = Mathf.Max(0.1f, biteRange);
        biteDamage = Mathf.Max(0f, biteDamage);
        biteInterval = Mathf.Max(0.1f, biteInterval);
        damageMultiplier = Mathf.Max(0f, damageMultiplier);
        hitsToKill = Mathf.Max(1, hitsToKill);
        walkFramesPerSecond = Mathf.Max(0.1f, walkFramesPerSecond);
        biteFramesPerSecond = Mathf.Max(0.1f, biteFramesPerSecond);
        widthInCells = Mathf.Max(0.1f, widthInCells);
    }
}
