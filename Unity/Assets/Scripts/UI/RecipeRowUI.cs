using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 제작 목록의 한 줄: 결과 아이콘·이름, 재료(아이콘 + 가진 수/필요 수), [만들기].
// 만들 수 없으면 줄을 흐리게 하고 모자란 재료 수를 빨갛게 한다 (세부 기획서 006).
public class RecipeRowUI : MonoBehaviour
{
    private struct IngredientView
    {
        public RecipeData.Ingredient Ingredient;
        public Text Label;
    }

    [SerializeField] private Image resultIcon;
    [SerializeField] private Text nameLabel;

    [Tooltip("조건이 맞지 않을 때 이유를 보이는 글자 (\"모닥불 근처에서\")")]
    [SerializeField] private Text conditionLabel;

    [SerializeField] private Transform ingredientContainer;

    [Tooltip("복제해서 쓰는 꺼진 재료 표시 원본 (자식에 Image, Text)")]
    [SerializeField] private GameObject ingredientTemplate;

    [SerializeField] private Button craftButton;
    [SerializeField] private CanvasGroup group;

    [SerializeField] private Color enoughColor = Color.white;
    [SerializeField] private Color missingColor = Color.red;

    [Tooltip("만들 수 없는 줄의 투명도")]
    [SerializeField] private float blockedAlpha = 0.45f;

    [SerializeField] private string needsCampfireText = "모닥불 근처에서";

    private readonly List<IngredientView> views = new List<IngredientView>();

    public RecipeData Recipe { get; private set; }

    public void Setup(RecipeData recipe, Action<RecipeData> onCraft)
    {
        Recipe = recipe;
        resultIcon.sprite = recipe.Result.Icon;
        nameLabel.text = recipe.ResultCount > 1
            ? recipe.Result.DisplayName + " ×" + recipe.ResultCount
            : recipe.Result.DisplayName;

        foreach (RecipeData.Ingredient ingredient in recipe.Ingredients)
        {
            GameObject view = Instantiate(ingredientTemplate, ingredientContainer);
            view.SetActive(true);
            view.GetComponentInChildren<Image>().sprite = ingredient.Item.Icon;
            views.Add(new IngredientView { Ingredient = ingredient, Label = view.GetComponentInChildren<Text>() });
        }
        craftButton.onClick.AddListener(() => onCraft(Recipe));
    }

    public void Refresh(Inventory inventory, CraftBlock block)
    {
        foreach (IngredientView view in views)
        {
            int have = inventory.GetCount(view.Ingredient.Item);
            view.Label.text = have + "/" + view.Ingredient.Count;
            view.Label.color = have >= view.Ingredient.Count ? enoughColor : missingColor;
        }

        // 가방이 찬 경우는 눌러 봐야 알 수 있게 막지 않는다. 누르면 "가방이 가득 찼다"가 뜬다
        bool blocked = block == CraftBlock.MissingMaterials || block == CraftBlock.NeedsCampfire;
        group.alpha = blocked ? blockedAlpha : 1f;
        craftButton.interactable = !blocked;
        conditionLabel.text = block == CraftBlock.NeedsCampfire ? needsCampfireText : string.Empty;
    }
}
