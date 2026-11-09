using UnityEngine;

// 놓인 설치물이 어떤 아이템인지 알려 주는 이름표 (세부 기획서 009).
// 저장은 이 이름으로 같은 프리팹을 다시 놓고, 결말은 봉화가 놓였는지 알아본다.
public class Placeable : MonoBehaviour
{
    [SerializeField] private ItemData item;

    public ItemData Item => item;
}
