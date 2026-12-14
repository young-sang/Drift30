using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 플레이어 머리 위에 캐릭터의 혼잣말을 띄운다 (세부 기획서 UX-01, 처음은 INV-01 "인벤토리가 가득 찼다").
// 로직의 신호만 구독한다. 두 종류로 나눈다:
// - 대답: 방금 누른 것에 대한 말(가득 참·도구 필요·놓기 실패·연료·제작·먹기). 기다리지 않고 바로 끊고 들어간다.
// - 처음 얻음: 아이템을 이번 판에서 처음 얻을 때의 말. 앞 말이 끝나면 차례로 한다(놓치지 않게).
// 같은 말이 이미 떠 있으면 시간만 다시 잰다(연타해도 깜빡이지 않게).
public class FloatingMessageUI : MonoBehaviour
{
    [SerializeField] private PlayerPickup pickup;
    [SerializeField] private InventoryConfig config;
    [SerializeField] private SpeechConfig speech;

    [Tooltip("처음 얻은 아이템의 혼잣말(UX-01). 비우면 받지 않는다")]
    [SerializeField] private FirstFindTracker firstFind;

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

    [Tooltip("여정 새벽 혼잣말(WIN-01·JRN-01). 비우면 받지 않는다")]
    [SerializeField] private WinterCycle winter;

    [Tooltip("이동 날 흔들림 예고(JRN-01). 비우면 받지 않는다")]
    [SerializeField] private GroundShake groundShake;

    [Tooltip("은신처 자기·거두기 혼잣말(NOM-01). 비우면 받지 않는다")]
    [SerializeField] private ShelterUser shelterUser;

    [Tooltip("깊은 곳 틈이 열리는 새벽 혼잣말 (END-01)")]
    [SerializeField] private DeepRift deepRift;

    [Tooltip("말을 띄울 기준(플레이어). 이 위치 위쪽에 띄운다")]
    [SerializeField] private Transform anchor;

    [SerializeField] private Text label;

    private readonly List<string> queued = new List<string>();
    private string current;
    private bool currentIsFirstFind;
    private float shownAt;
    private float duration;
    private Color baseColor;

    private void Awake()
    {
        baseColor = label.color;
    }

    private void OnEnable()
    {
        pickup.Full += ShowFull;
        if (firstFind != null)
        {
            firstFind.FirstFound += ShowFirstFound;
            firstFind.FirstCrafted += ShowFirstCrafted;
            firstFind.FirstPlaced += ShowFirstPlaced;
        }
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
            placer.Failed += Reply;
        }
        if (toolUse != null)
        {
            toolUse.ToolMissing += Reply;
        }
        if (held != null)
        {
            held.Ate += ShowAte;
            held.Healed += ShowHealed;
            held.HealRefused += ShowHealRefused;
        }
        if (fueler != null)
        {
            fueler.Fueled += Reply;
            fueler.Failed += Reply;
        }
        if (winter != null)
        {
            winter.DawnLineSpoken += SayDawnLine;
        }
        if (groundShake != null)
        {
            groundShake.Warned += Reply;
        }
        if (shelterUser != null)
        {
            shelterUser.Said += Say;
        }
        if (deepRift != null)
        {
            deepRift.Opened += SayDawnLine;
        }
        label.enabled = false;
    }

    private void OnDisable()
    {
        pickup.Full -= ShowFull;
        if (firstFind != null)
        {
            firstFind.FirstFound -= ShowFirstFound;
            firstFind.FirstCrafted -= ShowFirstCrafted;
            firstFind.FirstPlaced -= ShowFirstPlaced;
        }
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
            placer.Failed -= Reply;
        }
        if (toolUse != null)
        {
            toolUse.ToolMissing -= Reply;
        }
        if (held != null)
        {
            held.Ate -= ShowAte;
            held.Healed -= ShowHealed;
            held.HealRefused -= ShowHealRefused;
        }
        if (fueler != null)
        {
            fueler.Fueled -= Reply;
            fueler.Failed -= Reply;
        }
        if (winter != null)
        {
            winter.DawnLineSpoken -= SayDawnLine;
        }
        if (groundShake != null)
        {
            groundShake.Warned -= Reply;
        }
        if (shelterUser != null)
        {
            shelterUser.Said -= Say;
        }
        if (deepRift != null)
        {
            deepRift.Opened -= SayDawnLine;
        }
    }

    // 여정 새벽의 혼잣말(징조·이동·조용한 곳). 누른 것에 대한 대답이 아니라 차례를 기다린다
    private void SayDawnLine(string line)
    {
        Say(line, false);
    }

    private void ShowFirstFound(ItemData item)
    {
        Say(item.FirstFindLine, false);
    }

    // 처음 만든 것의 혼잣말(NOM-02 실). "완성!" 대답이 끊고 들어가므로 차례를 기다려 그 뒤에 뜬다
    private void ShowFirstCrafted(ItemData item)
    {
        Say(item.FirstCraftLine, false);
    }

    // 처음 놓은 시설의 혼잣말(NOM-03 베틀). 놓기 실패 등 대답과 겹치지 않게 차례를 기다린다
    private void ShowFirstPlaced(ItemData item)
    {
        Say(item.FirstPlaceLine, false);
    }

    private void ShowCrafted(RecipeData recipe)
    {
        string format = recipe.ResultCount > 1 ? craftingConfig.CraftedManyFormat : craftingConfig.CraftedFormat;
        Reply(string.Format(format, recipe.ResultCount, recipe.Result.DisplayName));
    }

    private void ShowAte(ItemData food, float amount)
    {
        Reply(string.Format(survivalConfig.AteFormat, Mathf.RoundToInt(amount)));
    }

    private void ShowHealed(ItemData bandage, float amount)
    {
        Reply(survivalConfig.HealedText);
    }

    private void ShowHealRefused()
    {
        Reply(survivalConfig.HealthFullText);
    }

    private void ShowFull()
    {
        Reply(config.FullMessage);
    }

    private void Reply(string text)
    {
        Say(text, true);
    }

    // interrupt = 방금 누른 것에 대한 대답이면 true(바로 끊고 들어감), 처음 얻은 말이면 false(차례 기다림)
    public void Say(string text, bool interrupt)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }
        if (label.enabled && text == current)
        {
            shownAt = Time.unscaledTime;
            return;
        }
        if (interrupt || !label.enabled)
        {
            // 처음 얻을 때의 말이 대답에 끊기면 맨 앞에 다시 세운다(한 번뿐인 말이라 놓치지 않게)
            if (interrupt && label.enabled && currentIsFirstFind)
            {
                queued.Insert(0, current);
            }
            Show(text, !interrupt);
            return;
        }
        if (queued.Contains(text))
        {
            return;
        }
        queued.Add(text);
        TrimQueue();
    }

    // 너무 많이 쌓인 말은 이미 상황이 지나간 말이라 가장 오래된 것부터 버린다
    private void TrimQueue()
    {
        while (queued.Count > speech.MaxQueued)
        {
            queued.RemoveAt(0);
        }
    }

    private void Show(string text, bool firstFind)
    {
        current = text;
        currentIsFirstFind = firstFind;
        label.text = text;
        label.enabled = true;
        shownAt = Time.unscaledTime;
        duration = speech.DurationFor(text);
    }

    private void LateUpdate()
    {
        if (!label.enabled)
        {
            return;
        }
        float elapsed = Time.unscaledTime - shownAt;
        if (elapsed >= duration)
        {
            label.enabled = false;
            current = null;
            if (queued.Count > 0)
            {
                string next = queued[0];
                queued.RemoveAt(0);
                Show(next, true);
            }
            return;
        }
        // 마지막 순간에는 흐려지며 사라진다
        Color color = baseColor;
        float left = duration - elapsed;
        color.a = baseColor.a * (speech.FadeSeconds > 0f ? Mathf.Clamp01(left / speech.FadeSeconds) : 1f);
        label.color = color;
        // 떠 있는 동안 조금씩 떠올라 "방금 한 말"로 보이게 한다
        float rise = speech.RiseCells * Mathf.Clamp01(elapsed / duration);
        Vector3 screen = worldCamera.WorldToScreenPoint(anchor.position + Vector3.up * (speech.HeightAbove + rise));
        label.rectTransform.position = screen;
    }
}
