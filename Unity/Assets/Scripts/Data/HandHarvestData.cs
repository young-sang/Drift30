using UnityEngine;

// 맨손으로 뜯는 채집 대상 한 종류의 수치 (세부 기획서 GAT-02, GAME_SPEC 5-2 풀숲).
// 뜯으면 아이템이 바로 인벤토리에 들어가고, 밑동으로 바뀌었다가 시간이 지나면 다시 자란다.
[CreateAssetMenu(fileName = "HandHarvest", menuName = "Drift30/Hand Harvest Data")]
public class HandHarvestData : ScriptableObject
{
    [Tooltip("뜯으면 얻는 아이템. 건초 = 마른 풀")]
    [SerializeField] private ItemData yieldItem;

    [Tooltip("한 번에 얻는 개수. GAME_SPEC 5-2 섬유: 2")]
    [SerializeField] private int yieldCount = 2;

    [Tooltip("다시 자라는 데 걸리는 시간 (초). GAME_SPEC 5-2 섬유: 120")]
    [SerializeField] private float regrowSeconds = 120f;

    [Tooltip("끄면 한 번 뜯은 뒤 다시 자라지 않는다 (FOD-01 열매 덤불: 재생성은 맵 생성 단계에서)")]
    [SerializeField] private bool regrows = true;

    [Tooltip("겨울 동안 다시 자라기를 멈추는지. WIN-01: 열매·잔가지 덤불은 멈춤, 건초는 그대로")]
    [SerializeField] private bool pausesInWinter;

    // 두 그림의 화면 크기는 Data/SpriteSizeTable(그림마다 가로 칸 수)에서 정한다. 여기서 배율을 따로 두지 않는다
    [Tooltip("다 자란 모습")]
    [SerializeField] private Sprite grownSprite;

    [Tooltip("뜯은 뒤 남는 밑동 모습")]
    [SerializeField] private Sprite harvestedSprite;

    public ItemData YieldItem => yieldItem;
    public int YieldCount => yieldCount;
    public float RegrowSeconds => regrowSeconds;
    public bool Regrows => regrows;
    public bool PausesInWinter => pausesInWinter;
    public Sprite GrownSprite => grownSprite;
    public Sprite HarvestedSprite => harvestedSprite;

    private void OnValidate()
    {
        yieldCount = Mathf.Max(1, yieldCount);
        regrowSeconds = Mathf.Max(0f, regrowSeconds);    }
}
