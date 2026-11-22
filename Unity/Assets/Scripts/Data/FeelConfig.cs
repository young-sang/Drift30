using UnityEngine;

// 물체가 반응하는 움직임의 수치 (세부 기획서 UX-02 4장). "차분하고 짧게"(굶지마식).
// strength 하나로 전체 움직임의 크기를 줄이거나(0.5) 끌 수 있다(0).
[CreateAssetMenu(fileName = "FeelConfig", menuName = "Drift30/Feel Config")]
public class FeelConfig : ScriptableObject
{
    [Tooltip("전체 움직임 크기 배율. 1 = 기획서 값, 0 = 움직임 없음")]
    [SerializeField] private float strength = 1f;

    [Header("떨어지기 (R1)")]
    [SerializeField] private float dropSeconds = 0.3f;
    [Tooltip("포물선 높이 (칸)")]
    [SerializeField] private float dropHeight = 0.4f;

    [Header("눌림 (착지·뜯기, R1·R2)")]
    [Tooltip("가장 눌렸을 때 세로 배율")]
    [SerializeField] private float squashScale = 0.9f;
    [SerializeField] private float squashSeconds = 0.15f;

    [Header("줍기 (R3)")]
    [SerializeField] private float pickupShrinkSeconds = 0.1f;

    [Header("놓기·심기 (R4)")]
    [SerializeField] private float growSeconds = 0.25f;
    [Tooltip("자라나며 넘쳤다 돌아오는 세로 배율")]
    [SerializeField] private float growOvershoot = 1.05f;

    [Header("연료 (R5)")]
    [SerializeField] private float fuelBurstScale = 1.25f;
    [SerializeField] private float fuelBurstSeconds = 0.3f;

    [Header("작은 조각 (R8)")]
    [SerializeField] private int hitChips = 3;
    [SerializeField] private int harvestChips = 3;
    [SerializeField] private int depleteChips = 6;
    [Tooltip("조각이 튀어나오는 높이 (칸, 밑동 기준)")]
    [SerializeField] private float chipOriginHeight = 0.5f;
    [Tooltip("튀는 높이 (칸)")]
    [SerializeField] private float chipHopHeight = 0.25f;
    [SerializeField] private float chipSpreadMin = 0.2f;
    [SerializeField] private float chipSpreadMax = 0.45f;
    [Tooltip("튀어서 땅에 닿기까지 (초)")]
    [SerializeField] private float chipFlightSeconds = 0.3f;
    [Tooltip("나타나서 사라질 때까지 전체 (초)")]
    [SerializeField] private float chipLifeSeconds = 0.45f;
    [SerializeField] private float chipSizeMin = 0.12f;
    [SerializeField] private float chipSizeMax = 0.18f;

    [Header("그림")]
    [Tooltip("3D 렌더러에서 보이는 내장 Sprites-Default 재질 (URP 2D 재질은 안 보임)")]
    [SerializeField] private Material spriteMaterial;
    [SerializeField] private CameraConfig cameraConfig;

    public float Strength => strength;
    public float DropSeconds => dropSeconds;
    public float DropHeight => dropHeight * strength;
    public float SquashScale => Mathf.Lerp(1f, squashScale, strength);
    public float SquashSeconds => squashSeconds;
    public float PickupShrinkSeconds => pickupShrinkSeconds;
    public float GrowSeconds => growSeconds;
    public float GrowOvershoot => Mathf.Lerp(1f, growOvershoot, strength);
    public float FuelBurstScale => Mathf.Lerp(1f, fuelBurstScale, strength);
    public float FuelBurstSeconds => fuelBurstSeconds;
    public int HitChips => strength > 0f ? hitChips : 0;
    public int HarvestChips => strength > 0f ? harvestChips : 0;
    public int DepleteChips => strength > 0f ? depleteChips : 0;
    public float ChipOriginHeight => chipOriginHeight;
    public float ChipHopHeight => chipHopHeight * strength;
    public float ChipSpreadMin => chipSpreadMin;
    public float ChipSpreadMax => chipSpreadMax;
    public float ChipFlightSeconds => chipFlightSeconds;
    public float ChipLifeSeconds => chipLifeSeconds;
    public float ChipSizeMin => chipSizeMin;
    public float ChipSizeMax => chipSizeMax;
    public Material SpriteMaterial => spriteMaterial;
    public CameraConfig CameraConfig => cameraConfig;

    private void OnValidate()
    {
        strength = Mathf.Clamp01(strength);
        dropSeconds = Mathf.Max(0.01f, dropSeconds);
        squashSeconds = Mathf.Max(0.01f, squashSeconds);
        pickupShrinkSeconds = Mathf.Max(0.01f, pickupShrinkSeconds);
        growSeconds = Mathf.Max(0.01f, growSeconds);
        fuelBurstSeconds = Mathf.Max(0.01f, fuelBurstSeconds);
        chipFlightSeconds = Mathf.Max(0.01f, chipFlightSeconds);
        chipLifeSeconds = Mathf.Max(chipFlightSeconds, chipLifeSeconds);
        chipSpreadMax = Mathf.Max(chipSpreadMin, chipSpreadMax);
        chipSizeMax = Mathf.Max(chipSizeMin, chipSizeMax);
        hitChips = Mathf.Max(0, hitChips);
        harvestChips = Mathf.Max(0, harvestChips);
        depleteChips = Mathf.Max(0, depleteChips);
    }
}
