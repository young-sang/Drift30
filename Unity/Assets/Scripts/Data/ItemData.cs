using UnityEngine;

// 아이템 한 종류 (세부 기획서 GAT-01). 지금은 땅에 놓였을 때의 모습만 가진다.
// 가방·제작이 다시 쌓이면 아이콘·최대 개수 같은 값을 여기에 더한다.
[CreateAssetMenu(fileName = "Item", menuName = "Drift30/Item Data")]
public class ItemData : ScriptableObject
{
    [Tooltip("저장·제작법에서 찾을 때 쓰는 고유 이름. 예: log, stone")]
    [SerializeField] private string id;

    [Tooltip("화면에 보일 이름. 예: 통나무")]
    [SerializeField] private string displayName;

    [Tooltip("땅에 떨어졌을 때 그림")]
    [SerializeField] private Sprite worldSprite;

    [Tooltip("땅에 놓인 그림의 가로 폭 (칸). 그림 해상도와 상관없이 이 폭으로 맞춘다")]
    [SerializeField] private float worldWidth = 0.45f;

    public string Id => id;
    public string DisplayName => displayName;
    public Sprite WorldSprite => worldSprite;
    public float WorldWidth => worldWidth;

    private void OnValidate()
    {
        worldWidth = Mathf.Max(0.05f, worldWidth);
    }
}
