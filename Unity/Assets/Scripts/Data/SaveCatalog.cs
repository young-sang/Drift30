using System;
using UnityEngine;

// 저장에 적는 이름(id)으로 아이템·프리팹을 다시 찾는 목록 (세부 기획서 SAV-01).
[CreateAssetMenu(fileName = "SaveCatalog", menuName = "Drift30/Save Catalog")]
public class SaveCatalog : ScriptableObject
{
    [Serializable]
    public struct PrefabEntry
    {
        public string Id;
        public GameObject Prefab;
    }

    [Tooltip("저장될 수 있는 모든 아이템. ItemData.Id로 찾는다")]
    [SerializeField] private ItemData[] items = new ItemData[0];

    [Tooltip("플레이어가 놓거나 자라서 생기는 프리팹 (제작대·모닥불·묘목·나무)")]
    [SerializeField] private PrefabEntry[] prefabs = new PrefabEntry[0];

    public ItemData FindItem(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return null;
        }
        foreach (ItemData item in items)
        {
            if (item != null && item.Id == id)
            {
                return item;
            }
        }
        Debug.LogWarning($"저장 목록에 없는 아이템: {id}");
        return null;
    }

    public GameObject FindPrefab(string id)
    {
        foreach (PrefabEntry entry in prefabs)
        {
            if (entry.Id == id)
            {
                return entry.Prefab;
            }
        }
        Debug.LogWarning($"저장 목록에 없는 프리팹: {id}");
        return null;
    }
}
