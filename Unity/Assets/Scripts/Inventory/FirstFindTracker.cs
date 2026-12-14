using System;
using System.Collections.Generic;
using UnityEngine;

// 이번 판에서 처음 얻은 아이템을 기억한다 (세부 기획서 UX-01 R4).
// 줍기·뜯기로 처음 얻으면 FirstFound를 알리고(혼잣말은 UI가 띄움), 제작으로 얻은 것은 조용히 기억만 한다
// (제작은 "완성!"으로 이미 말하므로, 나중에 주워도 다시 말하지 않게).
// 목록은 저장에 남아서 이어하기 뒤에도 같은 말을 되풀이하지 않는다.
public class FirstFindTracker : MonoBehaviour
{
    [SerializeField] private PlayerPickup pickup;
    [SerializeField] private Crafter crafter;

    [Tooltip("처음 놓음 혼잣말(NOM-03 베틀). 비우면 받지 않는다")]
    [SerializeField] private PlayerPlacer placer;

    // 놓기는 얻기와 따로 센다(베틀은 만들 때 이미 "얻음"으로 기억되므로). 같은 목록에 이 앞붙이로 넣어 함께 저장한다
    private const string PlacedPrefix = "placed:";

    private readonly HashSet<string> found = new HashSet<string>();

    // 줍기·뜯기로 처음 얻었고, 그 아이템에 할 말이 있을 때
    public event Action<ItemData> FirstFound;

    // 제작으로 처음 얻었고, 처음 만들 때 할 말(firstCraftLine)이 있을 때 (NOM-02)
    public event Action<ItemData> FirstCrafted;

    // 처음 땅에 놓았고, 그 아이템에 처음 놓을 때 할 말(firstPlaceLine)이 있을 때 (NOM-03)
    public event Action<ItemData> FirstPlaced;

    public IEnumerable<string> Found => found;

    private void OnEnable()
    {
        pickup.PickedUp += HandlePickedUp;
        if (crafter != null)
        {
            crafter.Crafted += HandleCrafted;
        }
        if (placer != null)
        {
            placer.Placed += HandlePlaced;
        }
    }

    private void OnDisable()
    {
        pickup.PickedUp -= HandlePickedUp;
        if (crafter != null)
        {
            crafter.Crafted -= HandleCrafted;
        }
        if (placer != null)
        {
            placer.Placed -= HandlePlaced;
        }
    }

    // 이어하기: 저장된 목록으로 바꾼다
    public void Restore(IEnumerable<string> ids)
    {
        found.Clear();
        if (ids == null)
        {
            return;
        }
        foreach (string id in ids)
        {
            if (!string.IsNullOrEmpty(id))
            {
                found.Add(id);
            }
        }
    }

    private void HandlePickedUp(ItemData item, int count)
    {
        if (Mark(item) && !string.IsNullOrEmpty(item.FirstFindLine))
        {
            FirstFound?.Invoke(item);
        }
    }

    private void HandleCrafted(RecipeData recipe)
    {
        if (Mark(recipe.Result) && !string.IsNullOrEmpty(recipe.Result.FirstCraftLine))
        {
            FirstCrafted?.Invoke(recipe.Result);
        }
    }

    private void HandlePlaced(GameObject placed)
    {
        ItemData item = placer.LastPlacedItem;
        if (item == null || string.IsNullOrEmpty(item.FirstPlaceLine) || string.IsNullOrEmpty(item.Id))
        {
            return;
        }
        if (found.Add(PlacedPrefix + item.Id))
        {
            FirstPlaced?.Invoke(item);
        }
    }

    // 처음이면 기억하고 true
    private bool Mark(ItemData item)
    {
        return item != null && !string.IsNullOrEmpty(item.Id) && found.Add(item.Id);
    }
}
