using UnityEngine;

// 손 칸의 도구를 컷아웃 리그의 손 뼈대에 얹어 보여 준다 (CHAR-02).
// 도구 그림 칸은 방향(앞·옆·뒤)마다 손 뼈대의 자식으로 리그에 들어 있어 팔이 움직이면 함께 움직인다.
// 예전의 자세별 도구 위치표(ToolCarryPoses)는 쓰지 않는다. 이 스크립트는 그림만 바꿔 끼운다
[DisallowMultipleComponent]
public sealed class PlayerToolCarry : MonoBehaviour
{
    public enum Tool
    {
        EmptyHand,
        StoneAxe,
        Pickaxe,
        // 휘두르지 않고 손에 들기만 한다. 스페이스는 맨손과 같다 (LIT-01 Q5)
        Torch,
        // 들개를 찌른다 (THR-01). 에셋이 정수로 저장하므로 새 도구는 맨 끝에 더한다
        Spear
    }

    [Tooltip("손 칸이 든 도구를 정한다 (INV-02)")]
    [SerializeField] private PlayerEquipment equipment;

    [Tooltip("리그의 손 뼈대 아래 도구 그림 칸 (앞·옆·뒤). 켜진 방향의 것만 보인다")]
    [SerializeField] private SpriteRenderer[] toolRenderers = new SpriteRenderer[0];

    [SerializeField] private Sprite stoneAxe;

    [Tooltip("돌도끼 각도별 그림. 칸의 ToolView 값으로 고른다(0 옆, 1 날 쪽, 2 화면 쪽). 비어 있으면 위 한 장을 쓴다")]
    [SerializeField] private Sprite[] stoneAxeViews = new Sprite[0];

    [SerializeField] private Sprite pickaxe;

    [Tooltip("손에 든 횃불 그림 (LIT-01)")]
    [SerializeField] private Sprite torch;

    [Tooltip("손에 든 돌창 그림 (THR-01)")]
    [SerializeField] private Sprite spear;

    // 칸마다 붙은 각도 값. 칸 배열과 같은 순서
    private ToolView[] slotViews = new ToolView[0];

    // 휘두르기(ACT-01)가 읽는 지금 든 도구. 손 칸(INV-02)을 따른다
    public Tool EquippedTool => equipment != null ? equipment.HandTool : Tool.EmptyHand;

    private void Awake()
    {
        slotViews = new ToolView[toolRenderers.Length];
        for (int i = 0; i < toolRenderers.Length; i++)
        {
            if (toolRenderers[i] != null)
            {
                slotViews[i] = toolRenderers[i].GetComponent<ToolView>();
            }
        }
    }

    // 애니메이터가 이번 프레임의 각도 값을 쓴 뒤에 그림을 고르려고 LateUpdate에서 한다
    private void LateUpdate()
    {
        Tool tool = EquippedTool;
        for (int i = 0; i < toolRenderers.Length; i++)
        {
            SpriteRenderer slot = toolRenderers[i];
            if (slot == null)
            {
                continue;
            }
            int view = i < slotViews.Length && slotViews[i] != null ? slotViews[i].View : 0;
            Sprite sprite = SpriteFor(tool, view);
            slot.sprite = sprite;
            slot.enabled = sprite != null;
        }
    }

    private void OnDisable()
    {
        foreach (SpriteRenderer slot in toolRenderers)
        {
            if (slot != null)
            {
                slot.sprite = null;
                slot.enabled = false;
            }
        }
    }

    private Sprite SpriteFor(Tool tool, int view)
    {
        switch (tool)
        {
            case Tool.StoneAxe:
                if (view >= 0 && view < stoneAxeViews.Length && stoneAxeViews[view] != null)
                {
                    return stoneAxeViews[view];
                }
                return stoneAxe;
            case Tool.Pickaxe:
                return pickaxe;
            case Tool.Torch:
                return torch;
            case Tool.Spear:
                return spear;
            default:
                return null;
        }
    }
}
