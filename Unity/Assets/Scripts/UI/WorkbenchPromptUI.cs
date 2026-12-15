using UnityEngine;
using UnityEngine.UI;

// 손 닿는 거리 안의 가장 가까운 제작대 머리 위에 작은 [E]를 띄운다 (세부 기획서 CRF-04 Q2). 창이 열리면 숨긴다.
// 펼친 은신처가 더 가까우면 그 위에 [E]를 띄우고 칸 오른쪽에 "자기"/"거두기"를 붙인다 (NOM-01). 자는 동안은 숨긴다.
// 구조 표식(END-01 → SYS-04)이 대상이면 표식 위에 [E] "배 부르기"를 띄운다.
// [E] 칸은 정사각이라 동작 글자는 칸 밖 오른쪽에 실행 때 만든 글자로 둔다.
public class WorkbenchPromptUI : MonoBehaviour
{
    [SerializeField] private WorkbenchUser user;
    [SerializeField] private CraftingConfig config;
    [SerializeField] private Camera worldCamera;

    [Tooltip("[E] 글자가 놓일 칸 (HUD 캔버스 안)")]
    [SerializeField] private RectTransform prompt;
    [SerializeField] private Text label;

    [Tooltip("동작 글자(자기·거두기)와 [E] 칸 사이 (픽셀)")]
    [SerializeField] private float actionGap = 8f;

    private RectTransform canvasRect;
    private Text actionLabel;

    private void Awake()
    {
        canvasRect = (RectTransform)prompt.GetComponentInParent<Canvas>().rootCanvas.transform;
        label.text = config.WorkbenchPrompt;
        label.raycastTarget = false;
        actionLabel = CreateActionLabel();
        prompt.gameObject.SetActive(false);
    }

    // 제작대 위치는 카메라가 움직이면 화면에서 바뀌므로 매 프레임 따라간다
    private void LateUpdate()
    {
        ShelterUser shelters = user.ShelterUser;
        bool sleeping = shelters != null && shelters.IsSleeping;
        bool toRift = user.RiftIsTarget;
        bool toShelter = !toRift && user.ShelterIsTarget;
        Workbench bench = user.Nearest;
        bool show = !sleeping && !user.IsOpen && (toRift || toShelter || bench != null);
        if (prompt.gameObject.activeSelf != show)
        {
            prompt.gameObject.SetActive(show);
        }
        if (!show)
        {
            return;
        }
        Vector3 point;
        string action;
        if (toRift)
        {
            point = user.Rift.PromptPoint;
            action = user.Rift.Config.PromptAction;
        }
        else if (toShelter)
        {
            Shelter shelter = shelters.Nearest;
            point = shelter.PromptPoint;
            ShelterData data = shelter.Data;
            action = shelters.CanSleepNow ? data.SleepPrompt : data.PackPrompt;
        }
        else
        {
            point = bench.PromptPoint;
            action = "";
        }
        if (actionLabel.text != action)
        {
            actionLabel.text = action;
        }
        Vector3 screen = worldCamera.WorldToScreenPoint(point);
        Vector2 local;
        // HUD는 Screen Space - Overlay라 카메라 없이 바꾼다
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screen, null, out local))
        {
            prompt.anchoredPosition = local;
        }
    }

    // [E] 글자와 같은 글꼴·크기로, 칸 오른쪽 바깥에 붙는 글자. 땅 위에서도 읽히게 어두운 테두리를 두른다
    private Text CreateActionLabel()
    {
        GameObject go = new GameObject("Action", typeof(RectTransform));
        go.transform.SetParent(prompt, false);
        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = rect.anchorMax = new Vector2(1f, 0.5f);
        rect.pivot = new Vector2(0f, 0.5f);
        rect.anchoredPosition = new Vector2(actionGap, 0f);
        rect.sizeDelta = new Vector2(10f, prompt.rect.height);
        Text text = go.AddComponent<Text>();
        text.font = label.font;
        text.fontSize = label.fontSize;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleLeft;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
        outline.effectDistance = new Vector2(2f, -2f);
        return text;
    }
}
