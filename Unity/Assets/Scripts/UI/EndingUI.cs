using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 결말 화면 (GAME_SPEC 5-6). 구조: "구조되었다", 생존 일수·제작 횟수, [처음으로]. 표류: "배가 섬을 지나쳐 갔다", 생존 일수, [다시 하기].
// 모양은 게임 오버 창과 같다. 저장은 이미 지워졌으므로 버튼은 시작 화면으로 돌아간다.
public class EndingUI : MonoBehaviour
{
    [SerializeField] private EndingController ending;
    [SerializeField] private GameOverController gameOver;
    [SerializeField] private GameObject panel;
    [SerializeField] private Text titleLabel;
    [SerializeField] private Text detailLabel;
    [SerializeField] private Button button;
    [SerializeField] private Text buttonLabel;

    [Tooltip("UI/Submit (Enter)")]
    [SerializeField] private InputActionReference submitAction;

    [SerializeField] private string rescueTitle = "구조되었다";
    [SerializeField] private string driftTitle = "배가 섬을 지나쳐 갔다";

    [Tooltip("{0} = 생존 일수, {1} = 제작 횟수")]
    [SerializeField] private string rescueDetailFormat = "생존 {0}일 · 제작 {1}회";

    [Tooltip("{0} = 생존 일수")]
    [SerializeField] private string driftDetailFormat = "생존 {0}일";

    [SerializeField] private string rescueButtonText = "처음으로";
    [SerializeField] private string driftButtonText = "다시 하기";

    private void Awake()
    {
        panel.SetActive(false);
        button.onClick.AddListener(gameOver.ReturnToTitle);
    }

    private void OnEnable()
    {
        ending.Ended += Show;
    }

    private void OnDisable()
    {
        ending.Ended -= Show;
        submitAction.action.Disable();
    }

    private void Show(EndingType type, int days, int crafts)
    {
        bool rescued = type == EndingType.Rescue;
        titleLabel.text = rescued ? rescueTitle : driftTitle;
        detailLabel.text = rescued ? string.Format(rescueDetailFormat, days, crafts) : string.Format(driftDetailFormat, days);
        buttonLabel.text = rescued ? rescueButtonText : driftButtonText;
        panel.SetActive(true);
        submitAction.action.Enable();
    }

    private void Update()
    {
        if (panel.activeSelf && submitAction.action.WasPressedThisFrame())
        {
            gameOver.ReturnToTitle();
        }
    }
}
