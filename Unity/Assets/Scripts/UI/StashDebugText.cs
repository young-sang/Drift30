using System.Text;
using UnityEngine;
using UnityEngine.UI;

// 임시 보관함 내용을 화면 왼쪽 위에 한 줄로 보여 준다 (세부 기획서 002 Q4). 003에서 인벤토리 UI로 바뀐다.
public class StashDebugText : MonoBehaviour
{
    private const string Separator = " · ";

    [SerializeField] private TemporaryStash stash;
    [SerializeField] private Text label;

    [Tooltip("아무것도 없을 때 문구")]
    [SerializeField] private string emptyText = "보관함: 비어 있음";

    private readonly StringBuilder builder = new StringBuilder();

    private void OnEnable()
    {
        stash.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        stash.Changed -= Refresh;
    }

    private void Refresh()
    {
        if (stash.Items.Count == 0)
        {
            label.text = emptyText;
            return;
        }

        builder.Clear();
        foreach (ItemData item in stash.Items)
        {
            if (builder.Length > 0)
            {
                builder.Append(Separator);
            }
            builder.Append(item.DisplayName).Append(' ').Append(stash.GetCount(item));
        }
        label.text = builder.ToString();
    }
}
