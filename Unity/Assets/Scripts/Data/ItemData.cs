using UnityEngine;

// 아이템 한 종류. 채집·인벤토리·제작이 모두 이 에셋을 같은 아이템의 기준으로 쓴다.
// GAME_SPEC 5-7의 나머지 필드(종류, 최대 스택, 회복량, 설치 프리팹)는 필요한 단계(003~007)에서 추가한다.
[CreateAssetMenu(fileName = "Item_", menuName = "Drift30/Item Data")]
public class ItemData : ScriptableObject
{
    [Tooltip("저장·디버그용 고유 이름 (영문 소문자)")]
    [SerializeField] private string id;

    [Tooltip("화면에 보이는 이름")]
    [SerializeField] private string displayName;

    [Tooltip("인벤토리 아이콘. 003에서 사용")]
    [SerializeField] private Sprite icon;

    public string Id => id;
    public string DisplayName => displayName;
    public Sprite Icon => icon;
}
