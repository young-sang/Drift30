using UnityEngine;
using UnityEngine.SceneManagement;

// 시작 화면 (세부 기획서 SAV-01). 제목 「표류」, [이어하기](저장이 있을 때만), [새로 시작].
// 저장이 있는데 새로 시작하면 "저장된 섬이 지워집니다" 확인 뒤 저장을 지우고 새 섬으로.
public class TitleMenuUI : MonoBehaviour
{
    [SerializeField] private MenuConfig config;
    [SerializeField] private RectTransform root;
    [SerializeField] private Font font;

    private RectTransform confirm;

    private void Awake()
    {
        MenuWidgets.Label("Title", root, font, 96, new Vector2(0f, 180f), new Vector2(800f, 140f), config.Title);
        bool hasSave = SaveSystem.HasSave;
        float y = 0f;
        if (hasSave)
        {
            MenuWidgets.Button("Continue", root, font, new Vector2(0f, y), config.ContinueText, Continue);
            y -= 80f;
        }
        MenuWidgets.Button("NewGame", root, font, new Vector2(0f, y), config.NewGameText, () =>
        {
            if (SaveSystem.HasSave)
            {
                confirm.gameObject.SetActive(true);
            }
            else
            {
                StartNew();
            }
        });

        confirm = MenuWidgets.Panel("Confirm", root, MenuWidgets.DimColor);
        MenuWidgets.Label("Message", confirm, font, 34, new Vector2(0f, 60f), new Vector2(900f, 60f), config.ConfirmNewGame);
        MenuWidgets.Button("Yes", confirm, font, new Vector2(-150f, -40f), config.NewGameText, StartNew);
        MenuWidgets.Button("No", confirm, font, new Vector2(150f, -40f), config.CancelText, () => confirm.gameObject.SetActive(false));
        confirm.gameObject.SetActive(false);
    }

    private void Continue()
    {
        GameSession.PendingSave = SaveSystem.Load();
        SceneManager.LoadScene(config.IslandScene);
    }

    private void StartNew()
    {
        SaveSystem.Delete();
        GameSession.PendingSave = null;
        // 새 판에서만 조작법 카드를 띄운다 (UX-04). 이어하기·다시 하기에서는 나오지 않는다
        GameSession.ShowGuide = true;
        SceneManager.LoadScene(config.IslandScene);
    }
}
