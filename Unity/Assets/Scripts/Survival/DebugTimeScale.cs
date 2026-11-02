using System;
using UnityEngine;
using UnityEngine.InputSystem;

// 테스트용 배속 (GAME_SPEC 5-1). F1/F2/F3 = SurvivalConfig의 배속 목록 1·2·3번째.
// 게임 오버 때는 GameOverController가 이 컴포넌트를 꺼서 멈춘 시간을 되살리지 못하게 한다.
public class DebugTimeScale : MonoBehaviour
{
    [SerializeField] private SurvivalConfig config;

    [Tooltip("Player/DebugSpeed1~3 (F1~F3). 배속 목록과 같은 순서")]
    [SerializeField] private InputActionReference[] speedActions;

    public event Action<float> ScaleChanged;

    public float CurrentScale => Time.timeScale;

    private void OnEnable()
    {
        foreach (InputActionReference action in speedActions)
        {
            action.action.Enable();
        }
    }

    private void OnDisable()
    {
        foreach (InputActionReference action in speedActions)
        {
            action.action.Disable();
        }
    }

    private void Update()
    {
        int count = Mathf.Min(speedActions.Length, config.DebugTimeScales.Length);
        for (int i = 0; i < count; i++)
        {
            if (speedActions[i].action.WasPressedThisFrame())
            {
                SetScale(config.DebugTimeScales[i]);
            }
        }
    }

    public void SetScale(float scale)
    {
        Time.timeScale = Mathf.Max(0f, scale);
        ScaleChanged?.Invoke(Time.timeScale);
    }
}
