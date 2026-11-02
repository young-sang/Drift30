using System;
using UnityEngine;

// 제작법 하나 (GAME_SPEC 5-3, 5-7). 재료가 모두 있으면 결과물로 바뀐다.
[CreateAssetMenu(fileName = "Recipe_", menuName = "Drift30/Recipe Data")]
public class RecipeData : ScriptableObject
{
    [Serializable]
    public struct Ingredient
    {
        public ItemData Item;
        public int Count;
    }

    [SerializeField] private ItemData result;
    [SerializeField] private int resultCount = 1;
    [SerializeField] private Ingredient[] ingredients;

    [Tooltip("모닥불 근처에서만 만들 수 있음 (구운 열매)")]
    [SerializeField] private bool requiresCampfire;

    public ItemData Result => result;
    public int ResultCount => resultCount;
    public Ingredient[] Ingredients => ingredients;
    public bool RequiresCampfire => requiresCampfire;

    private void OnValidate()
    {
        resultCount = Mathf.Max(1, resultCount);
        if (ingredients == null)
        {
            return;
        }
        for (int i = 0; i < ingredients.Length; i++)
        {
            ingredients[i].Count = Mathf.Max(1, ingredients[i].Count);
        }
    }
}
