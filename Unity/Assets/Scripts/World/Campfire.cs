using System;
using UnityEngine;

// 땅에 놓인 모닥불 하나 (세부 기획서 CRF-03). 놓이는 순간 불이 붙어 정해진 시간 동안 타고,
// 다 타면 재 그림으로 바뀌며 빛을 끈다. 자리(충돌)는 그대로 남는다. 연료 넣기는 이후 단계.
// 게임 시간(Time.time)으로 재므로 빨리 감기·게임 오버 멈춤을 그대로 따른다.
public class Campfire : MonoBehaviour
{
    [SerializeField] private CampfireData data;
    [SerializeField] private SpriteRenderer visual;
    [SerializeField] private NightLight nightLight;

    [Tooltip("불꽃이 흔들리는 그림 애니메이션 (장작 모닥불 8프레임). 꺼지면 멈춘다. 비우면 크기 흔들림만 쓴다")]
    [SerializeField] private Animator flameAnimator;

    private float burnOutAt;
    private bool restored;
    private Vector3 baseScale;

    public bool IsBurning { get; private set; }

    public event Action<Campfire> BurnedOut;

    // 남은 타는 시간 (초)
    public float Remaining => IsBurning ? Mathf.Max(0f, burnOutAt - Time.time) : 0f;

    private void Start()
    {
        baseScale = visual.transform.localScale;
        if (!restored)
        {
            Ignite();
        }
    }

    // 저장에서 되살린다 (SAV-01). Start보다 먼저 불리면 새로 불을 붙이지 않는다
    public void RestoreState(bool burning, float remaining)
    {
        restored = true;
        if (burning)
        {
            Ignite();
            burnOutAt = Time.time + remaining;
        }
        else
        {
            if (baseScale == Vector3.zero)
            {
                baseScale = visual.transform.localScale;
            }
            BurnOut();
        }
    }

    private void Ignite()
    {
        IsBurning = true;
        burnOutAt = Time.time + data.BurnSeconds;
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
        // 불꽃이 살짝 흔들려 보이게 그림 크기를 조금씩 바꾼다
        float wobble = 1f + Mathf.Sin(Time.time * data.FlickerSpeed) * data.FlickerAmount;
        visual.transform.localScale = new Vector3(baseScale.x, baseScale.y * wobble, baseScale.z);
    }

    private void BurnOut()
    {
        IsBurning = false;
        // 애니메이션이 그림을 덮어쓰지 않게 먼저 멈춘다
        if (flameAnimator != null)
        {
            flameAnimator.enabled = false;
        }
        visual.sprite = data.OutSprite;
        visual.transform.localScale = baseScale;
        nightLight.TurnOff();
        BurnedOut?.Invoke(this);
    }
}
