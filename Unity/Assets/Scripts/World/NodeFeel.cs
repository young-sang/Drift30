using UnityEngine;

// 자원(나무·돌무더기·덤불·마른 풀)의 반응 움직임 (세부 기획서 UX-02 R2·R8).
// 판정 로직(Choppable·ResourceNode·HandHarvestable)의 신호만 받아 그림을 움직인다. 없는 것은 비워 둔다.
// - 도구로 맞힘: 조각 몇 개 (흔들림은 ChopHitAnimation이 이미 함)
// - 다 베거나 캠: 조각을 더 많이
// - 뜯음: 그림이 살짝 눌렸다 돌아오고 조각 몇 개
public class NodeFeel : MonoBehaviour
{
    [SerializeField] private FeelConfig feel;

    [Tooltip("도구로 맞히는 대상이면 연결 (나무·돌무더기)")]
    [SerializeField] private Choppable choppable;
    [SerializeField] private ResourceNode node;

    [Tooltip("맨손으로 뜯는 대상이면 연결 (덤불·마른 풀)")]
    [SerializeField] private HandHarvestable harvestable;

    [Tooltip("뜯을 때 눌릴 그림")]
    [SerializeField] private Transform squashTarget;

    [Tooltip("튀는 조각 그림. 비우면 아래 색의 점")]
    [SerializeField] private Sprite[] chipSprites = new Sprite[0];
    [SerializeField] private Color chipColor = new Color(0.36f, 0.38f, 0.22f, 1f);

    private void OnEnable()
    {
        if (choppable != null)
        {
            choppable.Hit += HandleHit;
        }
        if (node != null)
        {
            node.Harvested += HandleDepleted;
        }
        if (harvestable != null)
        {
            harvestable.Harvested += HandleHarvested;
        }
    }

    private void OnDisable()
    {
        if (choppable != null)
        {
            choppable.Hit -= HandleHit;
        }
        if (node != null)
        {
            node.Harvested -= HandleDepleted;
        }
        if (harvestable != null)
        {
            harvestable.Harvested -= HandleHarvested;
        }
    }

    private void HandleHit()
    {
        Chips(feel.HitChips);
    }

    private void HandleDepleted(ResourceNode depleted)
    {
        Chips(feel.DepleteChips);
    }

    private void HandleHarvested(HandHarvestable harvested)
    {
        if (squashTarget != null)
        {
            FeelTween.On(squashTarget).Squash(feel);
        }
        Chips(feel.HarvestChips);
    }

    private void Chips(int count)
    {
        ChipBurst.Spawn(transform.position + Vector3.up * feel.ChipOriginHeight, count, chipSprites, chipColor, feel);
    }
}
