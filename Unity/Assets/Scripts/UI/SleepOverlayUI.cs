using UnityEngine;
using UnityEngine.UI;

// 은신처에서 자는 동안 화면을 어둡게 덮고 가운데 "잠들었다…"를 띄운다 (세부 기획서 NOM-01).
// 움직이는 연출은 없다(코드 연출 거절). 덮개와 글자는 실행 때 이 오브젝트 아래에 만든다.
// HUD 캔버스의 맨 뒤 자식으로 두어 다른 HUD 위에 덮는다(멈춤 메뉴는 따로 위 캔버스).
public class SleepOverlayUI : MonoBehaviour
{
    [SerializeField] private ShelterUser sleeper;

    [Tooltip("가운데 글자 글꼴 (HUD와 같은 것)")]
    [SerializeField] private Font font;

    [Tooltip("가운데 글자 크기 (1920×1080 기준 픽셀)")]
    [SerializeField] private int fontSize = 44;

    [SerializeField] private Color textColor = new Color(0.86f, 0.84f, 0.78f, 1f);

    private Image cover;
    private Text label;

    private void Awake()
    {
        RectTransform root = (RectTransform)transform;
        Stretch(root);

        cover = NewChild("Cover").gameObject.AddComponent<Image>();
        cover.raycastTarget = false;

        label = NewChild("Label").gameObject.AddComponent<Text>();
        label.font = font;
        label.fontSize = fontSize;
        label.color = textColor;
        label.alignment = TextAnchor.MiddleCenter;
        label.horizontalOverflow = HorizontalWrapMode.Overflow;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        label.raycastTarget = false;

        Show(false);
    }

    private void OnEnable()
    {
        sleeper.SleepChanged += Show;
    }

    private void OnDisable()
    {
        sleeper.SleepChanged -= Show;
    }

    private void Show(bool sleeping)
    {
        if (cover == null)
        {
            return;
        }
        if (sleeping && sleeper.SleepingData != null)
        {
            cover.color = sleeper.SleepingData.SleepCoverColor;
            label.text = sleeper.SleepingData.SleepingText;
        }
        cover.gameObject.SetActive(sleeping);
        label.gameObject.SetActive(sleeping);
    }

    private RectTransform NewChild(string name)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(transform, false);
        RectTransform rect = (RectTransform)go.transform;
        Stretch(rect);
        return rect;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
}
