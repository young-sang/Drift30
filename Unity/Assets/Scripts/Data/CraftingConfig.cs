using UnityEngine;

// 화면 왼쪽 제작 목록 설정 (세부 기획서 CRF-01). 왼쪽 목록에는 간단한 제작법만 둔다.
// 복잡한 제작법은 나중에 제작대를 만들 때 따로 목록을 둔다.
[CreateAssetMenu(fileName = "CraftingConfig", menuName = "Drift30/Crafting Config")]
public class CraftingConfig : ScriptableObject
{
    [Tooltip("왼쪽 목록에 보일 제작법, 위에서부터 이 순서")]
    [SerializeField] private RecipeData[] handRecipes = new RecipeData[0];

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

    [Tooltip("{0} = 개수, {1} = 이름")]
    [SerializeField] private string craftedFormat = "+{0} {1}";

    public RecipeData[] HandRecipes => handRecipes;
    public float PanelWidth => panelWidth;
    public float RowHeight => rowHeight;
    public float RowSpacing => rowSpacing;
    public float ExpandSeconds => expandSeconds;
    public float LeftMargin => leftMargin;
    public string CraftButtonText => craftButtonText;
    public string CraftedFormat => craftedFormat;

    private void OnValidate()
    {
        panelWidth = Mathf.Max(120f, panelWidth);
        rowHeight = Mathf.Max(24f, rowHeight);
        rowSpacing = Mathf.Max(0f, rowSpacing);
        expandSeconds = Mathf.Max(0f, expandSeconds);
    }
}
