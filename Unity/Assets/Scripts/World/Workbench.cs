using System.Collections.Generic;
using UnityEngine;

// 땅에 놓인 제작대 하나 (세부 기획서 CRF-04). 켜진 제작대는 정적 목록에 들어가고, WorkbenchUser가 가장 가까운 것을 찾는다.
// 놓기·저장으로 새로 생겨도 프리팹에 붙어 있으므로 따로 등록할 필요가 없다.
// 베틀(NOM-03)도 같은 컴포넌트를 쓰고 source만 다르다. E·창·[E] 안내 로직을 그대로 함께 쓰기 위해서다.
public class Workbench : MonoBehaviour
{
    private static readonly List<Workbench> active = new List<Workbench>();

    public static IReadOnlyList<Workbench> Active => active;

    [Tooltip("E로 열 창의 제작법 목록. 제작대 = Workbench, 베틀 = Loom")]
    [SerializeField] private CraftingPanelUI.RecipeSource source = CraftingPanelUI.RecipeSource.Workbench;

    [Tooltip("[E] 안내가 뜨는 높이 (발밑 기준, 유닛). 제작대 그림 꼭대기 조금 위")]
    [SerializeField] private float promptHeight = 1.3f;

    public CraftingPanelUI.RecipeSource Source => source;
    public Vector3 PromptPoint => transform.position + Vector3.up * promptHeight;

    private void OnEnable()
    {
        active.Add(this);
    }

    private void OnDisable()
    {
        active.Remove(this);
    }
}
