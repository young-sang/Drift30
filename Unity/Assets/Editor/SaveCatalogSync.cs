using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

// SaveCatalog를 프로젝트의 실제 에셋으로 자동으로 채운다.
// 이유: 새 ItemData나 놓을 수 있는 프리팹을 만들고 카탈로그에 넣는 걸 잊으면
// 저장 → 불러오기 때 그 아이템이 경고 한 줄만 남기고 사라진다. 아이템 종류가 늘어날수록 잊기 쉽다.
// - items: 프로젝트의 모든 ItemData (경로 순)
// - prefabs: SaveTag의 prefabId가 비어 있지 않은 모든 프리팹
// id가 비었거나 겹치면 콘솔에 에러로 알린다.
public class SaveCatalogSync : AssetPostprocessor
{
    private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
    {
        // .asset(ItemData)·.prefab(SaveTag)이 바뀐 경우만 다시 맞춘다.
        // delayCall로 미루면 Unity 창에 포커스가 없을 때 실행되지 않아 여기서 바로 맞춘다.
        // 카탈로그를 저장하면 이 함수가 한 번 더 불리지만, 내용이 같으면 쓰지 않아 반복되지 않는다.
        bool relevant = imported.Concat(deleted).Concat(moved).Concat(movedFrom)
            .Any(path => path.EndsWith(".asset") || path.EndsWith(".prefab"));
        if (relevant)
        {
            Sync(false);
        }
    }

    [MenuItem("Drift30/저장 카탈로그 다시 맞추기")]
    private static void SyncFromMenu()
    {
        Sync(true);
    }

    private static void Sync(bool verbose)
    {
        string[] catalogGuids = AssetDatabase.FindAssets("t:SaveCatalog");
        if (catalogGuids.Length == 0)
        {
            return;
        }

        ItemData[] items = AssetDatabase.FindAssets("t:ItemData")
            .Select(AssetDatabase.GUIDToAssetPath)
            .OrderBy(path => path)
            .Select(AssetDatabase.LoadAssetAtPath<ItemData>)
            .Where(item => item != null)
            .ToArray();

        List<SaveCatalog.PrefabEntry> prefabs = new List<SaveCatalog.PrefabEntry>();
        foreach (string path in AssetDatabase.FindAssets("t:Prefab").Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p))
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            SaveTag tag = prefab != null ? prefab.GetComponent<SaveTag>() : null;
            if (tag != null && !string.IsNullOrEmpty(tag.PrefabId))
            {
                prefabs.Add(new SaveCatalog.PrefabEntry { Id = tag.PrefabId, Prefab = prefab });
            }
        }

        ReportProblems(items, prefabs);

        foreach (string guid in catalogGuids)
        {
            SaveCatalog catalog = AssetDatabase.LoadAssetAtPath<SaveCatalog>(AssetDatabase.GUIDToAssetPath(guid));
            if (catalog == null)
            {
                continue;
            }
            // 같으면 쓰지 않는다 (쓰면 다시 가져오기가 일어나 반복된다)
            bool sameItems = catalog.Items != null && catalog.Items.SequenceEqual(items);
            bool samePrefabs = catalog.Prefabs != null && catalog.Prefabs.Length == prefabs.Count
                && catalog.Prefabs.Zip(prefabs, (a, b) => a.Id == b.Id && a.Prefab == b.Prefab).All(same => same);
            if (sameItems && samePrefabs)
            {
                if (verbose)
                {
                    Debug.Log($"저장 카탈로그가 이미 맞습니다: 아이템 {items.Length}, 프리팹 {prefabs.Count}");
                }
                continue;
            }
            catalog.EditorAssign(items, prefabs.ToArray());
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssetIfDirty(catalog);
            Debug.Log($"저장 카탈로그를 다시 맞췄습니다: 아이템 {items.Length}, 프리팹 {prefabs.Count}", catalog);
        }
    }

    private static void ReportProblems(ItemData[] items, List<SaveCatalog.PrefabEntry> prefabs)
    {
        foreach (ItemData item in items.Where(item => string.IsNullOrEmpty(item.Id)))
        {
            Debug.LogError($"아이템 id가 비었습니다. 저장에서 다시 찾을 수 없습니다: {AssetDatabase.GetAssetPath(item)}", item);
        }
        foreach (IGrouping<string, ItemData> group in items.Where(item => !string.IsNullOrEmpty(item.Id)).GroupBy(item => item.Id).Where(g => g.Count() > 1))
        {
            string paths = string.Join(", ", group.Select(AssetDatabase.GetAssetPath));
            Debug.LogError($"아이템 id '{group.Key}'가 겹칩니다. 불러올 때 엉뚱한 아이템이 될 수 있습니다: {paths}");
        }
        foreach (IGrouping<string, SaveCatalog.PrefabEntry> group in prefabs.GroupBy(entry => entry.Id).Where(g => g.Count() > 1))
        {
            string paths = string.Join(", ", group.Select(entry => AssetDatabase.GetAssetPath(entry.Prefab)));
            Debug.LogError($"프리팹 id '{group.Key}'가 겹칩니다: {paths}");
        }
    }
}
