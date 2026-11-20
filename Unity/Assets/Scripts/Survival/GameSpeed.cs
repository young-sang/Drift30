using System;
using UnityEngine;
using UnityEngine.InputSystem;

// 테스트용 빨리 감기 (세부 기획서 SUR-01 Q5, GAME_SPEC 5-1). F1·F2·F3 = 설정의 배속.
// 게임 시간 전체(Time.timeScale)를 바꾼다. 게임 오버 중에는 멈춤을 깨지 않게 받지 않는다.
public class GameSpeed : MonoBehaviour
{
    [SerializeField] private SurvivalConfig config;

    private bool locked;

    public event Action<float> Changed;

    public float Current { get; private set; } = 1f;

    // 게임 오버가 시간을 멈출 때 부른다
    public void Lock()
    {
        locked = true;
    }

    private void OnDestroy()
    {
        // 씬을 다시 불러와도 빠른 시간이 남지 않게 되돌린다
        Time.timeScale = 1f;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (locked || keyboard == null)
        {
            return;
        }
        if (keyboard.f1Key.wasPressedThisFrame)
        {
            Set(0);
        }
        else if (keyboard.f2Key.wasPressedThisFrame)
        {
            Set(1);
        }
        else if (keyboard.f3Key.wasPressedThisFrame)
        {
            Set(2);
        }
    }

    public void Set(int index)
    {
        float[] speeds = config.Speeds;
        if (locked || index < 0 || index >= speeds.Length)
        {
            return;
        }
        Current = speeds[index];
        Time.timeScale = Current;
        Changed?.Invoke(Current);
    }
}
