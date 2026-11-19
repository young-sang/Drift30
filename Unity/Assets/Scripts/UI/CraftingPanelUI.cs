using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 화면 왼쪽에 항상 보이는 간단한 제작 목록 (세부 기획서 CRF-01).
// 줄마다 결과 아이콘·이름·재료(아이콘 + 가진/필요)·[만들기]. 재료가 모자라면 줄이 흐리고 모자란 수가 빨갛다.
// 인벤토리가 바뀔 때만 다시 그린다. 만들기는 Crafter에 맡긴다.
public class CraftingPanelUI : MonoBehaviour
{
    [SerializeField] private CraftingConfig config;
    [SerializeField] private Crafter crafter;
    [SerializeField] private Inventory inventory;
    [SerializeField] private RectTransform panel;

    [Tooltip("줄·단추 바탕 그림. 제작 목록 그림이 오기 전에는 Unity 기본 UI 그림")]
    [SerializeField] private Sprite rowSprite;
    [SerializeField] private Font font;

    [SerializeField] private Color rowColor = new Color(0.16f, 0.12f, 0.09f, 0.85f);
    [SerializeField] private Color buttonColor = new Color(0.55f, 0.42f, 0.28f, 1f);
    [SerializeField] private Color enoughColor = Color.white;
    [SerializeField] private Color lackColor = new Color(1f, 0.4f, 0.35f, 1f);

    [Tooltip("재료가 모자란 줄의 투명도")]
    [SerializeField] private float dimAlpha = 0.45f;

    private readonly List<RowView> rows = new List<RowView>();

    private sealed class RowView
    {
        public RecipeData Recipe;
        public CanvasGroup Group;
        public Button Button;
        public Text[] Counts;
    }

    private void Awake()
    {
        Build();
    }

    private void OnEnable()
    {
        inventory.Changed += HandleInventoryChanged;
        Refresh();
    }

    private void OnDisable()
    {
        inventory.Changed -= HandleInventoryChanged;
    }

    private void HandleInventoryChanged(int slot)
    {
        Refresh();
    }

    private void Build()
    {
        RecipeData[] recipes = config.HandRecipes;
        float height = recipes.Length * config.RowHeight + Mathf.Max(0, recipes.Length - 1) * config.RowSpacing;
        panel.anchorMin = panel.anchorMax = new Vector2(0f, 0.5f);
        panel.pivot = new Vector2(0f, 0.5f);
        panel.anchoredPosition = new Vector2(config.LeftMargin, 0f);
        panel.sizeDelta = new Vector2(config.PanelWidth, height);

        for (int i = 0; i < recipes.Length; i++)
        {
            rows.Add(BuildRow(recipes[i], i));
        }
    }

    private RowView BuildRow(RecipeData recipe, int index)
    {
        float h = config.RowHeight;
        RectTransform row = NewRect("Row_" + recipe.name, panel);
        row.anchorMin = new Vector2(0f, 1f);
        row.anchorMax = new Vector2(1f, 1f);
        row.pivot = new Vector2(0.5f, 1f);
        row.sizeDelta = new Vector2(0f, h);
        row.anchoredPosition = new Vector2(0f, -index * (h + config.RowSpacing));
        Image background = row.gameObject.AddComponent<Image>();
        Sliced(background, rowColor);
        CanvasGroup group = row.gameObject.AddComponent<CanvasGroup>();

        // 결과 아이콘
        Image icon = NewImage("Icon", row, new Vector2(6f, 6f), new Vector2(h - 12f, h - 12f));
        icon.sprite = recipe.Result.Icon;

        // 이름
        Text name = NewText("Name", row, Mathf.RoundToInt(h * 0.28f), TextAnchor.UpperLeft);
        RectTransform nameRect = name.rectTransform;
        nameRect.anchorMin = new Vector2(0f, 0.5f);
        nameRect.anchorMax = new Vector2(1f, 1f);
        nameRect.offsetMin = new Vector2(h, 0f);
        nameRect.offsetMax = new Vector2(-90f, -6f);
        name.text = recipe.Result.DisplayName;

        // 재료: 작은 아이콘 + 가진/필요
        float iconSize = h * 0.34f;
        var counts = new Text[recipe.Ingredients.Length];
        for (int i = 0; i < recipe.Ingredients.Length; i++)
        {
            float x = h + i * (iconSize + 46f);
            Image ingredientIcon = NewImage("Ingredient" + i, row, new Vector2(x, 6f), new Vector2(iconSize, iconSize));
            ingredientIcon.sprite = recipe.Ingredients[i].Item.Icon;
            Text count = NewText("Count" + i, row, Mathf.RoundToInt(h * 0.24f), TextAnchor.MiddleLeft);
            RectTransform countRect = count.rectTransform;
            countRect.anchorMin = countRect.anchorMax = new Vector2(0f, 0f);
            countRect.pivot = new Vector2(0f, 0f);
            countRect.anchoredPosition = new Vector2(x + iconSize + 2f, 6f);
            countRect.sizeDelta = new Vector2(44f, iconSize);
            counts[i] = count;
        }

        // [만들기]
        RectTransform buttonRect = NewRect("Craft", row);
        buttonRect.anchorMin = buttonRect.anchorMax = new Vector2(1f, 0.5f);
        buttonRect.pivot = new Vector2(1f, 0.5f);
        buttonRect.sizeDelta = new Vector2(80f, h * 0.55f);
        buttonRect.anchoredPosition = new Vector2(-8f, 0f);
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

        return new RowView { Recipe = recipe, Group = group, Button = button, Counts = counts };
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
                int have = inventory.CountOf(ingredients[i].Item);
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

    private Text NewText(string name, RectTransform parent, int size, TextAnchor anchor)
    {
        RectTransform rect = NewRect(name, parent);
        Text text = rect.gameObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.alignment = anchor;
        text.color = Color.white;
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
