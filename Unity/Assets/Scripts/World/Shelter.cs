using System.Collections.Generic;
using UnityEngine;

// 땅에 펼친 은신처 하나 (세부 기획서 NOM-01). 켜진 은신처는 정적 목록에 들어가고, ShelterUser가 가장 가까운 것을 찾는다.
// 닳은 횟수(Used)는 아이템 칸의 Used와 같은 값이라, 펼치고 거둬도 그대로 옮겨 다닌다.
public class Shelter : MonoBehaviour
{
    private static readonly List<Shelter> active = new List<Shelter>();

    public static IReadOnlyList<Shelter> Active => active;

    [SerializeField] private ShelterData data;

    [Tooltip("[E] 안내가 뜨는 높이 (발밑 기준, 유닛). 그림 꼭대기 조금 위")]
    [SerializeField] private float promptHeight = 1.62f;

    [Tooltip("남은 횟수 막대가 뜨는 높이 (발밑 기준, 유닛). [E] 안내보다 조금 아래")]
    [SerializeField] private float barHeight = 1.38f;

    public ShelterData Data => data;

    // 잠을 잔 횟수 (닳은 양)
    public float Used { get; private set; }

    public Vector3 PromptPoint => transform.position + Vector3.up * promptHeight;
    public Vector3 BarPoint => transform.position + Vector3.up * barHeight;

    // 이번 잠으로 다 닳는지
    public bool IsWornOut => data.Nights > 0 && Used >= data.Nights;

    private void OnEnable()
    {
        active.Add(this);
    }

    private void OnDisable()
    {
        active.Remove(this);
    }

    // 펼칠 때(인벤토리의 닳은 값)와 저장에서 되살릴 때 부른다
    public void SetUsed(float used)
    {
        Used = Mathf.Max(0f, used);
    }

    // 한 밤을 잤다
    public void AddNight()
    {
        Used += 1f;
    }
}
