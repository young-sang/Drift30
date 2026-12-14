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

    [Header("Esc 메뉴 — 조작법 (UX-04)")]
    [SerializeField] private string guideButtonText = "조작법";

    [Header("조작법 카드 (UX-04)")]
    [SerializeField] private string guideTitle = "── 표류 첫날 ──";
    [Tooltip("키 · 하는 일. 실제 조작과 맞춰 둔다(UX-04 spec)")]
    [SerializeField] private GuideKey[] guideKeys =
    {
        new GuideKey("WASD", "걷기"),
        new GuideKey("스페이스", "줍기 · 뜯기 · 도구 휘두르기"),
        new GuideKey("좌클릭", "물건 집기 · 땅에 놓기 · 나를 눌러 먹기"),
        new GuideKey("우클릭", "칸의 도구를 손에 들기"),
        new GuideKey("E", "제작대 · 은신처 쓰기"),
        new GuideKey("Esc", "메뉴 · 저장"),
    };
    [SerializeField] private string guideHint = "왼쪽 아이콘에 마우스를 올리면 만들 수 있는 것이 펼쳐진다";
    [SerializeField] private string guideTasksTitle = "첫날 할 일";
    [SerializeField] private string[] guideTasks =
    {
        "1. 나뭇가지와 조약돌을 줍는다",
        "2. 돌도끼를 만든다",
        "3. 해가 지기 전에 모닥불을 놓는다",
        "4. 통나무를 모아 제작대를 짓는다",
        "5. 추워지기 전에 임시 은신처를 만든다",
    };
    [SerializeField] private string guideStartText = "시작하기";
    [Tooltip("Esc 메뉴에서 다시 열었을 때 버튼 글")]
    [SerializeField] private string guideCloseText = "돌아가기";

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
    public string GuideButtonText => guideButtonText;
    public string GuideTitle => guideTitle;
    public GuideKey[] GuideKeys => guideKeys;
    public string GuideHint => guideHint;
    public string GuideTasksTitle => guideTasksTitle;
    public string[] GuideTasks => guideTasks;
    public string GuideStartText => guideStartText;
    public string GuideCloseText => guideCloseText;

    // 조작법 카드 한 줄: 키와 그 키가 하는 일
    [System.Serializable]
    public struct GuideKey
    {
        public string Key;
        public string Action;

        public GuideKey(string key, string action)
        {
            Key = key;
            Action = action;
        }
    }
}
