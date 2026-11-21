using System;
using UnityEngine;

// 플레이어의 배고픔·체력 (세부 기획서 SUR-01, GAME_SPEC 5-4).
// 배고픔은 시간에 따라 줄고, 0이면 체력이 깎이며, 배고픔이 충분하면 체력이 조금씩 찬다.
// 게임 시간(Time.deltaTime)으로 재므로 빨리 감기·게임 오버 멈춤을 그대로 따른다.
public class SurvivalStats : MonoBehaviour
{
    [SerializeField] private SurvivalConfig config;

    [Tooltip("밤 불빛 밖 판정 (SUR-02). 비워 두면 어둠 피해 없음")]
    [SerializeField] private DarknessDanger darkness;

    private bool dead;

    // UI가 구독한다 (값이 바뀐 프레임마다)
    public event Action Changed;

    // 체력이 0이 된 순간 한 번
    public event Action Died;

    public float Hunger { get; private set; }
    public float Health { get; private set; }
    public float Max => config.MaxValue;
    public bool IsDead => dead;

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

        float healthChange = 0f;
        bool inDarkness = darkness != null && darkness.InDanger;
        if (Hunger <= 0f)
        {
            healthChange -= config.StarveDamage * dt;
        }
        // 굶거나 어둠 속에 있는 동안에는 회복하지 않는다 (SUR-02)
        else if (!inDarkness && Hunger >= config.RegenThreshold)
        {
            healthChange += config.HealthRegen * dt;
        }
        ChangeHealth(healthChange);
    }

    private void OnEnable()
    {
        if (darkness != null)
        {
            darkness.Struck += HandleStruck;
        }
    }

    private void OnDisable()
    {
        if (darkness != null)
        {
            darkness.Struck -= HandleStruck;
        }
    }

    // 어둠 속 "무언가"의 타격 (SUR-02)
    private void HandleStruck(float damage)
    {
        if (!dead)
        {
            ChangeHealth(-damage);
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
