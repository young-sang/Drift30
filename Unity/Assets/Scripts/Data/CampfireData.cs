using UnityEngine;

// 모닥불 수치 (세부 기획서 CRF-03, GAME_SPEC 5-3). 타는 시간·빛 반경·그림.
[CreateAssetMenu(fileName = "CampfireData", menuName = "Drift30/Campfire Data")]
public class CampfireData : ScriptableObject
{
    [Tooltip("타는 시간 (게임 초). GAME_SPEC 5-3: 480 (하루)")]
    [SerializeField] private float burnSeconds = 480f;

    [Tooltip("밝게 비추는 반경 (칸). GAME_SPEC 5-3: 3")]
    [SerializeField] private float lightRadius = 3f;

    [Tooltip("반경 바깥에서 부드럽게 어두워지는 폭 (칸). CRF-03: 1")]
    [SerializeField] private float lightFeather = 1f;

    [SerializeField] private Sprite burningSprite;

    [Tooltip("다 타고 재만 남은 그림")]
    [SerializeField] private Sprite outSprite;

    [Tooltip("타는 동안 그림 크기가 흔들리는 폭 (비율)")]
    [SerializeField] private float flickerAmount = 0.03f;

    [Tooltip("흔들림 빠르기 (초당)")]
    [SerializeField] private float flickerSpeed = 6f;

    [Header("연료 (LIT-01)")]
    [Tooltip("연료로 넣을 수 있는 아이템. LIT-01 Q2: 나뭇가지만")]
    [SerializeField] private ItemData fuelItem;

    [Tooltip("연료 1개가 늘리는 시간 (초). GAME_SPEC 5-3: 120")]
    [SerializeField] private float fuelSeconds = 120f;

    [Tooltip("남은 시간 최대 (초). 넘치면 넣지 않는다. LIT-01: 480")]
    [SerializeField] private float maxSeconds = 480f;

    [Tooltip("남은 시간이 이보다 적으면 불꽃·빛이 줄어들기 시작 (초). LIT-01: 240")]
    [SerializeField] private float shrinkBelowSeconds = 240f;

    [Tooltip("꺼지기 직전 불꽃 크기 (비율). LIT-01: 0.5")]
    [SerializeField] private float minFlameScale = 0.5f;

    [Tooltip("꺼지기 직전 빛 반경 (칸). LIT-01: 1.5")]
    [SerializeField] private float minLightRadius = 1.5f;

    [Tooltip("다 타면 그 자리에 떨어지는 아이템. LIT-01 Q3: 재")]
    [SerializeField] private ItemData ashItem;

    [Tooltip("연료를 넣었을 때 안내. {0}: 늘어난 초")]
    [SerializeField] private string fueledFormat = "불이 다시 살아났어.";

    [Tooltip("남은 시간이 최대라 넣지 못할 때 안내")]
    [SerializeField] private string fullMessage = "불은 이걸로 충분해.";

    public ItemData FuelItem => fuelItem;
    public float FuelSeconds => fuelSeconds;
    public float MaxSeconds => maxSeconds;
    public float ShrinkBelowSeconds => shrinkBelowSeconds;
    public float MinFlameScale => minFlameScale;
    public float MinLightRadius => minLightRadius;
    public ItemData AshItem => ashItem;
    public string FueledFormat => fueledFormat;
    public string FullMessage => fullMessage;
    public float BurnSeconds => burnSeconds;
    public float LightRadius => lightRadius;
    public float LightFeather => lightFeather;
    public Sprite BurningSprite => burningSprite;
    public Sprite OutSprite => outSprite;
    public float FlickerAmount => flickerAmount;
    public float FlickerSpeed => flickerSpeed;

    private void OnValidate()
    {
        burnSeconds = Mathf.Max(1f, burnSeconds);
        lightRadius = Mathf.Max(0.1f, lightRadius);
        lightFeather = Mathf.Max(0f, lightFeather);
        flickerAmount = Mathf.Clamp(flickerAmount, 0f, 0.5f);
        flickerSpeed = Mathf.Max(0f, flickerSpeed);
        fuelSeconds = Mathf.Max(1f, fuelSeconds);
        maxSeconds = Mathf.Max(burnSeconds, maxSeconds);
        shrinkBelowSeconds = Mathf.Max(1f, shrinkBelowSeconds);
        minFlameScale = Mathf.Clamp(minFlameScale, 0.05f, 1f);
        minLightRadius = Mathf.Clamp(minLightRadius, 0.1f, lightRadius);
    }
}
