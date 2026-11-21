using System;
using UnityEngine;

// 밤에 불빛 밖(어둠 속)에 있는지 판정하고, 머문 시간에 따라 "무언가"의 타격을 알린다 (세부 기획서 SUR-02).
// 굶지마식: 어둠에 들어가면 바로 경고(테두리), 유예 시간 뒤 첫 타격, 그대로 있으면 일정 간격으로 또 타격.
// 판정·타이밍만 하고 체력은 SurvivalStats가 Struck을 받아 깎는다. 테두리 UI는 DangerChanged·Struck을 구독한다.
// 불빛은 NightLight 목록(모닥불 등)을 그대로 읽어, 나중의 횃불·거처도 목록에 넣기만 하면 된다.
public class DarknessDanger : MonoBehaviour
{
    [SerializeField] private SurvivalConfig config;
    [SerializeField] private TimeManager timeManager;

    private float darkSeconds;
    private float nextHitAt;

    // 지금 어둠 속인가 (경고 테두리·회복 멈춤)
    public bool InDanger { get; private set; }

    // 어둠에 들어간·나온 순간
    public event Action<bool> DangerChanged;

    // 타격 순간 (피해량)
    public event Action<float> Struck;

    private void Update()
    {
        if (!IsInDarkness())
        {
            darkSeconds = 0f;
            SetDanger(false);
            return;
        }
        if (!InDanger)
        {
            nextHitAt = config.DarknessGrace;
            SetDanger(true);
        }
        // 게임 시간으로 잰다 (Esc 메뉴·게임 오버 멈춤, 빨리 감기를 따른다)
        darkSeconds += Time.deltaTime;
        if (darkSeconds >= nextHitAt)
        {
            nextHitAt += config.DarknessHitInterval;
            Struck?.Invoke(config.DarknessHitDamage);
        }
    }

    public bool IsInDarkness()
    {
        if (timeManager.CurrentPhase != TimeManager.Phase.Night)
        {
            return false;
        }
        Vector3 me = transform.position;
        foreach (NightLight light in NightLight.Active)
        {
            Vector3 d = light.transform.position - me;
            d.y = 0f;
            if (d.sqrMagnitude <= light.Radius * light.Radius)
            {
                return false;
            }
        }
        return true;
    }

    private void SetDanger(bool value)
    {
        if (InDanger == value)
        {
            return;
        }
        InDanger = value;
        DangerChanged?.Invoke(value);
    }

    private void OnDisable()
    {
        darkSeconds = 0f;
        SetDanger(false);
    }
}
