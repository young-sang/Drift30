using UnityEngine;
using UnityEngine.UI;

// 손 닿는 거리 안의 가장 가까운 제작대 머리 위에 작은 [E]를 띄운다 (세부 기획서 CRF-04 Q2). 창이 열리면 숨긴다.
public class WorkbenchPromptUI : MonoBehaviour
{
    [SerializeField] private WorkbenchUser user;
    [SerializeField] private CraftingConfig config;
    [SerializeField] private Camera worldCamera;

    [Tooltip("[E] 글자가 놓일 칸 (HUD 캔버스 안)")]
    [SerializeField] private RectTransform prompt;
    [SerializeField] private Text label;

    private RectTransform canvasRect;

    private void Awake()
    {
        canvasRect = (RectTransform)prompt.GetComponentInParent<Canvas>().rootCanvas.transform;
        label.text = config.WorkbenchPrompt;
        label.raycastTarget = false;
        prompt.gameObject.SetActive(false);
    }

    // 제작대 위치는 카메라가 움직이면 화면에서 바뀌므로 매 프레임 따라간다
    private void LateUpdate()
    {
        Workbench bench = user.Nearest;
        bool show = bench != null && !user.IsOpen;
        if (prompt.gameObject.activeSelf != show)
        {
            prompt.gameObject.SetActive(show);
        }
        if (!show)
        {
            return;
        }
        Vector3 screen = worldCamera.WorldToScreenPoint(bench.PromptPoint);
        Vector2 local;
        // HUD는 Screen Space - Overlay라 카메라 없이 바꾼다
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screen, null, out local))
        {
            prompt.anchoredPosition = local;
        }
    }
}
