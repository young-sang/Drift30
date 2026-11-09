using UnityEngine;
using UnityEngine.Rendering.Universal;

// 놓인 구조 봉화 (GAME_SPEC 5-3·5-6). 놓으면 바로 타오르고 꺼지지 않는다 (세부 기획서 009 Q1).
// 섬에 하나라도 있으면 30일째 밤이 끝날 때 구조 엔딩이 난다. 판정은 EndingController가 한다.
// 옆에 서면 "구조 봉화"를 보이려고 E 대상이 되지만, E로 할 일은 없다.
public class RescueBeacon : Interactable
{
    [SerializeField] private PlaceablesConfig config;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] flameFrames;
    [SerializeField] private Light2D beaconLight;

    [Tooltip("불꽃 그림이 바뀌는 간격 (초)")]
    [SerializeField] private float frameInterval = 0.2f;

    [Tooltip("빛 세기 흔들림 폭")]
    [SerializeField] private float flickerAmount = 0.12f;

    [Tooltip("빛 세기 흔들림 빠르기")]
    [SerializeField] private float flickerSpeed = 9f;

    private float baseIntensity;

    public override bool IsAvailable => true;

    private void Awake()
    {
        baseIntensity = beaconLight.intensity;
        beaconLight.pointLightOuterRadius = config.BeaconLightRadius;
    }

    private void Update()
    {
        // 결말 연출은 시간이 멈춘 뒤에 돌므로 실제 시간으로 흔들어 불이 살아 보이게 한다
        float t = Time.unscaledTime;
        if (flameFrames.Length > 0)
        {
            spriteRenderer.sprite = flameFrames[Mathf.FloorToInt(t / frameInterval) % flameFrames.Length];
        }
        beaconLight.intensity = baseIntensity + Mathf.Sin(t * flickerSpeed) * flickerAmount;
    }

    public override string GetPromptDetail()
    {
        return config.BeaconText;
    }
}
