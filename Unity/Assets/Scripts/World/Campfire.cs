using System;
using UnityEngine;

// 땅에 놓인 모닥불 하나 (세부 기획서 CRF-03·LIT-01). 놓이는 순간 불이 붙어 정해진 시간 동안 탄다.
// 연료(나뭇가지)를 넣으면 남은 시간이 늘고(최대까지), 남은 시간이 적어지면 불꽃·빛이 함께 줄어 연료 넣을 때를 알린다.
// 나무로만 만든 모닥불이라 다 타면 그 자리에 재를 떨구고 사라진다(LIT-01 Q3).
// 게임 시간(Time.time)으로 재므로 빨리 감기·게임 오버 멈춤을 그대로 따른다.
public class Campfire : MonoBehaviour
{
    [SerializeField] private CampfireData data;
    [SerializeField] private SpriteRenderer visual;
    [SerializeField] private NightLight nightLight;

    [Tooltip("불꽃이 흔들리는 그림 애니메이션 (장작 모닥불 8프레임). 비우면 크기 흔들림만 쓴다")]
    [SerializeField] private Animator flameAnimator;

    [Tooltip("장작과 따로 그린 불꽃 그림 (LIT-01 피드백 ②). 남은 시간이 줄면 이것만 작아진다. " +
             "비우면(장작·불꽃이 한 장인 그림) 크기는 그대로 두고 빛만 줄인다")]
    [SerializeField] private Transform flame;

    [Header("다 탄 뒤 재 떨구기 (LIT-01)")]
    [SerializeField] private CameraConfig cameraConfig;

    [Tooltip("땅 아이템 그림 재질. 3D 렌더러에서 보이는 Sprites-Default")]
    [SerializeField] private Material itemMaterial;

    [Tooltip("연료를 넣을 때 불꽃이 커지는 움직임 (UX-02). 비우면 그대로")]
    [SerializeField] private FeelConfig feel;

    private float fuelBurstAt = -1f;

    private static readonly System.Collections.Generic.List<Campfire> active = new System.Collections.Generic.List<Campfire>();

    private float burnOutAt;
    private bool restored;
    private Vector3 flameBaseScale;

    // 놓여 있는 모닥불 전부. 커서로 누른 모닥불을 찾을 때 쓴다 (LIT-01)
    public static System.Collections.Generic.IReadOnlyList<Campfire> Active => active;

    public bool IsBurning { get; private set; }
    public CampfireData Data => data;

    // 화면에서 누른 곳이 이 모닥불 그림 위인지 볼 때 쓴다
    public Bounds VisualBounds => visual.bounds;

    private void OnEnable()
    {
        active.Add(this);
    }

    private void OnDisable()
    {
        active.Remove(this);
    }

    public event Action<Campfire> BurnedOut;

    // 남은 타는 시간 (초)
    public float Remaining => IsBurning ? Mathf.Max(0f, burnOutAt - Time.time) : 0f;

    private void Start()
    {
        if (flame != null && flameBaseScale == Vector3.zero)
        {
            flameBaseScale = flame.localScale;
        }
        if (!restored)
        {
            Ignite(data.BurnSeconds);
        }
    }

    // 저장에서 되살린다 (SAV-01). Start보다 먼저 불리면 새로 불을 붙이지 않는다.
    // 예전 저장의 꺼진 모닥불(재 그림으로 남던 것)은 지금 규칙대로 재를 떨구고 사라진다
    public void RestoreState(bool burning, float remaining)
    {
        restored = true;
        if (flame != null && flameBaseScale == Vector3.zero)
        {
            flameBaseScale = flame.localScale;
        }
        if (burning && remaining > 0f)
        {
            Ignite(remaining);
        }
        else
        {
            BurnOut();
        }
    }

    // 연료를 넣는다. 타고 있지 않거나 넣으면 최대를 넘으면 넣지 않는다
    public bool CanAddFuel => IsBurning && Remaining + data.FuelSeconds <= data.MaxSeconds;

    public bool TryAddFuel()
    {
        if (!CanAddFuel)
        {
            return false;
        }
        burnOutAt += data.FuelSeconds;
        // 연료가 들어간 순간 불꽃이 잠깐 커졌다 돌아온다 (UX-02 R5)
        fuelBurstAt = Time.time;
        return true;
    }

    private void Ignite(float seconds)
    {
        IsBurning = true;
        burnOutAt = Time.time + seconds;
        visual.sprite = data.BurningSprite;
        if (flameAnimator != null)
        {
            flameAnimator.enabled = true;
        }
        nightLight.TurnOn(data.LightRadius, data.LightFeather);
    }

    private void Update()
    {
        if (!IsBurning)
        {
            return;
        }
        if (Time.time >= burnOutAt)
        {
            BurnOut();
            return;
        }
        // 남은 시간이 적을수록 불꽃과 빛이 작아진다 (LIT-01 Q6). 장작은 그대로 두고 불꽃만 (피드백 ②)
        float strength = Mathf.Clamp01(Remaining / data.ShrinkBelowSeconds);
        nightLight.TurnOn(Mathf.Lerp(data.MinLightRadius, data.LightRadius, strength), data.LightFeather);
        if (flame == null)
        {
            return;
        }
        float size = Mathf.Lerp(data.MinFlameScale, 1f, strength);
        // 불꽃이 살짝 흔들려 보이게 그림 크기를 조금씩 바꾼다
        float wobble = 1f + Mathf.Sin(Time.time * data.FlickerSpeed) * data.FlickerAmount;
        size *= FuelBurst();
        flame.localScale = new Vector3(flameBaseScale.x * size, flameBaseScale.y * size * wobble, flameBaseScale.z);
    }

    // 연료를 넣은 뒤 잠깐 커지는 배율. 넣은 순간 가장 크고 점점 1로 돌아온다
    private float FuelBurst()
    {
        if (feel == null || fuelBurstAt < 0f)
        {
            return 1f;
        }
        float k = (Time.time - fuelBurstAt) / feel.FuelBurstSeconds;
        if (k >= 1f)
        {
            fuelBurstAt = -1f;
            return 1f;
        }
        return Mathf.Lerp(feel.FuelBurstScale, 1f, k * k);
    }

    private void BurnOut()
    {
        IsBurning = false;
        nightLight.TurnOff();
        if (data.AshItem != null)
        {
            Vector3 ground = transform.position;
            ground.y = 0f;
            WorldItem.Spawn(data.AshItem, ground, cameraConfig, itemMaterial, transform.parent);
        }
        BurnedOut?.Invoke(this);
        Destroy(gameObject);
    }
}
