using UnityEngine;
using UnityEngine.Rendering.Universal;

// 모닥불 그림과 빛: 타는 동안 불꽃 그림 두 장을 번갈아 보이고 빛을 켠다. 꺼지면 꺼진 그림, 빛 끔.
public class CampfireVisual : MonoBehaviour
{
    [SerializeField] private Campfire campfire;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] burningFrames;
    [SerializeField] private Sprite outSprite;
    [SerializeField] private Light2D fireLight;

    [Tooltip("불꽃 그림이 바뀌는 간격 (초)")]
    [SerializeField] private float frameInterval = 0.25f;

    [Tooltip("빛 세기 흔들림 폭")]
    [SerializeField] private float flickerAmount = 0.1f;

    [Tooltip("빛 세기 흔들림 빠르기")]
    [SerializeField] private float flickerSpeed = 13f;

    private float baseIntensity;

    private void Awake()
    {
        baseIntensity = fireLight.intensity;
        // 빛은 모닥불 반경까지 닿게 설정 값으로 맞춘다
        fireLight.pointLightOuterRadius = campfire.Radius;
    }

    private void OnEnable()
    {
        campfire.BurningChanged += HandleBurningChanged;
        HandleBurningChanged(campfire);
    }

    private void OnDisable()
    {
        campfire.BurningChanged -= HandleBurningChanged;
    }

    private void HandleBurningChanged(Campfire changed)
    {
        fireLight.enabled = changed.IsBurning;
        if (!changed.IsBurning)
        {
            spriteRenderer.sprite = outSprite;
        }
    }

    private void Update()
    {
        if (!campfire.IsBurning || burningFrames.Length == 0)
        {
            return;
        }
        int frame = Mathf.FloorToInt(Time.time / frameInterval) % burningFrames.Length;
        spriteRenderer.sprite = burningFrames[frame];
        fireLight.intensity = baseIntensity + Mathf.Sin(Time.time * flickerSpeed) * flickerAmount;
    }
}
