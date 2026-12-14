using UnityEngine;

// 깊은 곳(틈)과 엔딩의 수치·문구 (세부 기획서 END-01).
// 열리는 날·자리 조건·확인 창·엔딩 글을 한곳에 둔다. 엔딩을 늘리거나 조건을 바꿀 때 이 에셋만 고치면 되게 하려는 것이다.
[CreateAssetMenu(fileName = "EndingConfig", menuName = "Drift30/Ending Config")]
public class EndingConfig : ScriptableObject
{
    [Header("열림")]
    [Tooltip("틈이 열리는 날 (이 날 새벽). 9 = 첫 겨울이 지나간 날")]
    [SerializeField] private int openDay = 9;

    [Tooltip("열리는 새벽 혼잣말")]
    [SerializeField] private string openLine = "…어디선가 숨소리가 들려. 땅 깊은 곳에서.";

    [Header("자리")]
    [Tooltip("틈이 놓일 프리팹 (루트 원점 = 두 칸의 가운데, 바닥)")]
    [SerializeField] private GameObject riftPrefab;

    [Tooltip("틈 폭 (칸). 가로로 붙은 땅 칸을 이만큼 차지한다")]
    [SerializeField] private int riftWidth = 2;

    [Tooltip("틈이 차지한 칸 가운데에서 다른 자원까지 떨어져야 할 거리 (칸)")]
    [SerializeField] private float resourceGap = 1.5f;

    [Tooltip("틈 남쪽(카메라 쪽) 이 칸 수 안에 나무가 없는 자리만 고른다. 키 큰 나무에 가려 안 보이지 않게 (CRF-03)")]
    [SerializeField] private float clearSouth = 3f;

    [Header("E")]
    [Tooltip("틈 칸 가운데선에서 이 거리 안이면 E로 재울 수 있다 (유닛). 제작대 손 거리와 같게")]
    [SerializeField] private float reach = 2f;

    [Tooltip("[E] 안내가 뜨는 높이 (유닛)")]
    [SerializeField] private float promptHeight = 1f;

    [Tooltip("[E] 오른쪽 동작 글자")]
    [SerializeField] private string promptAction = "재우기";

    [Header("확인 창")]
    [SerializeField] private string confirmText = "생물을 재운다? 돌아올 수 없다.";
    [SerializeField] private string confirmYes = "재운다";
    [SerializeField] private string confirmNo = "그만둔다";

    [Header("엔딩")]
    [Tooltip("차례로 나타나는 글. 마지막 줄 다음에 날짜 줄이 온다")]
    [SerializeField] private string[] endingLines =
    {
        "깊은 숨이 한 번, 길게 이어졌다.",
        "발밑의 땅이 걸음을 멈췄다.",
        "나는 생물의 등에서 내려왔다.",
    };

    [Tooltip("마지막 줄. {0} = 날짜")]
    [SerializeField] private string leftFormat = "{0}일 만에 생물을 떠났다";

    [SerializeField] private string toTitleText = "제목으로";

    [Tooltip("화면이 어두워진 뒤 첫 줄까지 (초, 멈춘 시간과 무관한 실제 초)")]
    [SerializeField] private float firstLineDelay = 1f;

    [Tooltip("줄과 줄 사이 (실제 초)")]
    [SerializeField] private float lineInterval = 1.8f;

    [Tooltip("한 줄이 나타나는 데 걸리는 시간 (실제 초)")]
    [SerializeField] private float lineFade = 0.8f;

    public int OpenDay => openDay;
    public string OpenLine => openLine;
    public GameObject RiftPrefab => riftPrefab;
    public int RiftWidth => riftWidth;
    public float ResourceGap => resourceGap;
    public float ClearSouth => clearSouth;
    public float Reach => reach;
    public float PromptHeight => promptHeight;
    public string PromptAction => promptAction;
    public string ConfirmText => confirmText;
    public string ConfirmYes => confirmYes;
    public string ConfirmNo => confirmNo;
    public string[] EndingLines => endingLines;
    public string LeftFormat => leftFormat;
    public string ToTitleText => toTitleText;
    public float FirstLineDelay => firstLineDelay;
    public float LineInterval => lineInterval;
    public float LineFade => lineFade;

    private void OnValidate()
    {
        openDay = Mathf.Max(1, openDay);
        riftWidth = Mathf.Max(1, riftWidth);
        resourceGap = Mathf.Max(0f, resourceGap);
        clearSouth = Mathf.Max(0f, clearSouth);
        reach = Mathf.Max(0.5f, reach);
        lineInterval = Mathf.Max(0.1f, lineInterval);
        lineFade = Mathf.Max(0.01f, lineFade);
    }
}
