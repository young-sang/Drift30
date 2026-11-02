using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 게임 오버 화면: "게임 오버", 버틴 일수, [다시 하기]. 버튼 클릭이나 Enter로 다시 시작한다 (세부 기획서 004 Q4).
public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameOverController controller;
    [SerializeField] private GameObject panel;
    [SerializeField] private Text dayLabel;
    [SerializeField] private Button restartButton;

    [Tooltip("UI/Submit (Enter)")]
    [SerializeField] private InputActionReference submitAction;

    [Tooltip("{0} = 버틴 날 수")]
    [SerializeField] private string dayFormat = "{0}일째에 쓰러졌다";

    private void Awake()
    {
        panel.SetActive(false);
        restartButton.onClick.AddListener(controller.Restart);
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
        panel.SetActive(true);
        submitAction.action.Enable();
    }

    private void Update()
    {
        if (panel.activeSelf && submitAction.action.WasPressedThisFrame())
        {
            controller.Restart();
        }
    }
}
