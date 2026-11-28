using UnityEngine;

// 첫 겨울 수치 (세부 기획서 WIN-01). 난이도·다음 겨울은 이 에셋을 바꿔 끼우거나 배율로 바꾼다.
[CreateAssetMenu(fileName = "WinterConfig", menuName = "Drift30/Winter Config")]
public class WinterConfig : ScriptableObject
{
    [Header("날짜 (WIN-01 4장)")]
    [Tooltip("생물이 깨어나 첫 징조가 보이는 날. WIN-01: 4")]
    [SerializeField] private int omenStartDay = 4;

    [Tooltip("징조가 이어지는 날 수 (그다음 날 새벽 겨울). WIN-01: 2")]
    [SerializeField] private int omenDays = 2;

    [Tooltip("겨울 날 수. WIN-01: 2")]
    [SerializeField] private int winterDays = 2;

    [Header("추위 (WIN-01 4장)")]
    [Tooltip("겨울 새벽·낮·해질녘에 보호 밖이면 체력이 초당 줄어드는 양. WIN-01: 0.1")]
    [SerializeField] private float coldDamage = 0.1f;

    [Tooltip("겨울 밤에 보호 밖이면 체력이 초당 줄어드는 양. WIN-01: 0.5")]
    [SerializeField] private float coldNightDamage = 0.5f;

    [Tooltip("추위 피해 배율 (난이도·재난용, 기본 1)")]
    [SerializeField] private float coldMultiplier = 1f;

    [Tooltip("타는 모닥불 둘레 몇 칸 안이 보호인지. WIN-01: 3")]
    [SerializeField] private float protectionRadius = 3f;

    [Tooltip("겨울에 모닥불이 타는 빠르기 배율. WIN-01: 2")]
    [SerializeField] private float campfireBurnRate = 2f;

    [Header("화면")]
    [Tooltip("징조·겨울 색조의 색")]
    [SerializeField] private Color tintColor = new Color(0.55f, 0.75f, 1f);

    [Tooltip("징조 날마다의 색조 세기 (0~1). 첫째 날부터 차례로. WIN-01: 옅게 → 진하게")]
    [SerializeField] private float[] omenTintAlphas = { 0.08f, 0.16f };

    [Tooltip("겨울 색조 세기 (0~1). WIN-01: 가장 진함")]
    [SerializeField] private float winterTintAlpha = 0.24f;

    [Tooltip("추위 속 가장자리 테두리 색")]
    [SerializeField] private Color coldEdgeColor = new Color(0.6f, 0.85f, 1f, 0.75f);

    [Header("문구")]
    [Tooltip("징조 날마다 새벽의 혼잣말. 첫째 날부터 차례로")]
    [SerializeField] private string[] omenLines =
    {
        "땅이 울려… 뭔가 움직이기 시작했어.",
        "바람이 차가워졌어. 추워지겠어."
    };

    [SerializeField] private string winterBanner = "겨울이 왔다";

    [Tooltip("겨울 동안 시계 아래 시간대 글자 뒤에 붙는다")]
    [SerializeField] private string clockSuffix = " · 겨울";

    public int OmenStartDay => omenStartDay;
    public int WinterStartDay => omenStartDay + omenDays;
    public int WinterEndDay => WinterStartDay + winterDays;
    public float ColdDamage => coldDamage * coldMultiplier;
    public float ColdNightDamage => coldNightDamage * coldMultiplier;
    public float ProtectionRadius => protectionRadius;
    public float CampfireBurnRate => campfireBurnRate;
    public Color TintColor => tintColor;
    public float WinterTintAlpha => winterTintAlpha;
    public Color ColdEdgeColor => coldEdgeColor;
    public string WinterBanner => winterBanner;
    public string ClockSuffix => clockSuffix;

    // 징조 n번째 날(0부터)의 색조 세기. 표가 짧으면 마지막 값을 쓴다
    public float OmenTintAlpha(int index)
    {
        if (omenTintAlphas == null || omenTintAlphas.Length == 0)
        {
            return 0f;
        }
        return omenTintAlphas[Mathf.Clamp(index, 0, omenTintAlphas.Length - 1)];
    }

    // 징조 n번째 날(0부터)의 혼잣말. 없으면 빈 문자열
    public string OmenLine(int index)
    {
        if (omenLines == null || index < 0 || index >= omenLines.Length)
        {
            return string.Empty;
        }
        return omenLines[index];
    }

    private void OnValidate()
    {
        omenStartDay = Mathf.Max(1, omenStartDay);
        omenDays = Mathf.Max(0, omenDays);
        winterDays = Mathf.Max(1, winterDays);
        coldDamage = Mathf.Max(0f, coldDamage);
        coldNightDamage = Mathf.Max(0f, coldNightDamage);
        coldMultiplier = Mathf.Max(0f, coldMultiplier);
        protectionRadius = Mathf.Max(0f, protectionRadius);
        campfireBurnRate = Mathf.Max(0.01f, campfireBurnRate);
        winterTintAlpha = Mathf.Clamp01(winterTintAlpha);
    }
}
