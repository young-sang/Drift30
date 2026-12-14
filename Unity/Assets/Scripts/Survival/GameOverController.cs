using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 체력이 0이 되면 시간을 멈추고 조작을 막는다 (세부 기획서 SUR-01, GAME_SPEC 5-6).
// 저장이 아직 없으므로 다시 하기는 섬을 처음부터(씬 다시 불러오기) 시작한다.
public class GameOverController : MonoBehaviour
{
    [SerializeField] private SurvivalStats stats;
    [SerializeField] private GameSpeed gameSpeed;

    [Tooltip("게임 오버 때 끌 조작 (이동·휘두르기·줍기·놓기 등). 시간이 멈춰도 Update는 돌기 때문")]
    [SerializeField] private Behaviour[] disableOnGameOver = new Behaviour[0];

    // 버틴 게임 시간(초)을 알린다. UI가 구독한다
    public event Action<float> GameOver;

    public bool IsOver { get; private set; }

    // 쓰러진 원인 (UX-04). 게임 오버 화면이 읽는다
    public SurvivalStats.DamageCause Cause => stats.LastDamageCause;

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
        if (IsOver)
        {
            return;
        }
        IsOver = true;
        // 빨리 감기로 흐른 시간도 게임 시간이므로 그대로 버틴 시간이 된다
        float survived = Time.timeSinceLevelLoad;
        if (gameSpeed != null)
        {
            gameSpeed.Lock();
        }
        Time.timeScale = 0f;
        foreach (Behaviour behaviour in disableOnGameOver)
        {
            if (behaviour != null)
            {
                behaviour.enabled = false;
            }
        }
        GameOver?.Invoke(survived);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        // 씬이 빌드 목록(Build Profiles)에 있어야 다시 불러올 수 있다
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
