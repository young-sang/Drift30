using System;
using UnityEngine;
using UnityEngine.InputSystem;

// 테스트용 빨리 감기 (세부 기획서 SUR-01 Q5, GAME_SPEC 5-1). F1·F2·F3 = 설정의 배속.
// 게임 시간 전체(Time.timeScale)를 바꾼다. 게임 오버 중에는 멈춤을 깨지 않게 받지 않는다.
// 만든 게임(빌드)에서는 동작하지 않는다 (UX-03): 플레이어가 시간을 건너뛰면 생존의 긴장이 사라져서다.
// 에디터에서는 밤·재생성 같은 시간 측정을 위해 그대로 둔다.
public class GameSpeed : MonoBehaviour
{
    [SerializeField] private SurvivalConfig config;

    private bool locked;

    // 빨리 감기를 받을지. 에디터에서만 true. 빌드 동작을 에디터에서 시험할 때만 바꾼다
    private bool keysEnabled;

    private void Awake()
    {
        keysEnabled = Application.isEditor;
    }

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
        if (!keysEnabled || locked || keyboard == null)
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
        if (!keysEnabled || locked || index < 0 || index >= speeds.Length)
        {
            return;
        }
        Current = speeds[index];
        Time.timeScale = Current;
        Changed?.Invoke(Current);
    }
}
