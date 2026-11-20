// 플레이어 전용 칸 종류 (세부 기획서 INV-02). 아이템이 어느 칸에 들어가는지 정한다.
// 순서는 화면 왼쪽부터 놓이는 순서와 같다. None은 전용 칸에 넣을 수 없는 아이템(재료 등).
public enum EquipSlot
{
    None = -1,
    Hand = 0,
    Hat = 1,
    Clothes = 2,
    Bag = 3
}
