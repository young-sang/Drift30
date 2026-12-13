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
        Torch
    }

    [Tooltip("손 칸이 든 도구를 정한다 (INV-02)")]
    [SerializeField] private PlayerEquipment equipment;

    [Tooltip("리그의 손 뼈대 아래 도구 그림 칸 (앞·옆·뒤). 켜진 방향의 것만 보인다")]
    [SerializeField] private SpriteRenderer[] toolRenderers = new SpriteRenderer[0];

    [SerializeField] private Sprite stoneAxe;
    [SerializeField] private Sprite pickaxe;

    [Tooltip("손에 든 횃불 그림 (LIT-01)")]
    [SerializeField] private Sprite torch;

    // 휘두르기(ACT-01)가 읽는 지금 든 도구. 손 칸(INV-02)을 따른다
    public Tool EquippedTool => equipment != null ? equipment.HandTool : Tool.EmptyHand;

    private void LateUpdate()
    {
        Sprite tool = EquippedTool switch
        {
            Tool.StoneAxe => stoneAxe,
            Tool.Pickaxe => pickaxe,
            Tool.Torch => torch,
            _ => null
        };
        Show(tool);
    }

    private void OnDisable()
    {
        Show(null);
    }

    private void Show(Sprite tool)
    {
        foreach (SpriteRenderer slot in toolRenderers)
        {
            if (slot == null)
            {
                continue;
            }
            slot.sprite = tool;
            slot.enabled = tool != null;
        }
    }
}
