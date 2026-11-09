using UnityEngine;

// 설치물(모닥불·빗물받이·거처) 수치와 문구 (GAME_SPEC 5-3, 세부 기획서 007). 모닥불 체온은 SurvivalConfig에 있다.
[CreateAssetMenu(fileName = "PlaceablesConfig", menuName = "Drift30/Placeables Config")]
public class PlaceablesConfig : ScriptableObject
{
    [Header("놓기")]
    [Tooltip("플레이어에서 설치물 가운데까지 최대 거리 (칸). 세부 기획서 007: 2")]
    [SerializeField] private float placeRange = 2f;

    [SerializeField] private Color previewValidColor = new Color(0.4f, 1f, 0.4f, 0.6f);
    [SerializeField] private Color previewInvalidColor = new Color(1f, 0.35f, 0.35f, 0.6f);

    [Header("모닥불")]
    [Tooltip("놓았을 때 연료 (초). GAME_SPEC 5-3: 480")]
    [SerializeField] private float campfireStartFuel = 480f;

    [Tooltip("나뭇가지 1개당 늘어나는 연료 (초). GAME_SPEC 5-3: 120")]
    [SerializeField] private float campfireFuelPerItem = 120f;

    [Tooltip("연료 최대 (초). 세부 기획서 007: 480")]
    [SerializeField] private float campfireMaxFuel = 480f;

    [Tooltip("빛·체온·구운 열매가 닿는 반경 (칸). GAME_SPEC 5-3: 3")]
    [SerializeField] private float campfireRadius = 3f;

    [Tooltip("연료로 넣는 아이템 (나뭇가지)")]
    [SerializeField] private ItemData campfireFuelItem;

    [Header("빗물받이")]
    [Tooltip("물 1회분이 고이는 시간 (초). GAME_SPEC 5-3 하루 2회분 → 240")]
    [SerializeField] private float rainSecondsPerCharge = 240f;

    [SerializeField] private int rainMaxCharges = 2;

    [Header("구조 봉화 (세부 기획서 009)")]
    [Tooltip("빛이 닿는 반경 (칸). 세부 기획서 009: 5 — 모닥불·횃불보다 크게")]
    [SerializeField] private float beaconLightRadius = 5f;

    [SerializeField] private string beaconText = "구조 봉화";

    [Header("문구")]
    [SerializeField] private string fuelAddedFormat = "+{0}초";
    [SerializeField] private string fuelFullText = "더 넣을 수 없다";
    [SerializeField] private string fuelMissingText = "나뭇가지가 필요하다";
    [SerializeField] private string noWaterText = "물이 없다";
    [SerializeField] private string campfireTimeFormat = "남은 {0}:{1:00}";
    [SerializeField] private string campfireOutText = "꺼짐";
    [SerializeField] private string rainAmountFormat = "물 {0}/{1}";

    public float PlaceRange => placeRange;
    public Color PreviewValidColor => previewValidColor;
    public Color PreviewInvalidColor => previewInvalidColor;
    public float CampfireStartFuel => campfireStartFuel;
    public float CampfireFuelPerItem => campfireFuelPerItem;
    public float CampfireMaxFuel => campfireMaxFuel;
    public float CampfireRadius => campfireRadius;
    public ItemData CampfireFuelItem => campfireFuelItem;
    public float RainSecondsPerCharge => rainSecondsPerCharge;
    public int RainMaxCharges => rainMaxCharges;
    public string FuelAddedFormat => fuelAddedFormat;
    public string FuelFullText => fuelFullText;
    public string FuelMissingText => fuelMissingText;
    public string NoWaterText => noWaterText;
    public string CampfireTimeFormat => campfireTimeFormat;
    public string CampfireOutText => campfireOutText;
    public string RainAmountFormat => rainAmountFormat;
    public float BeaconLightRadius => beaconLightRadius;
    public string BeaconText => beaconText;

    private void OnValidate()
    {
        placeRange = Mathf.Max(0.5f, placeRange);
        campfireStartFuel = Mathf.Max(0f, campfireStartFuel);
        campfireFuelPerItem = Mathf.Max(1f, campfireFuelPerItem);
        campfireMaxFuel = Mathf.Max(campfireFuelPerItem, campfireMaxFuel);
        campfireRadius = Mathf.Max(0.5f, campfireRadius);
        rainSecondsPerCharge = Mathf.Max(1f, rainSecondsPerCharge);
        rainMaxCharges = Mathf.Max(1, rainMaxCharges);
        beaconLightRadius = Mathf.Max(0.5f, beaconLightRadius);
    }
}
