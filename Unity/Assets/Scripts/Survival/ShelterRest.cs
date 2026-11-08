using System;
using UnityEngine;
using UnityEngine.InputSystem;

// 거처 안에서 쉬기를 켜고 끈다 (세부 기획서 008 Q2-2). 잠과 밤 배속 대신 둔 것이다.
// 쉬는 동안의 수치 변화(체력 +, 배고픔 ×2)는 SurvivalStats가 IsResting을 보고 계산한다.
// 움직이거나, E를 다시 누르거나, 거처 밖으로 나가면 끝난다.
public class ShelterRest : MonoBehaviour
{
    [SerializeField] private SurvivalStats stats;

    [Tooltip("거처 안 판단을 발 위치로 하려고 같은 기준을 쓴다")]
    [SerializeField] private EnvironmentSensor sensor;

    [Tooltip("Player/Move. 켜고 끄는 것은 PlayerMover가 하고 여기서는 값만 읽는다")]
    [SerializeField] private InputActionReference moveAction;

    [Tooltip("이 세기보다 크게 이동 입력이 들어오면 쉬기를 끝낸다. 스틱 떨림은 무시한다")]
    [SerializeField] private float moveCancelThreshold = 0.2f;

    private Shelter currentShelter;

    public bool IsResting => currentShelter != null;

    public event Action<bool> RestingChanged;

    public bool IsInside(Shelter shelter)
    {
        return shelter.Contains(sensor.FootPosition);
    }

    public void Toggle(Shelter shelter)
    {
        if (IsResting)
        {
            Stop();
        }
        else if (!stats.IsDead && IsInside(shelter))
        {
            SetShelter(shelter);
        }
    }

    public void Stop()
    {
        if (IsResting)
        {
            SetShelter(null);
        }
    }

    private void OnDisable()
    {
        // 게임 오버로 꺼질 때도 쉬기 화면이 남지 않게 끝낸다
        Stop();
    }

    private void Update()
    {
        if (!IsResting)
        {
            return;
        }
        bool moving = moveAction.action.ReadValue<Vector2>().sqrMagnitude > moveCancelThreshold * moveCancelThreshold;
        if (moving || stats.IsDead || !IsInside(currentShelter))
        {
            Stop();
        }
    }

    private void SetShelter(Shelter shelter)
    {
        if (currentShelter != null)
        {
            currentShelter.ShowResting = false;
        }
        currentShelter = shelter;
        if (currentShelter != null)
        {
            currentShelter.ShowResting = true;
        }
        stats.IsResting = IsResting;
        RestingChanged?.Invoke(IsResting);
    }
}
