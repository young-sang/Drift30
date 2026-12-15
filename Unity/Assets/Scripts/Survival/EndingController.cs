using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 구조선 엔딩의 흐름 (세부 기획서 END-01 → SYS-04). 화면은 EndingUI가 이 신호를 받아 그린다.
// 구조 표식 곁 E → 확인 창(시간 멈춤) → [그만둔다]면 되돌리고, [배를 부른다]면 저장을 지우고 엔딩을 알린다.
// 게임 오버(GameOverController)와 같은 방식으로 시간을 멈추고 조작을 끈다.
// Esc 메뉴(PauseMenuUI)도 끌 목록에 넣어, 확인 창·엔딩 동안 Esc가 메뉴를 열지 않게 한다.
public class EndingController : MonoBehaviour
{
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private SurvivalStats stats;
    [SerializeField] private GameSpeed gameSpeed;
    [SerializeField] private MenuConfig menuConfig;

    [Tooltip("확인 창·엔딩 동안 끌 조작 (이동·휘두르기·줍기·놓기·빨리 감기·Esc 메뉴·제작대 E)")]
    [SerializeField] private Behaviour[] disableWhileOpen = new Behaviour[0];

    private float previousTimeScale = 1f;

    // 확인 창이 떴다 / 닫혔다
    public event Action<bool> ConfirmChanged;

    // 배를 불렀다. 떠난 날짜를 알린다
    public event Action<int> Ended;

    public bool IsConfirming { get; private set; }
    public bool IsOver { get; private set; }

    public void RequestConfirm()
    {
        if (IsConfirming || IsOver || stats.IsDead)
        {
            return;
        }
        IsConfirming = true;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        SetControls(false);
        ConfirmChanged?.Invoke(true);
    }

    public void Cancel()
    {
        if (!IsConfirming)
        {
            return;
        }
        IsConfirming = false;
        SetControls(true);
        Time.timeScale = previousTimeScale;
        ConfirmChanged?.Invoke(false);
    }

    public void Confirm()
    {
        if (!IsConfirming)
        {
            return;
        }
        IsConfirming = false;
        IsOver = true;
        // 한 판이 끝났으니 이어할 저장을 없앤다 (제목 화면에 [이어하기]가 나오지 않게)
        SaveSystem.Delete();
        if (gameSpeed != null)
        {
            gameSpeed.Lock();
        }
        Time.timeScale = 0f;
        ConfirmChanged?.Invoke(false);
        Ended?.Invoke(timeManager.Day);
    }

    public void ToTitle()
    {
        Time.timeScale = 1f;
        GameSession.PendingSave = null;
        SceneManager.LoadScene(menuConfig.TitleScene);
    }

    private void SetControls(bool enabled)
    {
        foreach (Behaviour behaviour in disableWhileOpen)
        {
            if (behaviour != null)
            {
                behaviour.enabled = enabled;
            }
        }
    }
}
