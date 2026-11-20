using UnityEngine;

// 땅에 놓기 수치 (세부 기획서 CRF-02). 손 닿는 거리·막힘 시간·미리보기 색·안내 문구.
[CreateAssetMenu(fileName = "PlacementConfig", menuName = "Drift30/Placement Config")]
public class PlacementConfig : ScriptableObject
{
    [Tooltip("플레이어와 놓을 칸 가운데 사이가 이 거리 안이면 놓는다 (칸). CRF-02: 1.5")]
    [SerializeField] private float reach = 1.5f;

    [Tooltip("걸어가다 이 시간 넘게 다가가지 못하면 그만둔다 (초). CRF-02: 2")]
    [SerializeField] private float stuckSeconds = 2f;

    [Tooltip("이만큼 가까워지지 않으면 '다가가지 못함'으로 센다 (칸)")]
    [SerializeField] private float progressEpsilon = 0.05f;

    [Tooltip("놓을 칸 검사 상자의 반 크기 (칸). 1칸 안쪽으로 조금 작게")]
    [SerializeField] private float cellCheckHalf = 0.45f;

    [SerializeField] private Color validColor = new Color(0.45f, 1f, 0.45f, 0.6f);
    [SerializeField] private Color invalidColor = new Color(1f, 0.35f, 0.3f, 0.6f);

    [SerializeField] private string cantReachMessage = "갈 수 없다";
    [SerializeField] private string cantPlaceMessage = "여기에는 놓을 수 없다";

    public float Reach => reach;
    public float StuckSeconds => stuckSeconds;
    public float ProgressEpsilon => progressEpsilon;
    public float CellCheckHalf => cellCheckHalf;
    public Color ValidColor => validColor;
    public Color InvalidColor => invalidColor;
    public string CantReachMessage => cantReachMessage;
    public string CantPlaceMessage => cantPlaceMessage;

    private void OnValidate()
    {
        reach = Mathf.Max(0.5f, reach);
        stuckSeconds = Mathf.Max(0.2f, stuckSeconds);
        progressEpsilon = Mathf.Max(0f, progressEpsilon);
        cellCheckHalf = Mathf.Clamp(cellCheckHalf, 0.1f, 0.5f);
    }
}
