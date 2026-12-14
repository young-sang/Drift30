using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Esc 메뉴 (세부 기획서 SAV-01). [계속하기] [저장] [시작 화면으로].
// 열려 있는 동안 게임 시간을 멈추고 조작을 끈다. 닫으면 열기 전 배속으로 돌아간다.
// 게임 오버 중에는 열지 않는다. [시작 화면으로]는 "저장하지 않은 진행은 사라집니다" 확인 뒤.
public class PauseMenuUI : MonoBehaviour
{
    [SerializeField] private MenuConfig config;
    [SerializeField] private SaveManager saveManager;
    [SerializeField] private GameOverController gameOver;

    [Tooltip("제작대 창이 열려 있으면 Esc는 멈춤 메뉴 대신 창만 닫는다 (CRF-04 Q3)")]
    [SerializeField] private WorkbenchUser workbenchUser;
    [SerializeField] private RectTransform root;

    [Tooltip("[조작법]이 띄울 카드 (UX-04). 카드가 열려 있으면 Esc는 카드만 닫는다")]
    [SerializeField] private GuideCardUI guideCard;
    [SerializeField] private Font font;

    [Tooltip("메뉴가 열린 동안 끌 조작 (이동·휘두르기·줍기·놓기·빨리 감기)")]
    [SerializeField] private Behaviour[] disableWhileOpen = new Behaviour[0];

    private RectTransform panel;
    private RectTransform confirm;
    private float previousTimeScale = 1f;

    public bool IsOpen => panel != null && panel.gameObject.activeSelf;

    private void Awake()
    {
        panel = MenuWidgets.Panel("PauseMenu", root, MenuWidgets.DimColor);
        MenuWidgets.Button("Resume", panel, font, new Vector2(0f, 120f), config.ResumeText, Close);
        MenuWidgets.Button("Save", panel, font, new Vector2(0f, 40f), config.SaveText, () => saveManager.Save());
        // 메뉴가 이미 시간을 멈췄으므로 카드는 시간을 건드리지 않는다. 닫으면 이 메뉴가 그대로 보인다
        MenuWidgets.Button("Guide", panel, font, new Vector2(0f, -40f), config.GuideButtonText, () => guideCard.Show(false));
        MenuWidgets.Button("ToTitle", panel, font, new Vector2(0f, -120f), config.ToTitleText, () => confirm.gameObject.SetActive(true));

        confirm = MenuWidgets.Panel("Confirm", panel, MenuWidgets.DimColor);
        MenuWidgets.Label("Message", confirm, font, 34, new Vector2(0f, 60f), new Vector2(900f, 60f), config.ConfirmToTitle);
        MenuWidgets.Button("Yes", confirm, font, new Vector2(-150f, -40f), config.LeaveText, ToTitle);
        MenuWidgets.Button("No", confirm, font, new Vector2(150f, -40f), config.CancelText, () => confirm.gameObject.SetActive(false));
        confirm.gameObject.SetActive(false);
        panel.gameObject.SetActive(false);
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame)
        {
            return;
        }
        if (guideCard != null && guideCard.IsOpen)
        {
            guideCard.Close();
        }
        else if (IsOpen)
        {
            if (confirm.gameObject.activeSelf)
            {
                confirm.gameObject.SetActive(false);
            }
            else
            {
                Close();
            }
        }
        else if (workbenchUser != null && workbenchUser.IsOpen)
        {
            workbenchUser.Close();
        }
        else if (!gameOver.IsOver)
        {
            Open();
        }
    }

    private void Open()
    {
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        SetControls(false);
        panel.gameObject.SetActive(true);
        panel.SetAsLastSibling();
    }

    private void Close()
    {
        confirm.gameObject.SetActive(false);
        panel.gameObject.SetActive(false);
        SetControls(true);
        Time.timeScale = previousTimeScale;
    }

    private void ToTitle()
    {
        Time.timeScale = 1f;
        GameSession.PendingSave = null;
        SceneManager.LoadScene(config.TitleScene);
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
