using System;
using UnityEngine;

// 제작법대로 인벤토리 재료를 빼고 결과를 넣는다 (세부 기획서 CRF-01).
// 재료가 모두 있을 때만, 결과가 인벤토리에 들어갈 때만 만든다. 걸리는 시간 없이 바로 만든다.
public class Crafter : MonoBehaviour
{
    [SerializeField] private Inventory inventory;

    public event Action<RecipeData> Crafted;

    // 재료는 있는데 결과를 넣을 자리가 없을 때
    public event Action Full;

    public bool HasIngredients(RecipeData recipe)
    {
        foreach (RecipeData.Ingredient ingredient in recipe.Ingredients)
        {
            if (inventory.CountOf(ingredient.Item) < ingredient.Count)
            {
                return false;
            }
        }
        return true;
    }

    public bool TryCraft(RecipeData recipe)
    {
        if (recipe == null || recipe.Result == null || !HasIngredients(recipe))
        {
            return false;
        }
        // 재료를 빼면 칸이 비어 결과가 들어갈 수 있으므로, 먼저 빼 보고 안 들어가면 되돌린다
        foreach (RecipeData.Ingredient ingredient in recipe.Ingredients)
        {
            inventory.TryRemove(ingredient.Item, ingredient.Count);
        }
        if (!inventory.TryAdd(recipe.Result, recipe.ResultCount))
        {
            foreach (RecipeData.Ingredient ingredient in recipe.Ingredients)
            {
                inventory.TryAdd(ingredient.Item, ingredient.Count);
            }
            Full?.Invoke();
            return false;
        }
        Crafted?.Invoke(recipe);
        return true;
    }
}
