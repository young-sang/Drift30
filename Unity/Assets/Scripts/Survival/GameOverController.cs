using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 체력이 0이 되면 시간을 멈추고 조작을 막는다 (GAME_SPEC 5-6).
// 다시 시작은 씬을 처음부터 불러오고, 시작 방식(마지막 새벽부터 / 처음부터)을 StartRequest로 넘긴다 (세부 기획서 009 Q4).
// 저장 파일은 지우지 않는다. 화면은 GameOverUI가 GameOver event를 받아 그린다.
public class GameOverController : MonoBehaviour
{
    [SerializeField] private SurvivalStats stats;

    [Tooltip("게임 오버 화면의 날짜는 화면 오른쪽 위 날짜와 같아야 한다 (세부 기획서 008)")]
    [SerializeField] private TimeManager timeManager;

    [Tooltip("게임 오버 때 끌 조작 컴포넌트 (이동, 채집, 가방 창, 디버그 배속)")]
    [SerializeField] private Behaviour[] disableOnGameOver;

    // 버틴 날 수 (1일째부터)
    public event Action<int> GameOver;

    public bool IsGameOver { get; private set; }

    private void OnEnable()
    {
        stats.Died += HandleDied;
    }

    private void OnDisable()
    {
        stats.Died -= HandleDied;
    }

    private void HandleDied()
    {
        if (IsGameOver)
        {
            return;
        }
        IsGameOver = true;

        foreach (Behaviour behaviour in disableOnGameOver)
        {
            behaviour.enabled = false;
        }
        Time.timeScale = 0f;

        GameOver?.Invoke(timeManager.Day);
    }

    public void ContinueFromSave()
    {
        Reload(StartMode.Continue);
    }

    public void RestartNew()
    {
        Reload(StartMode.NewGame);
    }

    // 결말 화면의 [처음으로]처럼 시작 화면부터 다시 보일 때
    public void ReturnToTitle()
    {
        Reload(StartMode.ShowTitle);
    }

    private static void Reload(StartMode mode)
    {
        // 씬을 다시 불러와도 timeScale은 남으므로 먼저 되돌린다. 디버그 배속도 1x로 돌아간다.
        // 씬이 Build Settings에 있어야 다시 불러올 수 있다
        StartRequest.Pending = mode;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
