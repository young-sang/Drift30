using System.Collections.Generic;
using UnityEngine;

// 플레이어 발 주변을 매 프레임 살펴, 불 붙은 모닥불 근처인지·거처 안인지 알린다 (세부 기획서 007).
// 체온 계산은 SurvivalStats, 구운 열매 조건은 Crafter가 이 값을 쓴다.
public class EnvironmentSensor : MonoBehaviour
{
    [SerializeField] private SurvivalStats stats;
    [SerializeField] private Crafter crafter;
    [SerializeField] private PlaceablesConfig config;

    [Tooltip("플레이어 기준점(그림 가운데)에서 발까지. 거처 안·모닥불 거리를 발 기준으로 잰다")]
    [SerializeField] private Vector2 footOffset = new Vector2(0f, -0.35f);

    private readonly List<Collider2D> results = new List<Collider2D>();
    private ContactFilter2D filter;

    // 거처 안 판단을 쉬기(ShelterRest)도 같은 발 위치로 하게 연다
    public Vector2 FootPosition => (Vector2)transform.position + footOffset;

    public bool IsNearFire { get; private set; }
    public bool IsSheltered { get; private set; }

    private void Awake()
    {
        // 거처 영역은 트리거라 트리거도 잡는다
        filter = ContactFilter2D.noFilter;
        filter.useTriggers = true;
    }

    private void Update()
    {
        Vector2 foot = FootPosition;
        IsNearFire = FindBurningCampfire(foot);
        IsSheltered = IsInsideShelter(foot);

        stats.IsNearFire = IsNearFire;
        stats.IsSheltered = IsSheltered;
        crafter.IsNearCampfire = IsNearFire;
    }

    private bool FindBurningCampfire(Vector2 foot)
    {
        // 모닥불 충돌체는 밑동에만 있어 반경보다 조금 넓게 찾고, 거리는 밑동까지로 다시 잰다
        Physics2D.OverlapCircle(foot, config.CampfireRadius + 0.5f, filter, results);
        foreach (Collider2D hit in results)
        {
            Campfire campfire = hit.GetComponentInParent<Campfire>();
            if (campfire != null && campfire.IsBurning
                && Vector2.Distance(campfire.transform.position, foot) <= campfire.Radius)
            {
                return true;
            }
        }
        return false;
    }

    private bool IsInsideShelter(Vector2 foot)
    {
        Physics2D.OverlapPoint(foot, filter, results);
        foreach (Collider2D hit in results)
        {
            Shelter shelter = hit.GetComponentInParent<Shelter>();
            if (shelter != null && shelter.Contains(foot))
            {
                return true;
            }
        }
        return false;
    }
}
