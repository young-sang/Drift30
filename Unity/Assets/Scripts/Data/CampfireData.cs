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
    }
}
