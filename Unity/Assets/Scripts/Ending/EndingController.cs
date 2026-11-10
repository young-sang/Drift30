using System;
using UnityEngine;

public enum EndingType
{
    Rescue,
    Drift
}

// 30일째 밤이 끝나면 결말을 정한다 (GAME_SPEC 5-6): 섬에 구조 봉화가 있으면 구조, 없으면 표류.
// 시간을 멈추고 조작을 끈 뒤, 구조면 배 연출을 먼저 보이고 Ended를 낸다. 끝난 판이므로 저장을 지운다 (세부 기획서 009).
public class EndingController : MonoBehaviour
{
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private SurvivalConfig config;
    [SerializeField] private GameSaver saver;
    [SerializeField] private Crafter crafter;
    [SerializeField] private GameOverController gameOver;
    [SerializeField] private RescueCutscene rescueCutscene;

    [Tooltip("놓은 설치물의 부모. 여기서 봉화를 찾는다")]
    [SerializeField] private Transform placedParent;

    [Tooltip("결말 때 끌 조작 컴포넌트 (게임 오버와 같은 목록)")]
    [SerializeField] private Behaviour[] disableOnEnding;

    // 결말 종류, 생존 일수, 제작 횟수
    public event Action<EndingType, int, int> Ended;

    public bool IsEnding { get; private set; }

    private void OnEnable()
    {
        timeManager.FinalNightEnded += HandleFinalNightEnded;
    }

    private void OnDisable()
    {
        timeManager.FinalNightEnded -= HandleFinalNightEnded;
    }

    private void HandleFinalNightEnded()
    {
        // 같은 순간 쓰러졌으면 게임 오버가 먼저다
        if (IsEnding || gameOver.IsGameOver)
        {
            return;
        }
        IsEnding = true;

        foreach (Behaviour behaviour in disableOnEnding)
        {
            behaviour.enabled = false;
        }
        Time.timeScale = 0f;
        saver.DeleteSave();

        RescueBeacon beacon = placedParent.GetComponentInChildren<RescueBeacon>();
        if (beacon != null)
        {
            rescueCutscene.Play(beacon.transform.position, () => Finish(EndingType.Rescue));
        }
        else
        {
            Finish(EndingType.Drift);
        }
    }

    private void Finish(EndingType type)
    {
        Ended?.Invoke(type, config.SurvivalDays, crafter.CraftCount);
    }
}
