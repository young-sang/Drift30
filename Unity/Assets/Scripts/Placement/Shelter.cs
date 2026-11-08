using UnityEngine;

// 놓인 거처: 2×2칸 천막 (세부 기획서 007 Q2). 벽 없이 걸어 들어갈 수 있고, 발이 영역 안이면 "거처 안"이다.
// 체온 유지는 EnvironmentSensor가 Contains로 판단해 SurvivalStats에 알린다.
// 안에 서 있으면 E 대상이 되어 쉬기를 켜고 끈다 (세부 기획서 008 Q2-2). 쉬기 자체는 플레이어의 ShelterRest가 맡는다.
public class Shelter : Interactable
{
    [Tooltip("천막 바닥을 덮는 트리거")]
    [SerializeField] private Collider2D area;

    [SerializeField] private string restText = "쉬기";
    [SerializeField] private string restingText = "쉬는 중";

    // 쉬는 중인지는 플레이어 쪽 상태라 ShelterRest가 켜고 끌 때 알려 준다. E 표시 글자만 바뀐다
    public bool ShowResting { get; set; }

    // 안에 서 있는지는 ResourceGatherer가 발 위치로 따로 걸러 낸다
    public override bool IsAvailable => true;

    public bool Contains(Vector2 point)
    {
        return area.OverlapPoint(point);
    }

    // 안에 서 있으면 주변 자원보다 먼저 고르도록 거리를 0으로 본다
    public override float DistanceTo(Vector2 point)
    {
        return 0f;
    }

    // "쉬기"·"쉬는 중"은 플레이어 머리 위에 띄운다 (세부 기획서 008 5장)
    public override Vector2 GetPromptAnchor(Vector2 viewer)
    {
        return viewer;
    }

    public override string GetPromptDetail()
    {
        return ShowResting ? restingText : restText;
    }
}
