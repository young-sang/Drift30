using System;
using UnityEngine;

// 제작법 하나 (세부 기획서 CRF-01, GAME_SPEC 5-3). 무엇을 몇 개 써서 무엇을 몇 개 만드는지만 가진다.
[CreateAssetMenu(fileName = "Recipe", menuName = "Drift30/Recipe Data")]
public class RecipeData : ScriptableObject
{
    [Serializable]
    public struct Ingredient
    {
        public ItemData Item;
        public int Count;
    }

    [SerializeField] private ItemData result;

    [Tooltip("한 번에 만들어지는 개수")]
    [SerializeField] private int resultCount = 1;

    [Tooltip("재료. CRF-01 돌도끼: 나뭇가지 2 + 조약돌 1, 곡괭이: 나뭇가지 2 + 조약돌 2")]
    [SerializeField] private Ingredient[] ingredients = new Ingredient[0];

    [Tooltip("땅에 놓는 제작법이면 놓을 프리팹 (CRF-02 제작대). 있으면 결과를 인벤토리에 넣지 않고 놓기로 들어간다. 결과 아이템은 이름·아이콘에만 쓴다")]
    [SerializeField] private GameObject placePrefab;

    public ItemData Result => result;
    public GameObject PlacePrefab => placePrefab;
    public bool IsPlaceable => placePrefab != null;
    public int ResultCount => resultCount;
    public Ingredient[] Ingredients => ingredients;

    private void OnValidate()
    {
        resultCount = Mathf.Max(1, resultCount);
        for (int i = 0; i < ingredients.Length; i++)
        {
            ingredients[i].Count = Mathf.Max(1, ingredients[i].Count);
        }
    }
}
