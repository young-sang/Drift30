using UnityEngine;
using UnityEngine.UI;

// 플레이어 머리 위에 짧은 안내를 띄운다 (세부 기획서 INV-01 "인벤토리가 가득 찼다").
// 줍기·제작 로직의 신호만 구독한다(가득 참, "+1 돌도끼"). 같은 안내가 연달아 오면 시간을 다시 잰다.
public class FloatingMessageUI : MonoBehaviour
{
    [SerializeField] private PlayerPickup pickup;
    [SerializeField] private InventoryConfig config;

    [Tooltip("제작 안내(CRF-01). 비우면 받지 않는다")]
    [SerializeField] private Crafter crafter;
    [SerializeField] private CraftingConfig craftingConfig;
    [SerializeField] private Camera worldCamera;

    [Tooltip("내려놓을 자리가 없을 때 안내(INV-02). 비우면 받지 않는다")]
    [SerializeField] private PlayerEquipment equipment;

    [Tooltip("놓기 실패 안내(CRF-02). 비우면 받지 않는다")]
    [SerializeField] private PlayerPlacer placer;

    [Tooltip("도구가 필요하다 안내(FIX-01). 비우면 받지 않는다")]
    [SerializeField] private PlayerToolUse toolUse;

    [Tooltip("먹기 안내(FOD-01). 비우면 받지 않는다")]
    [SerializeField] private HeldItem held;
    [SerializeField] private SurvivalConfig survivalConfig;

    [Tooltip("모닥불 연료 안내(LIT-01). 비우면 받지 않는다")]
    [SerializeField] private CampfireFueler fueler;

    [Tooltip("안내를 띄울 기준(플레이어). 이 위치 위쪽에 띄운다")]
    [SerializeField] private Transform anchor;

    [Tooltip("기준점에서 위로 띄우는 높이 (칸). 머리 위")]
    [SerializeField] private float heightAbove = 1.6f;

    [SerializeField] private Text label;

    private float hideAt;

    private void OnEnable()
    {
        pickup.Full += ShowFull;
        if (crafter != null)
        {
            crafter.Full += ShowFull;
            crafter.Crafted += ShowCrafted;
        }
        if (equipment != null)
        {
            equipment.Full += ShowFull;
        }
        if (placer != null)
        {
            placer.Failed += Show;
        }
        if (toolUse != null)
        {
            toolUse.ToolMissing += Show;
        }
        if (held != null)
        {
            held.Ate += ShowAte;
        }
        if (fueler != null)
        {
            fueler.Fueled += Show;
            fueler.Failed += Show;
        }
        label.enabled = false;
    }

    private void OnDisable()
    {
        pickup.Full -= ShowFull;
        if (crafter != null)
        {
            crafter.Full -= ShowFull;
            crafter.Crafted -= ShowCrafted;
        }
        if (equipment != null)
        {
            equipment.Full -= ShowFull;
        }
        if (placer != null)
        {
            placer.Failed -= Show;
        }
        if (toolUse != null)
        {
            toolUse.ToolMissing -= Show;
        }
        if (held != null)
        {
            held.Ate -= ShowAte;
        }
        if (fueler != null)
        {
            fueler.Fueled -= Show;
            fueler.Failed -= Show;
        }
    }

    private void ShowCrafted(RecipeData recipe)
    {
        Show(string.Format(craftingConfig.CraftedFormat, recipe.ResultCount, recipe.Result.DisplayName));
    }

    private void ShowAte(ItemData food, float amount)
    {
        Show(string.Format(survivalConfig.AteFormat, Mathf.RoundToInt(amount)));
    }

    private void ShowFull()
    {
        Show(config.FullMessage);
    }

    private void Show(string text)
    {
        label.text = text;
        label.enabled = true;
        hideAt = Time.unscaledTime + config.MessageSeconds;
    }

    private void LateUpdate()
    {
        if (!label.enabled)
        {
            return;
        }
        float left = hideAt - Time.unscaledTime;
        if (left <= 0f)
        {
            label.enabled = false;
            return;
        }
        // 마지막 0.3초는 흐려지며 사라진다
        Color color = label.color;
        color.a = Mathf.Clamp01(left / 0.3f);
        label.color = color;
        Vector3 screen = worldCamera.WorldToScreenPoint(anchor.position + Vector3.up * heightAbove);
        label.rectTransform.position = screen;
    }
}
