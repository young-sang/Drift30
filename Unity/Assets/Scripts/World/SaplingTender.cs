using UnityEngine;

// 심은 묘목에 시간·재생성 설정을 이어 준다 (세부 기획서 RES-01).
// 묘목 프리팹이 씬의 TimeManager를 직접 찾지 않게(FindObjectOfType 금지), 놓이는 순간 여기서 넘긴다.
public class SaplingTender : MonoBehaviour
{
    [SerializeField] private PlayerPlacer placer;
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private RegrowthConfig config;

    [Tooltip("다 자란 나무를 담을 부모")]
    [SerializeField] private Transform treeParent;

    private void OnEnable()
    {
        placer.Placed += HandlePlaced;
    }

    private void OnDisable()
    {
        placer.Placed -= HandlePlaced;
    }

    // 저장에서 다시 만든 묘목에도 시간을 잇는다 (SAV-01)
    public void Tend(GameObject placed)
    {
        HandlePlaced(placed);
    }

    private void HandlePlaced(GameObject placed)
    {
        Sapling sapling = placed.GetComponent<Sapling>();
        if (sapling != null)
        {
            sapling.Init(timeManager, config, treeParent);
        }
    }
}
