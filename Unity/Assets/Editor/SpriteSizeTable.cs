using System;
using UnityEditor;
using UnityEngine;

// 월드 그림의 크기 표 (에디터 전용). 그림 한 장마다 "불투명 부분의 가로 칸 수"를 적는다.
// 값을 바꾸면 그 그림의 .meta에 적고 다시 가져와 PPU·기준점이 바뀐다 (SpriteSizeRule).
// 같은 물건의 상태 그림(자란·뜯은, 나무·그루터기)도 각자 칸 수를 적으므로 오브젝트 배율은 늘 1이다.
[CreateAssetMenu(fileName = "SpriteSizeTable", menuName = "Drift30/Sprite Size Table")]
public class SpriteSizeTable : ScriptableObject
{
    [Serializable]
    public struct Entry
    {
        [Tooltip("월드에 놓이는 그림 (PNG)")]
        public Texture2D Texture;

        [Tooltip("불투명 부분의 가로 폭 (칸). 1칸 = 땅 한 칸 = 화면 1080p에서 약 160px")]
        public float WidthInCells;

        [Tooltip("켜면 기준점을 아래 값으로 고정한다. 끄면 불투명 부분의 맨 아래 가운데")]
        public bool KeepPivot;

        [Tooltip("손으로 정한 기준점 (0~1, 왼쪽 아래가 0,0). 그림자·뿌리 때문에 자동 값이 어긋날 때")]
        public Vector2 Pivot;
    }

    [SerializeField] private Entry[] entries = new Entry[0];

    public Entry[] Entries => entries;

    public void EditorAssign(Entry[] newEntries)
    {
        entries = newEntries;
    }

    private void OnValidate()
    {
        // 인스펙터에서 값을 고치는 도중에 다시 가져오지 않도록 한 틱 미룬다
        EditorApplication.delayCall -= ApplyAll;
        EditorApplication.delayCall += ApplyAll;
    }

    [MenuItem("Drift30/그림 크기 표 적용")]
    public static void ApplyAll()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:SpriteSizeTable"))
        {
            SpriteSizeTable table = AssetDatabase.LoadAssetAtPath<SpriteSizeTable>(AssetDatabase.GUIDToAssetPath(guid));
            if (table != null)
            {
                table.Apply();
            }
        }
    }

    private void Apply()
    {
        int changed = 0;
        foreach (Entry entry in entries)
        {
            if (entry.Texture == null || entry.WidthInCells <= 0f)
            {
                continue;
            }
            string path = AssetDatabase.GetAssetPath(entry.Texture);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                continue;
            }
            string userData = SpriteSizeRule.Format(entry.WidthInCells, entry.KeepPivot, entry.Pivot);
            if (importer.userData == userData)
            {
                continue;
            }
            importer.userData = userData;
            importer.SaveAndReimport();
            changed++;
        }
        if (changed > 0)
        {
            Debug.Log($"그림 크기 표를 적용했습니다: {changed}장 다시 가져옴", this);
        }
    }
}
