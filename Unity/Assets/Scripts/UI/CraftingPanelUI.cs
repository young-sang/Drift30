using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 화면 왼쪽에 항상 보이는 간단한 제작 목록 (세부 기획서 CRF-01).
// 평소에는 결과 아이콘만 있는 정사각 칸이 세로로 놓인다. 마우스를 올린 칸만 오른쪽으로 늘어나며
// 이름·재료(아이콘 + 가진/필요)·[만들기]가 나타난다. 재료가 모자라면 칸이 흐리고 모자란 수가 빨갛다.
// 인벤토리가 바뀔 때만 숫자를 다시 그린다. 만들기는 Crafter에 맡긴다.
// 제작대 창(CRF-04)도 같은 줄을 쓴다: 제작대 목록 + 항상 펼친 모양으로 두면 창 안에 그대로 놓인다.
public class CraftingPanelUI : MonoBehaviour
{
    public enum RecipeSource
    {
        Hand,
        Workbench,
        // 베틀 창 (NOM-03). 씬에 저장된 숫자가 바뀌지 않게 맨 끝에 더한다
        Loom,
    }

    [SerializeField] private CraftingConfig config;

    [Tooltip("어느 제작법 목록을 보일지. 왼쪽 목록 = Hand, 제작대 창 = Workbench, 베틀 창 = Loom")]
    [SerializeField] private RecipeSource source = RecipeSource.Hand;

    [Tooltip("켜면 마우스를 올리지 않아도 모든 줄이 펼쳐져 있고, 칸 위치는 바꾸지 않는다 (제작대 창 안)")]
    [SerializeField] private bool alwaysExpanded;
    [SerializeField] private Crafter crafter;
    [SerializeField] private Inventory inventory;
    [SerializeField] private RectTransform panel;

    [Tooltip("커서에 든 재료가 바뀌어도 다시 그린다 (FOD-01)")]
    [SerializeField] private HeldItem held;

    [Tooltip("제작 줄과 단추에 사용하는 9-slice 바탕 그림")]
    [SerializeField] private Sprite rowSprite;
    [SerializeField] private Font font;

    [SerializeField] private Color rowColor = new Color(0.16f, 0.12f, 0.09f, 0.85f);
    [SerializeField] private Color buttonColor = new Color(0.55f, 0.42f, 0.28f, 1f);
    [SerializeField] private Color enoughColor = Color.white;
    [SerializeField] private Color lackColor = new Color(1f, 0.4f, 0.35f, 1f);

    [Tooltip("재료가 모자란 줄의 투명도")]
    [SerializeField] private float dimAlpha = 0.45f;

    // [만들기] 단추 크기·오른쪽 틈. 재료 줄은 단추 왼쪽까지만 쓴다
    private const float ButtonWidth = 80f;
    private const float ButtonRightMargin = 12f;
    // 재료 줄 끝과 단추 사이 틈
    private const float ButtonGap = 6f;
    // 재료 하나(아이콘 오른쪽)의 가진/필요 숫자 칸 폭
    private const float CountWidth = 44f;

    private readonly List<RowView> rows = new List<RowView>();

    private sealed class RowView
    {
        public RecipeData Recipe;
        public RectTransform Rect;
        public CanvasGroup Group;
        public CanvasGroup Details;
        public Button Button;
        public Text[] Counts;
        public bool Hovered;
        // 펼쳤을 때의 높이. 재료가 단추 왼쪽 폭을 넘으면 접힌 높이보다 길다
        public float ExpandedHeight;
    }

    // 마우스가 칸에 들어오고 나가는 것만 알려 준다
    private sealed class RowHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [System.NonSerialized] public RowView View;

        public void OnPointerEnter(PointerEventData eventData)
        {
            View.Hovered = true;
            // 아래로 길어진 칸이 다음 칸 위에 그려지게 맨 뒤 형제로 옮긴다 (손 목록)
            View.Rect.SetAsLastSibling();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            View.Hovered = false;
        }
    }

    private void Awake()
    {
        Build();
    }

    private void OnEnable()
    {
        inventory.Changed += HandleInventoryChanged;
        if (held != null)
        {
            held.Changed += Refresh;
        }
        Refresh();
    }

    private void OnDisable()
    {
        inventory.Changed -= HandleInventoryChanged;
        if (held != null)
        {
            held.Changed -= Refresh;
        }
    }

    private void HandleInventoryChanged(int slot)
    {
        Refresh();
    }

    private void Update()
    {
        if (alwaysExpanded)
        {
            return;
        }
        // 접힌 크기(정사각)와 펼친 크기 사이를 짧게 오간다. 게임 배속과 상관없이 같은 빠르기로.
        // 재료가 넘치는 칸은 펼칠 때 아래로도 길어져 다음 칸 위에 겹친다(접힌 목록 자리는 그대로)
        float step = config.ExpandSeconds > 0f ? Time.unscaledDeltaTime / config.ExpandSeconds : 1f;
        foreach (RowView row in rows)
        {
            float target = row.Hovered ? 1f : 0f;
            float t = Mathf.MoveTowards(row.Details.alpha, target, step);
            row.Details.alpha = t;
            row.Details.interactable = row.Details.blocksRaycasts = row.Hovered;
            float eased = Mathf.SmoothStep(0f, 1f, t);
            row.Rect.sizeDelta = new Vector2(Mathf.Lerp(config.RowHeight, config.PanelWidth, eased),
                Mathf.Lerp(config.RowHeight, row.ExpandedHeight, eased));
        }
    }

    private void Build()
    {
        RecipeData[] recipes = Recipes(config, source);
        float height = ListHeight(config, source, alwaysExpanded);
        if (alwaysExpanded)
        {
            // 자리는 감싸는 창이 정한다. 크기만 펼친 폭으로
            panel.sizeDelta = new Vector2(config.PanelWidth, height);
        }
        else
        {
            panel.anchorMin = panel.anchorMax = new Vector2(0f, 0.5f);
            panel.pivot = new Vector2(0f, 0.5f);
            panel.anchoredPosition = new Vector2(config.LeftMargin, 0f);
            panel.sizeDelta = new Vector2(config.RowHeight, height);
        }

        float top = 0f;
        for (int i = 0; i < recipes.Length; i++)
        {
            RowView view = BuildRow(recipes[i], top);
            top += RowHeightOf(config, recipes[i], alwaysExpanded) + config.RowSpacing;
            if (alwaysExpanded)
            {
                view.Rect.sizeDelta = new Vector2(config.PanelWidth, view.Rect.sizeDelta.y);
                view.Details.alpha = 1f;
                view.Details.interactable = view.Details.blocksRaycasts = true;
            }
            rows.Add(view);
        }
    }

    public static RecipeData[] Recipes(CraftingConfig config, RecipeSource source)
    {
        return config.RecipesFor(source);
    }

    private static float IngredientIconSize(CraftingConfig config)
    {
        return config.RowHeight * 0.34f;
    }

    // 재료 하나가 차지하는 가로 간격 (아이콘 + 숫자)
    private static float IngredientStep(CraftingConfig config)
    {
        return IngredientIconSize(config) + 2f + CountWidth;
    }

    // 한 줄에 놓는 재료 수. 재료 칸이 [만들기] 단추와 겹치지 않는 만큼만 놓고,
    // 넘어가는 재료는 다음 줄로 내려가며 그 칸만 아래로 길어진다 (NOM-04).
    // wrap = false는 접힌 손 목록 칸(정사각, CRF-01)의 높이를 잴 때만 쓴다. 펼친 내용은 늘 줄바꿈한다
    private static int IngredientsPerLine(CraftingConfig config, bool wrap)
    {
        if (!wrap)
        {
            return int.MaxValue;
        }
        float room = config.PanelWidth - config.RowHeight - ButtonRightMargin - ButtonWidth - ButtonGap;
        return Mathf.Max(1, Mathf.FloorToInt(room / IngredientStep(config)));
    }

    // 재료 한 줄의 높이 (재료 아이콘 + 위아래 틈)
    private static float IngredientLineHeight(CraftingConfig config)
    {
        return IngredientIconSize(config) + 8f;
    }

    // 칸 하나의 높이. 재료가 한 줄을 넘으면 넘는 줄만큼 아래로 길어진다
    public static float RowHeightOf(CraftingConfig config, RecipeData recipe, bool wrap)
    {
        int perLine = IngredientsPerLine(config, wrap);
        int lines = Mathf.Max(1, Mathf.CeilToInt(recipe.Ingredients.Length / (float)perLine));
        return config.RowHeight + (lines - 1) * IngredientLineHeight(config);
    }

    // 목록 전체 높이 (제작대·베틀 창이 크기를 정할 때도 쓴다). wrap = 항상 펼친 창인지
    public static float ListHeight(CraftingConfig config, RecipeSource source, bool wrap = true)
    {
        RecipeData[] recipes = Recipes(config, source);
        float height = Mathf.Max(0, recipes.Length - 1) * config.RowSpacing;
        foreach (RecipeData recipe in recipes)
        {
            height += RowHeightOf(config, recipe, wrap);
        }
        return height;
    }

    private RowView BuildRow(RecipeData recipe, float top)
    {
        float h = config.RowHeight;
        // 펼친 높이. 위쪽 h 만큼은 보통 칸과 똑같이 놓고, 넘친 재료 줄만 그 아래에 붙인다.
        // 내용은 위를 기준으로 놓아 칸 높이가 바뀌어도(손 목록 펼침) 자리가 그대로다
        float expandedHeight = RowHeightOf(config, recipe, true);
        float rowHeight = alwaysExpanded ? expandedHeight : h;
        RectTransform row = NewRect("Row_" + recipe.name, panel);
        row.anchorMin = row.anchorMax = new Vector2(0f, 1f);
        row.pivot = new Vector2(0f, 1f);
        row.sizeDelta = new Vector2(h, rowHeight);
        row.anchoredPosition = new Vector2(0f, -top);
        Image background = row.gameObject.AddComponent<Image>();
        Sliced(background, rowColor);
        // 마우스 올림을 받으려면 바탕이 레이캐스트 대상이어야 한다
        background.raycastTarget = true;
        // 접혀 있는 동안 펼친 내용이 칸 밖으로 보이지 않게 자른다
        row.gameObject.AddComponent<RectMask2D>();
        CanvasGroup group = row.gameObject.AddComponent<CanvasGroup>();

        // 결과 아이콘: 접힌 칸에서도 보이는 유일한 내용
        Image icon = NewImageTop("Icon", row, new Vector2(8f, 8f), new Vector2(h - 16f, h - 16f));
        icon.sprite = recipe.Result.Icon;

        // 펼쳤을 때만 보이는 내용
        RectTransform detailsRect = NewRect("Details", row);
        detailsRect.anchorMin = new Vector2(0f, 0f);
        detailsRect.anchorMax = new Vector2(0f, 1f);
        detailsRect.pivot = new Vector2(0f, 0.5f);
        detailsRect.anchoredPosition = new Vector2(h, 0f);
        detailsRect.sizeDelta = new Vector2(config.PanelWidth - h, 0f);
        CanvasGroup details = detailsRect.gameObject.AddComponent<CanvasGroup>();
        details.alpha = 0f;
        details.interactable = details.blocksRaycasts = false;

        Text name = NewText("Name", detailsRect, Mathf.RoundToInt(h * 0.28f), TextAnchor.UpperLeft);
        RectTransform nameRect = name.rectTransform;
        nameRect.anchorMin = new Vector2(0f, 1f);
        nameRect.anchorMax = new Vector2(1f, 1f);
        nameRect.offsetMin = new Vector2(0f, -h * 0.5f);
        nameRect.offsetMax = new Vector2(-96f, -9f);
        name.text = recipe.Result.DisplayName;

        float iconSize = IngredientIconSize(config);
        int perLine = IngredientsPerLine(config, true);
        var counts = new Text[recipe.Ingredients.Length];
        for (int i = 0; i < recipe.Ingredients.Length; i++)
        {
            float x = (i % perLine) * IngredientStep(config);
            // 위에서부터 잰 거리. 첫 줄은 보통 칸의 바닥 8px 위, 다음 줄은 그 아래
            float y = h - 8f - iconSize + (i / perLine) * IngredientLineHeight(config);
            Image ingredientIcon = NewImageTop("Ingredient" + i, detailsRect, new Vector2(x, y), new Vector2(iconSize, iconSize));
            ingredientIcon.sprite = recipe.Ingredients[i].Item.Icon;
            Text count = NewText("Count" + i, detailsRect, Mathf.RoundToInt(h * 0.24f), TextAnchor.MiddleLeft);
            RectTransform countRect = count.rectTransform;
            countRect.anchorMin = countRect.anchorMax = new Vector2(0f, 1f);
            countRect.pivot = new Vector2(0f, 1f);
            countRect.anchoredPosition = new Vector2(x + iconSize + 2f, -y);
            countRect.sizeDelta = new Vector2(CountWidth, iconSize);
            counts[i] = count;
        }

        RectTransform buttonRect = NewRect("Craft", detailsRect);
        // 위쪽 h 칸의 세로 가운데 (길어진 칸에서도 보통 칸과 같은 자리)
        buttonRect.anchorMin = buttonRect.anchorMax = new Vector2(1f, 1f);
        buttonRect.pivot = new Vector2(1f, 0.5f);
        buttonRect.sizeDelta = new Vector2(ButtonWidth, h * 0.55f);
        buttonRect.anchoredPosition = new Vector2(-ButtonRightMargin, -h * 0.5f);
        Image buttonImage = buttonRect.gameObject.AddComponent<Image>();
        Sliced(buttonImage, buttonColor);
        Button button = buttonRect.gameObject.AddComponent<Button>();
        button.targetGraphic = buttonImage;
        Text label = NewText("Label", buttonRect, Mathf.RoundToInt(h * 0.24f), TextAnchor.MiddleCenter);
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
        label.text = config.CraftButtonText;
        button.onClick.AddListener(() => crafter.TryCraft(recipe));

        var view = new RowView { Recipe = recipe, Rect = row, Group = group, Details = details, Button = button, Counts = counts, ExpandedHeight = expandedHeight };
        row.gameObject.AddComponent<RowHover>().View = view;
        return view;
    }

    private void Refresh()
    {
        foreach (RowView row in rows)
        {
            bool enough = crafter.HasIngredients(row.Recipe);
            row.Group.alpha = enough ? 1f : dimAlpha;
            row.Button.interactable = enough;
            RecipeData.Ingredient[] ingredients = row.Recipe.Ingredients;
            for (int i = 0; i < ingredients.Length; i++)
            {
                int have = crafter.CountOf(ingredients[i].Item);
                row.Counts[i].text = have + "/" + ingredients[i].Count;
                row.Counts[i].color = have >= ingredients[i].Count ? enoughColor : lackColor;
            }
        }
    }

    private void Sliced(Image image, Color color)
    {
        image.sprite = rowSprite;
        image.type = rowSprite != null ? Image.Type.Sliced : Image.Type.Simple;
        image.color = color;
    }

    private Image NewImage(string name, RectTransform parent, Vector2 bottomLeft, Vector2 size)
    {
        RectTransform rect = NewRect(name, parent);
        rect.anchorMin = rect.anchorMax = Vector2.zero;
        rect.pivot = Vector2.zero;
        rect.anchoredPosition = bottomLeft;
        rect.sizeDelta = size;
        Image image = rect.gameObject.AddComponent<Image>();
        image.preserveAspect = true;
        image.raycastTarget = false;
        return image;
    }

    // 위 왼쪽 기준으로 놓는 그림. topLeft.y = 위에서 잰 거리
    private Image NewImageTop(string name, RectTransform parent, Vector2 topLeft, Vector2 size)
    {
        Image image = NewImage(name, parent, Vector2.zero, size);
        RectTransform rect = image.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(topLeft.x, -topLeft.y);
        return image;
    }

    private Text NewText(string name, RectTransform parent, int size, TextAnchor anchor)
    {
        RectTransform rect = NewRect(name, parent);
        Text text = rect.gameObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.alignment = anchor;
        text.color = enoughColor;
        text.raycastTarget = false;
        Outline outline = rect.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
        return text;
    }

    private static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }
}
