using System.Collections.Generic;
using UnityEngine;

// 땅에 놓인 제작대 하나 (세부 기획서 CRF-04). 켜진 제작대는 정적 목록에 들어가고, WorkbenchUser가 가장 가까운 것을 찾는다.
// 놓기·저장으로 새로 생겨도 프리팹에 붙어 있으므로 따로 등록할 필요가 없다.
public class Workbench : MonoBehaviour
{
    private static readonly List<Workbench> active = new List<Workbench>();

    public static IReadOnlyList<Workbench> Active => active;

    [Tooltip("[E] 안내가 뜨는 높이 (발밑 기준, 유닛). 제작대 그림 꼭대기 조금 위")]
    [SerializeField] private float promptHeight = 1.3f;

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
