using System;
using UnityEngine;

// 플레이어의 배고픔·체력 (세부 기획서 SUR-01, GAME_SPEC 5-4).
// 배고픔은 시간에 따라 줄고, 0이면 체력이 깎인다. 체력은 저절로 차지 않는다 (SUR-03).
// 게임 시간(Time.deltaTime)으로 재므로 빨리 감기·게임 오버 멈춤을 그대로 따른다.
public class SurvivalStats : MonoBehaviour
{
    [SerializeField] private SurvivalConfig config;

    // 체력을 깎는 원인 (UX-04 쓰러진 이유). 새 원인은 맨 끝에 더한다
    public enum DamageCause { None, Hunger, Cold, Beast }

    private bool dead;

    // UI가 구독한다 (값이 바뀐 프레임마다)
    public event Action Changed;

    // 체력이 0이 된 순간 한 번
    public event Action Died;

    public float Hunger { get; private set; }
    public float Health { get; private set; }
    public float Max => config.MaxValue;
    public bool IsDead => dead;

    // 마지막으로 체력을 깎은 원인. 쓰러진 순간 Died보다 먼저 정해진다 (UX-04)
    public DamageCause LastDamageCause { get; private set; }

    // 붕대가 거절할 때 본다 (SUR-04). 0.5 미만 차이는 게이지에서 보이지 않으므로 가득으로 친다
    public bool IsHealthFull => Health >= config.MaxValue - 0.5f;

    private void Awake()
    {
        Hunger = config.MaxValue;
        Health = config.MaxValue;
    }

    private void Update()
    {
        if (dead)
        {
            return;
        }
        float dt = Time.deltaTime;
        if (dt <= 0f)
        {
            return;
        }
        Hunger = Mathf.Max(0f, Hunger - config.HungerDecay * dt);

        // 자연 회복은 SUR-03에서 없앰. 배고픔이 남아 있으면 체력은 그대로다
        if (Hunger <= 0f)
        {
            LastDamageCause = DamageCause.Hunger;
            ChangeHealth(-config.StarveDamage * dt);
        }
        else
        {
            Changed?.Invoke();
        }
    }

    private void ChangeHealth(float amount)
    {
        Health = Mathf.Clamp(Health + amount, 0f, config.MaxValue);
        Changed?.Invoke();

        if (Health <= 0f)
        {
            dead = true;
            Died?.Invoke();
        }
    }

    // 저장에서 되살린다 (SAV-01)
    public void Restore(float hunger, float health)
    {
        Hunger = Mathf.Clamp(hunger, 0f, config.MaxValue);
        Health = Mathf.Clamp(health, 0f, config.MaxValue);
        Changed?.Invoke();
    }

    // 바깥 위험(겨울 추위 등, WIN-01)이 체력을 깎는다
    public void TakeDamage(float amount, DamageCause cause)
    {
        if (dead || amount <= 0f)
        {
            return;
        }
        LastDamageCause = cause;
        ChangeHealth(-amount);
    }

    // 준비해 둔 회복 수단(붕대, SUR-04)이 체력을 채운다. 넘치는 몫은 버려진다
    public void Heal(float amount)
    {
        if (dead || amount <= 0f)
        {
            return;
        }
        ChangeHealth(amount);
    }

    // 테스트·이후 단계(음식)용: 배고픔을 바꾼다
    public void AddHunger(float amount)
    {
        if (dead)
        {
            return;
        }
        Hunger = Mathf.Clamp(Hunger + amount, 0f, config.MaxValue);
        Changed?.Invoke();
    }
}
