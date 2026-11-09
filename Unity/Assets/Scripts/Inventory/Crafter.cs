using System;
using System.Collections.Generic;
using UnityEngine;

// 만들 수 없는 이유. 목록 표시와 실패 문구가 같은 판단을 쓰게 한다
public enum CraftBlock
{
    None,
    NeedsCampfire,
    MissingMaterials,
    NoRoom
}

// 제작법 목록을 갖고, 재료·조건·자리를 확인해 가방에서 재료를 결과물로 바꾼다 (GAME_SPEC 5-3). 제작은 즉시 끝난다 (세부 기획서 006 Q4).
public class Crafter : MonoBehaviour
{
    [SerializeField] private Inventory inventory;

    [Tooltip("제작 목록에 보이는 순서")]
    [SerializeField] private RecipeData[] recipes;

    public event Action<RecipeData> Crafted;
    public event Action<RecipeData, CraftBlock> CraftFailed;

    public IReadOnlyList<RecipeData> Recipes => recipes;

    // 구조 엔딩 화면의 "제작 N회" (GAME_SPEC 5-6). 저장에 들어간다
    public int CraftCount { get; private set; }

    public void SetCraftCount(int count)
    {
        CraftCount = Mathf.Max(0, count);
    }

    // 007에서 모닥불 근처 판정이 이 값을 바꾼다. 그 전에는 구운 열매를 만들 수 없다
    public bool IsNearCampfire { get; set; }

    public CraftBlock GetBlock(RecipeData recipe)
    {
        if (recipe.RequiresCampfire && !IsNearCampfire)
        {
            return CraftBlock.NeedsCampfire;
        }
        foreach (RecipeData.Ingredient ingredient in recipe.Ingredients)
        {
            if (inventory.GetCount(ingredient.Item) < ingredient.Count)
            {
                return CraftBlock.MissingMaterials;
            }
        }
        if (!inventory.HasRoomAfterExchange(recipe.Ingredients, recipe.Result, recipe.ResultCount))
        {
            return CraftBlock.NoRoom;
        }
        return CraftBlock.None;
    }

    public bool TryCraft(RecipeData recipe)
    {
        CraftBlock block = GetBlock(recipe);
        if (block != CraftBlock.None || !inventory.TryExchange(recipe.Ingredients, recipe.Result, recipe.ResultCount))
        {
            CraftFailed?.Invoke(recipe, block == CraftBlock.None ? CraftBlock.NoRoom : block);
            return false;
        }
        CraftCount++;
        Crafted?.Invoke(recipe);
        return true;
    }
}
