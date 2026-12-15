using System;
using UnityEngine;

// 날씨 주기의 단계 종류 (세부 기획서 JRN-01 → SYS-04에서 생물 설정·이동 날을 덜어냄).
// 이름은 그대로 둔다. Asleep = 잠잠, Quiet = 겨울 없이 지나가는 바퀴의 끝 자리(나중에 폭풍 등으로 바꿀 수 있다).
// 숫자를 고정해 둔 것은 WinterConfig 에셋이 단계 종류를 정수로 저장하기 때문이다.
// 지운 이동(2)을 비워 두지 않으면 겨울이 조용한 곳으로 밀린다.
public enum JourneyStage
{
    Asleep = 0,
    Omen = 1,
    Winter = 3,
    Quiet = 4
}

// 여정 한 칸: 단계 종류와 바퀴마다의 날 수, 새벽 혼잣말
[Serializable]
public class JourneyLeg
{
    [SerializeField] private JourneyStage kind = JourneyStage.Asleep;

    [Tooltip("바퀴마다 날 수. 첫 바퀴부터 차례로, 표가 짧으면 마지막 값을 되풀이한다")]
    [SerializeField] private int[] daysByLap = { 1 };

    [Tooltip("징조일 때 차가운 색조를 까는지. 겨울 앞 징조만 켠다(JRN-01)")]
    [SerializeField] private bool tinted;

    [Tooltip("이 단계 n번째 날(0부터) 새벽의 혼잣말. 없으면 말하지 않는다")]
    [SerializeField] private string[] dawnLines = new string[0];

    public JourneyLeg()
    {
    }

    public JourneyLeg(JourneyStage kind, int[] daysByLap, bool tinted, params string[] dawnLines)
    {
        this.kind = kind;
        this.daysByLap = daysByLap;
        this.tinted = tinted;
        this.dawnLines = dawnLines;
    }

    public JourneyStage Kind => kind;
    public bool Tinted => tinted;

    public int DaysAt(int lap)
    {
        if (daysByLap == null || daysByLap.Length == 0)
        {
            return 0;
        }
        return Mathf.Max(0, daysByLap[Mathf.Clamp(lap, 0, daysByLap.Length - 1)]);
    }

    public string DawnLine(int dayInLeg)
    {
        if (dawnLines == null || dayInLeg < 0 || dayInLeg >= dawnLines.Length)
        {
            return string.Empty;
        }
        return dawnLines[dayInLeg];
    }
}

// 날씨 주기와 겨울 수치 (세부 기획서 WIN-01 → JRN-01에서 주기 전체로 넓힘 → SYS-04에서 생물 설정을 덜어냄).
// 에셋 이름은 장면 참조를 그대로 쓰려고 WinterConfig로 둔다. 난이도는 이 에셋을 바꿔 끼우거나 배율로 바꾼다.
[CreateAssetMenu(fileName = "WinterConfig", menuName = "Drift30/Winter Config")]
public class WinterConfig : ScriptableObject
{
    [Header("날씨 주기 한 바퀴 (JRN-01 4장, SYS-04)")]
    [Tooltip("1일째부터 차례로 지나가고, 끝나면 처음부터 되풀이한다. 마지막 단계 뒤가 다시 첫 단계")]
    [SerializeField] private JourneyLeg[] legs =
    {
        new JourneyLeg(JourneyStage.Asleep, new[] { 3 }, false),
        new JourneyLeg(JourneyStage.Omen, new[] { 3 }, true,
            "바람 냄새가 달라졌어.",
            "바람이 차가워졌어. 추워지겠어."),
        new JourneyLeg(JourneyStage.Winter, new[] { 2, 3, 4 }, false),
        new JourneyLeg(JourneyStage.Asleep, new[] { 3 }, false),
        new JourneyLeg(JourneyStage.Omen, new[] { 3 }, false,
            "하늘이 낮아졌어… 또 추워지려나.",
            "바람이 잔잔해. 춥지는 않을 것 같아."),
        new JourneyLeg(JourneyStage.Quiet, new[] { 2 }, false, "…바람이 잦아들었어.")
    };

    [Header("추위 (WIN-01 4장)")]
    [Tooltip("겨울 새벽·낮·해질녘에 보호 밖이면 체력이 초당 줄어드는 양. WIN-01: 0.1")]
    [SerializeField] private float coldDamage = 0.1f;

    [Tooltip("겨울 밤에 보호 밖이면 체력이 초당 줄어드는 양. WIN-01: 0.5")]
    [SerializeField] private float coldNightDamage = 0.5f;

    [Tooltip("추위 피해 배율 (난이도·재난용, 기본 1)")]
    [SerializeField] private float coldMultiplier = 1f;

    [Tooltip("바퀴마다 추위 배율. 첫 바퀴부터 차례로, 짧으면 마지막 값 되풀이. JRN-01: 1, 1.25, 1.5")]
    [SerializeField] private float[] coldMultiplierByLap = { 1f, 1.25f, 1.5f };

    [Tooltip("타는 모닥불 둘레 몇 칸 안이 보호인지. WIN-01: 3")]
    [SerializeField] private float protectionRadius = 3f;

    [Tooltip("겨울에 모닥불이 타는 빠르기 배율. WIN-01: 2")]
    [SerializeField] private float campfireBurnRate = 2f;

    [Header("화면")]
    [Tooltip("징조·겨울 색조의 색")]
    [SerializeField] private Color tintColor = new Color(0.55f, 0.75f, 1f);

    [Tooltip("색조 있는 징조 날마다의 세기 (0~1). 첫째 날부터 차례로. WIN-01: 옅게 → 진하게")]
    [SerializeField] private float[] omenTintAlphas = { 0.08f, 0.16f };

    [Tooltip("겨울 색조 세기 (0~1). WIN-01: 가장 진함")]
    [SerializeField] private float winterTintAlpha = 0.24f;

    [Tooltip("추위 속 가장자리 테두리 색")]
    [SerializeField] private Color coldEdgeColor = new Color(0.6f, 0.85f, 1f, 0.75f);

    [Header("문구")]
    [SerializeField] private string winterBanner = "겨울이 왔다";

    [Tooltip("겨울 다음 날 새벽 알림. JRN-01")]
    [SerializeField] private string winterEndBanner = "겨울이 지나갔다";

    [Tooltip("겨울 동안 시계 아래 시간대 글자 뒤에 붙는다")]
    [SerializeField] private string clockSuffix = " · 겨울";

    public int LegCount => legs == null ? 0 : legs.Length;
    public JourneyLeg Leg(int index) => legs[index];
    public float ColdDamage => coldDamage * coldMultiplier;
    public float ColdNightDamage => coldNightDamage * coldMultiplier;
    public float ProtectionRadius => protectionRadius;
    public float CampfireBurnRate => campfireBurnRate;
    public Color TintColor => tintColor;
    public float WinterTintAlpha => winterTintAlpha;
    public Color ColdEdgeColor => coldEdgeColor;
    public string WinterBanner => winterBanner;
    public string WinterEndBanner => winterEndBanner;
    public string ClockSuffix => clockSuffix;

    // 바퀴 n(0부터)의 날 수 합
    public int LapLength(int lap)
    {
        int total = 0;
        for (int i = 0; i < LegCount; i++)
        {
            total += legs[i].DaysAt(lap);
        }
        return total;
    }

    // 바퀴 n(0부터)의 추위 배율
    public float ColdMultiplierAt(int lap)
    {
        if (coldMultiplierByLap == null || coldMultiplierByLap.Length == 0)
        {
            return 1f;
        }
        return coldMultiplierByLap[Mathf.Clamp(lap, 0, coldMultiplierByLap.Length - 1)];
    }

    // 색조 있는 징조 n번째 날(0부터)의 세기. 표가 짧으면 마지막 값을 쓴다
    public float OmenTintAlpha(int index)
    {
        if (omenTintAlphas == null || omenTintAlphas.Length == 0)
        {
            return 0f;
        }
        return omenTintAlphas[Mathf.Clamp(index, 0, omenTintAlphas.Length - 1)];
    }

    private void OnValidate()
    {
        coldDamage = Mathf.Max(0f, coldDamage);
        coldNightDamage = Mathf.Max(0f, coldNightDamage);
        coldMultiplier = Mathf.Max(0f, coldMultiplier);
        protectionRadius = Mathf.Max(0f, protectionRadius);
        campfireBurnRate = Mathf.Max(0.01f, campfireBurnRate);
        winterTintAlpha = Mathf.Clamp01(winterTintAlpha);
    }
}
