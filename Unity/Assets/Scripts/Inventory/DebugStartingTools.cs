using UnityEngine;

// 도구 제작(006) 전까지, 설정 에셋의 디버그 체크가 켜진 도구를 시작할 때 가방에 넣는다.
// 006에서 제작으로 도구를 얻게 되면 이 컴포넌트는 지운다.
public class DebugStartingTools : MonoBehaviour
{
    [SerializeField] private GatheringConfig config;
    [SerializeField] private Inventory inventory;

    // 가방 창이 이벤트를 구독한 뒤에 넣어야 칸에 바로 보이므로 Start에서 한다
    private void Start()
    {
        if (config.DebugHasStoneAxe)
        {
            inventory.TryAdd(config.StoneAxe, 1);
        }
        if (config.DebugHasPickaxe)
        {
            inventory.TryAdd(config.Pickaxe, 1);
        }
    }
}
