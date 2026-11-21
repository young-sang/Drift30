using System.Collections.Generic;
using UnityEngine;

// 저장할 월드 오브젝트 표시 (세부 기획서 SAV-01).
// 생성된 자원은 생성 순번(GeneratedIndex)으로, 플레이어가 놓거나 자라서 생긴 것은 프리팹 id로 다시 찾는다.
// 놓기 미리보기는 이 컴포넌트가 꺼져 있어 저장에서 빠진다.
public class SaveTag : MonoBehaviour
{
    private static readonly List<SaveTag> active = new List<SaveTag>();

    [Tooltip("놓인 것·자란 것을 다시 만들 때 쓰는 프리팹 id (SaveCatalog)")]
    [SerializeField] private string prefabId;

    public static IReadOnlyList<SaveTag> Active => active;
    public string PrefabId => prefabId;

    // 섬 생성이 놓은 자원이면 그 순번, 아니면 -1
    public int GeneratedIndex { get; set; } = -1;

    private void OnEnable()
    {
        active.Add(this);
    }

    private void OnDisable()
    {
        active.Remove(this);
    }
}
