using System;
using UnityEngine;

// 제작법대로 인벤토리 재료를 빼고 결과를 넣는다 (세부 기획서 CRF-01).
// 재료가 모두 있을 때만, 결과가 인벤토리에 들어갈 때만 만든다. 걸리는 시간 없이 바로 만든다.
public class Crafter : MonoBehaviour
{
    [SerializeField] private Inventory inventory;

    [Tooltip("땅에 놓는 제작법(제작대 등)을 넘길 곳 (CRF-02)")]
    [SerializeField] private PlayerPlacer placer;

    [Tooltip("커서에 든 재료도 센다 (FOD-01)")]
    [SerializeField] private HeldItem held;

    public event Action<RecipeData> Crafted;

    // 재료는 있는데 결과를 넣을 자리가 없을 때
    public event Action Full;

    public bool HasIngredients(RecipeData recipe)
    {
        foreach (RecipeData.Ingredient ingredient in recipe.Ingredients)
        {
            if (CountOf(ingredient.Item) < ingredient.Count)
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
        // 놓는 제작법은 재료를 아직 빼지 않고 자리 고르기로 넘긴다. 실제로 놓일 때 TryConsume으로 뺀다 (CRF-02 Q2-1)
        if (recipe.IsPlaceable)
        {
            return placer != null && placer.Begin(recipe);
        }
        if (!ReturnHeldIngredient(recipe))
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

    // 놓는 순간 재료를 뺀다. 그사이 재료가 없어졌으면 놓지 않는다
    public bool TryConsume(RecipeData recipe)
    {
        if (recipe == null || !HasIngredients(recipe) || !ReturnHeldIngredient(recipe))
        {
            return false;
        }
        foreach (RecipeData.Ingredient ingredient in recipe.Ingredients)
        {
            inventory.TryRemove(ingredient.Item, ingredient.Count);
        }
        Crafted?.Invoke(recipe);
        return true;
    }

    // 재료 개수 = 인벤토리 + 커서에 든 몫
    public int CountOf(ItemData item)
    {
        return inventory.CountOf(item) + (held != null ? held.CountOf(item) : 0);
    }

    // 커서에 든 것이 재료면 먼저 인벤토리로 되돌려, 빼는 일은 인벤토리에서만 하게 한다
    private bool ReturnHeldIngredient(RecipeData recipe)
    {
        if (held == null || !held.HasItem)
        {
            return true;
        }
        foreach (RecipeData.Ingredient ingredient in recipe.Ingredients)
        {
            if (ingredient.Item == held.Item)
            {
                return held.ReturnToOrigin();
            }
        }
        return true;
    }
}
