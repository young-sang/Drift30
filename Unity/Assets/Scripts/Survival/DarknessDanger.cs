using System;
using UnityEngine;

// 밤에 불빛 밖(어둠 속)에 있는지 판정한다 (세부 기획서 SUR-02).
// 판정만 하고 체력은 SurvivalStats가 깎는다. 테두리 UI는 DangerChanged를 구독한다.
// 불빛은 NightLight 목록(모닥불 등)을 그대로 읽어, 나중의 횃불·거처도 목록에 넣기만 하면 된다.
public class DarknessDanger : MonoBehaviour
{
    [SerializeField] private SurvivalConfig config;
    [SerializeField] private TimeManager timeManager;

    private float darkSeconds;

    // 유예 시간이 지나 피해를 받는 중인가
    public bool InDanger { get; private set; }

    // 피해 시작·끝 순간
    public event Action<bool> DangerChanged;

    private void Update()
    {
        if (IsInDarkness())
        {
            // 게임 시간으로 잰다 (Esc 메뉴·게임 오버 멈춤, 빨리 감기를 따른다)
            darkSeconds += Time.deltaTime;
        }
        else
        {
            darkSeconds = 0f;
        }
        SetDanger(darkSeconds > 0f && darkSeconds >= config.DarknessGrace);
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
