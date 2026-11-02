using System.Collections.Generic;
using UnityEngine;

// 가방 창 오른쪽의 제작 목록 (세부 기획서 006 Q2). 가방 창과 같은 부모에 있어 Tab으로 함께 열린다.
// 열려 있는 동안 가방이 바뀔 때마다 모든 줄의 가진 수·가능 여부를 다시 그린다.
public class CraftingWindowUI : MonoBehaviour
{
    [SerializeField] private Crafter crafter;
    [SerializeField] private Inventory inventory;
    [SerializeField] private Transform list;

    [Tooltip("복제해서 쓰는 꺼진 줄 원본")]
    [SerializeField] private RecipeRowUI rowTemplate;

    private readonly List<RecipeRowUI> rows = new List<RecipeRowUI>();

    // 창이 처음 열릴 때 한 번 줄을 만든다
    private void Awake()
    {
        foreach (RecipeData recipe in crafter.Recipes)
        {
            RecipeRowUI row = Instantiate(rowTemplate, list);
            row.name = "Row_" + recipe.Result.Id;
            row.gameObject.SetActive(true);
            row.Setup(recipe, HandleCraft);
            rows.Add(row);
        }
    }

    private void OnEnable()
    {
        inventory.SlotChanged += HandleSlotChanged;
        RefreshAll();
    }

    private void OnDisable()
    {
        inventory.SlotChanged -= HandleSlotChanged;
    }

    private void HandleCraft(RecipeData recipe)
    {
        crafter.TryCraft(recipe);
    }

    private void HandleSlotChanged(int index)
    {
        RefreshAll();
    }

    private void RefreshAll()
    {
        foreach (RecipeRowUI row in rows)
        {
            row.Refresh(inventory, crafter.GetBlock(row.Recipe));
        }
    }
}
