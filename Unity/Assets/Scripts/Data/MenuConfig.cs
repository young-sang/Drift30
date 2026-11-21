using UnityEngine;

// 시작 화면·Esc 메뉴·저장 알림 문구와 씬 이름 (세부 기획서 SAV-01).
[CreateAssetMenu(fileName = "MenuConfig", menuName = "Drift30/Menu Config")]
public class MenuConfig : ScriptableObject
{
    [Header("씬")]
    [SerializeField] private string titleScene = "Title";
    [SerializeField] private string islandScene = "Island";

    [Header("시작 화면")]
    [SerializeField] private string title = "표류";
    [SerializeField] private string continueText = "이어하기";
    [SerializeField] private string newGameText = "새로 시작";
    [SerializeField] private string confirmNewGame = "저장된 섬이 지워집니다";
    [SerializeField] private string cancelText = "취소";

    [Header("Esc 메뉴")]
    [SerializeField] private string resumeText = "계속하기";
    [SerializeField] private string saveText = "저장";
    [SerializeField] private string toTitleText = "시작 화면으로";
    [SerializeField] private string confirmToTitle = "저장하지 않은 진행은 사라집니다";
    [SerializeField] private string leaveText = "나가기";

    [Header("저장 알림")]
    [SerializeField] private string savedText = "저장됨";
    [SerializeField] private float savedSeconds = 1.5f;

    public string TitleScene => titleScene;
    public string IslandScene => islandScene;
    public string Title => title;
    public string ContinueText => continueText;
    public string NewGameText => newGameText;
    public string ConfirmNewGame => confirmNewGame;
    public string CancelText => cancelText;
    public string ResumeText => resumeText;
    public string SaveText => saveText;
    public string ToTitleText => toTitleText;
    public string ConfirmToTitle => confirmToTitle;
    public string LeaveText => leaveText;
    public string SavedText => savedText;
    public float SavedSeconds => savedSeconds;
}
