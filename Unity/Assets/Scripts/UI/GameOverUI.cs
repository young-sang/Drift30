using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 게임 오버 화면: "게임 오버", 버틴 일수, [마지막 새벽부터] [처음부터] (GAME_SPEC 5-6, 세부 기획서 009 Q4).
// 저장이 없으면 [마지막 새벽부터]는 흐리고 눌리지 않는다. Enter는 이어할 수 있으면 이어하고, 아니면 처음부터.
public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameOverController controller;
    [SerializeField] private GameSaver saver;
    [SerializeField] private GameObject panel;
    [SerializeField] private Text dayLabel;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button restartButton;

    [Tooltip("UI/Submit (Enter)")]
    [SerializeField] private InputActionReference submitAction;

    [Tooltip("{0} = 버틴 날 수")]
    [SerializeField] private string dayFormat = "{0}일째에 쓰러졌다";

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
        dayLabel.text = string.Format(dayFormat, day);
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
