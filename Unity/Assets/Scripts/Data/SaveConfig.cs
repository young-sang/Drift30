using UnityEngine;

// 저장 설정 (세부 기획서 009): 파일 이름, 이름으로 아이템을 다시 찾을 목록, "저장됨" 표시.
[CreateAssetMenu(fileName = "SaveConfig", menuName = "Drift30/Save Config")]
public class SaveConfig : ScriptableObject
{
    [Tooltip("앱 데이터 폴더 안 저장 파일 이름. 슬롯은 하나뿐이다")]
    [SerializeField] private string fileName = "save.json";

    [Tooltip("저장할 수 있는 모든 아이템. 저장에는 ItemData.Id만 적고 불러올 때 여기서 찾는다")]
    [SerializeField] private ItemData[] items;

    [SerializeField] private string savedText = "저장됨";

    [Tooltip("\"저장됨\"이 보이는 시간 (실제 초). 세부 기획서 009: 1")]
    [SerializeField] private float savedShowSeconds = 1f;

    public string FileName => fileName;
    public string SavedText => savedText;
    public float SavedShowSeconds => savedShowSeconds;

    // 못 찾으면 null. 저장 뒤 아이템이 바뀐 경우 그 항목은 건너뛴다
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
        return null;
    }

    private void OnValidate()
    {
        savedShowSeconds = Mathf.Max(0.1f, savedShowSeconds);
    }
}
