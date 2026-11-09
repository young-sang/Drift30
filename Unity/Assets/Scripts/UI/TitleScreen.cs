using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 섬 화면 위 시작 화면: "표류 30일", [새로 시작] [이어하기] (세부 기획서 009 Q2).
// 떠 있는 동안 시간을 멈추고 조작을 끈다. 저장이 없으면 [이어하기]는 흐리고 눌리지 않는다.
// 게임 오버 창에서 고른 시작 방식(StartRequest)이 있으면 화면 없이 바로 시작한다.
public class TitleScreen : MonoBehaviour
{
    [SerializeField] private GameSaver saver;
    [SerializeField] private GameObject panel;
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button continueButton;

    [Tooltip("시작 화면이 떠 있는 동안 끌 조작 (이동, 채집, 가방, 배속, 건너뛰기 등)")]
    [SerializeField] private Behaviour[] disableWhileShown;

    public bool IsShown => panel.activeSelf;

    private void Awake()
    {
        newGameButton.onClick.AddListener(StartNewGame);
        continueButton.onClick.AddListener(ContinueGame);
        Show();
    }

    private IEnumerator Start()
    {
        StartMode mode = StartRequest.Take();
        if (mode == StartMode.ShowTitle)
        {
            continueButton.interactable = saver.HasSave;
            Select(continueButton.interactable ? continueButton : newGameButton);
            yield break;
        }

        // 다른 컴포넌트의 Start(1일째 새벽 알림 등)가 끝난 다음 프레임에 불러와야 덮어쓰이지 않는다
        yield return null;
        if (mode == StartMode.Continue)
        {
            ContinueGame();
        }
        else
        {
            StartNewGame();
        }
    }

    public void StartNewGame()
    {
        Hide();
    }

    public void ContinueGame()
    {
        // 파일이 그사이 깨졌으면 새로 시작한다 (spec Edge Cases)
        saver.Load();
        Hide();
    }

    private void Show()
    {
        panel.SetActive(true);
        Time.timeScale = 0f;
        SetControlsEnabled(false);
    }

    private void Hide()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
        SetControlsEnabled(true);
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    private void SetControlsEnabled(bool enabled)
    {
        foreach (Behaviour behaviour in disableWhileShown)
        {
            behaviour.enabled = enabled;
        }
    }

    // Enter로 고를 수 있게 버튼 하나를 미리 골라 둔다
    private static void Select(Button button)
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(button.gameObject);
        }
    }
}
