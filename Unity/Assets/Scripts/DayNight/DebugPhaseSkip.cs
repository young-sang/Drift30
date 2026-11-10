using UnityEngine;
using UnityEngine.InputSystem;

// 테스트용: F4를 누를 때마다 다음 시간대로 건너뛴다 (세부 기획서 009 Q5).
// 날짜·저장·결말이 평소와 같은 경로(TimeManager.Advance)로 일어난다. 결말·게임 오버 때는 꺼진다.
public class DebugPhaseSkip : MonoBehaviour
{
    [SerializeField] private TimeManager timeManager;

    [Tooltip("Player/DebugSkipPhase (F4)")]
    [SerializeField] private InputActionReference skipAction;

    private void OnEnable()
    {
        skipAction.action.Enable();
    }

    private void OnDisable()
    {
        skipAction.action.Disable();
    }

    private void Update()
    {
        if (skipAction.action.WasPressedThisFrame())
        {
            timeManager.SkipToNextPhase();
        }
    }
}
