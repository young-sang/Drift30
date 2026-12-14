using UnityEngine;

// 화면 왼쪽 제작 목록 설정 (세부 기획서 CRF-01). 왼쪽 목록에는 간단한 제작법만 둔다.
// 복잡한 제작법은 나중에 제작대를 만들 때 따로 목록을 둔다.
[CreateAssetMenu(fileName = "CraftingConfig", menuName = "Drift30/Crafting Config")]
public class CraftingConfig : ScriptableObject
{
    [Tooltip("왼쪽 목록에 보일 제작법, 위에서부터 이 순서")]
    [SerializeField] private RecipeData[] handRecipes = new RecipeData[0];

    [Header("제작대 (CRF-04)")]
    [Tooltip("제작대 창에 보일 제작법, 위에서부터 이 순서. 왼쪽 목록에는 보이지 않는다")]
    [SerializeField] private RecipeData[] workbenchRecipes = new RecipeData[0];

    [Tooltip("제작대 창을 열 수 있는 거리 (칸, 플레이어와 제작대 가운데 사이). 멀어지면 창이 닫힌다. CRF-04: 2")]
    [SerializeField] private float workbenchReach = 2f;

    [SerializeField] private string workbenchTitle = "제작대";

    [Header("베틀 (NOM-03)")]
    [Tooltip("베틀 창에 보일 제작법, 위에서부터 이 순서. 베틀 창에서만 만든다 (천)")]
    [SerializeField] private RecipeData[] loomRecipes = new RecipeData[0];

    [Tooltip("베틀 창을 열 수 있는 거리 (칸). NOM-03: 2 (제작대와 같음)")]
    [SerializeField] private float loomReach = 2f;

    [SerializeField] private string loomTitle = "베틀";

    [Tooltip("가까운 제작대 위에 뜨는 안내")]
    [SerializeField] private string workbenchPrompt = "E";

    [Header("제작대·베틀 창 자리 (1920×1080 기준 픽셀, NOM-03 사용자 결정: 화면 오른쪽 가운데)")]
    [Tooltip("창 오른쪽 끝과 화면 오른쪽 끝 사이")]
    [SerializeField] private float stationWindowRightMargin = 24f;

    [Tooltip("화면 위에서 비워 둘 높이. 오른쪽 위 시계·배고픔·체력 HUD를 가리지 않게")]
    [SerializeField] private float stationWindowTopReserve = 170f;

    [Tooltip("화면 아래에서 비워 둘 높이. 인벤토리 줄을 가리지 않게. 창이 이 사이에 안 들어가면 줄여서 넣는다")]
    [SerializeField] private float stationWindowBottomReserve = 130f;

    [Header("화면 (1920×1080 기준 픽셀)")]
    [Tooltip("마우스를 올려 펼쳤을 때 칸 폭. 접혀 있을 때는 줄 높이와 같은 정사각. CRF-01: 320")]
    [SerializeField] private float panelWidth = 320f;

    [Tooltip("줄 높이. 인벤토리 칸과 맞춤. CRF-01: 72")]
    [SerializeField] private float rowHeight = 72f;

    [SerializeField] private float rowSpacing = 6f;

    [Tooltip("칸이 펼쳐지고 접히는 데 걸리는 시간 (초)")]
    [SerializeField] private float expandSeconds = 0.12f;

    [Tooltip("화면 왼쪽 끝에서 띄우는 거리")]
    [SerializeField] private float leftMargin = 24f;

    [Header("문구")]
    [SerializeField] private string craftButtonText = "만들기";

    [Tooltip("하나 만들었을 때 혼잣말 (UX-01). {0} = 개수, {1} = 이름")]
    [SerializeField] private string craftedFormat = "{1} 완성!";

    [Tooltip("2개 이상 만들었을 때 혼잣말 (UX-01). {0} = 개수, {1} = 이름")]
    [SerializeField] private string craftedManyFormat = "{1} {0}개 완성!";

    public RecipeData[] HandRecipes => handRecipes;
    public RecipeData[] WorkbenchRecipes => workbenchRecipes;
    public float WorkbenchReach => workbenchReach;
    public RecipeData[] LoomRecipes => loomRecipes;

    // 시설 종류별 제작법 목록·거리·창 제목. 제작대 창과 베틀 창이 같은 코드를 쓰게 한곳에서 고른다 (NOM-03)
    public RecipeData[] RecipesFor(CraftingPanelUI.RecipeSource source)
    {
        switch (source)
        {
            case CraftingPanelUI.RecipeSource.Workbench: return workbenchRecipes;
            case CraftingPanelUI.RecipeSource.Loom: return loomRecipes;
            default: return handRecipes;
        }
    }

    public float ReachFor(CraftingPanelUI.RecipeSource source)
    {
        return source == CraftingPanelUI.RecipeSource.Loom ? loomReach : workbenchReach;
    }

    public string TitleFor(CraftingPanelUI.RecipeSource source)
    {
        return source == CraftingPanelUI.RecipeSource.Loom ? loomTitle : workbenchTitle;
    }
    public string WorkbenchTitle => workbenchTitle;
    public string WorkbenchPrompt => workbenchPrompt;
    public float StationWindowRightMargin => stationWindowRightMargin;
    public float StationWindowTopReserve => stationWindowTopReserve;
    public float StationWindowBottomReserve => stationWindowBottomReserve;
    public float PanelWidth => panelWidth;
    public float RowHeight => rowHeight;
    public float RowSpacing => rowSpacing;
    public float ExpandSeconds => expandSeconds;
    public float LeftMargin => leftMargin;
    public string CraftButtonText => craftButtonText;
    public string CraftedFormat => craftedFormat;
    public string CraftedManyFormat => craftedManyFormat;

    private void OnValidate()
    {
        panelWidth = Mathf.Max(120f, panelWidth);
        rowHeight = Mathf.Max(24f, rowHeight);
        rowSpacing = Mathf.Max(0f, rowSpacing);
        expandSeconds = Mathf.Max(0f, expandSeconds);
        workbenchReach = Mathf.Max(0.5f, workbenchReach);
        loomReach = Mathf.Max(0.5f, loomReach);
        stationWindowRightMargin = Mathf.Max(0f, stationWindowRightMargin);
        stationWindowTopReserve = Mathf.Max(0f, stationWindowTopReserve);
        stationWindowBottomReserve = Mathf.Max(0f, stationWindowBottomReserve);
    }
}
