using UnityEngine;

// 자원 재생성 수치 (세부 기획서 RES-01). 재생성·자라는 시간의 배율은 난이도·재난이 바꾸는 확장 지점이다 (CLAUDE.md).
[CreateAssetMenu(fileName = "RegrowthConfig", menuName = "Drift30/Regrowth Config")]
public class RegrowthConfig : ScriptableObject
{
    [Tooltip("덤불·건초가 다시 자라는 시간에 곱하는 배율. 기본 1")]
    [SerializeField] private float regrowMultiplier = 1f;

    [Tooltip("묘목이 다 자란 나무가 되기까지 새벽 수. RES-01 임시: 2 (밸런스는 나중에)")]
    [SerializeField] private int saplingGrowDays = 2;

    [Tooltip("묘목이 자라는 날 수에 곱하는 배율. 기본 1")]
    [SerializeField] private float saplingGrowMultiplier = 1f;

    public float RegrowMultiplier => regrowMultiplier;

    // 반올림해 최소 1일
    public int SaplingGrowDays => Mathf.Max(1, Mathf.RoundToInt(saplingGrowDays * saplingGrowMultiplier));

    private void OnValidate()
    {
        regrowMultiplier = Mathf.Max(0.01f, regrowMultiplier);
        saplingGrowDays = Mathf.Max(1, saplingGrowDays);
        saplingGrowMultiplier = Mathf.Max(0.01f, saplingGrowMultiplier);
    }
}
