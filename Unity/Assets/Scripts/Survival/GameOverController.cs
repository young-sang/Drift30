using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 체력이 0이 되면 시간을 멈추고 조작을 막는다. 다시 하기는 씬을 처음부터 불러온다 (GAME_SPEC 5-6).
// 화면은 GameOverUI가 GameOver event를 받아 그린다.
public class GameOverController : MonoBehaviour
{
    [SerializeField] private SurvivalStats stats;
    [SerializeField] private SurvivalConfig config;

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

        int day = Mathf.FloorToInt(stats.ElapsedSeconds / config.DayLengthSeconds) + 1;
        GameOver?.Invoke(day);
    }

    public void Restart()
    {
        // 씬을 다시 불러와도 timeScale은 남으므로 먼저 되돌린다. 디버그 배속도 1x로 돌아간다.
        // 씬이 Build Settings에 있어야 다시 불러올 수 있다
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
