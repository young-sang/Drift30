using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 게임 오버 화면: "게임 오버", [마지막 새벽부터] [처음부터] (GAME_SPEC 5-6, 세부 기획서 009 Q4).
// 기록을 두지 않기로 해서 날수 문구는 없다 (세부 기획서 SYS-01 Q3).
// 저장이 없으면 [마지막 새벽부터]는 흐리고 눌리지 않는다. Enter는 이어할 수 있으면 이어하고, 아니면 처음부터.
public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameOverController controller;
    [SerializeField] private GameSaver saver;
    [SerializeField] private GameObject panel;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button restartButton;

    [Tooltip("UI/Submit (Enter)")]
    [SerializeField] private InputActionReference submitAction;

    private void Awake()
    {
        panel.SetActive(false);
        continueButton.onClick.AddListener(controller.ContinueFromSave);
        restartButton.onClick.AddListener(controller.RestartNew);
    }

    private void OnEnable()
    {
        controller.GameOver += Show;
    }

    private void OnDisable()
    {
        controller.GameOver -= Show;
        submitAction.action.Disable();
    }

    private void Show(int day)
    {
        continueButton.interactable = saver.HasSave;
        panel.SetActive(true);
        submitAction.action.Enable();
    }

    private void Update()
    {
        if (!panel.activeSelf || !submitAction.action.WasPressedThisFrame())
        {
            return;
        }
        if (continueButton.interactable)
        {
            controller.ContinueFromSave();
        }
        else
        {
            controller.RestartNew();
        }
    }
}
