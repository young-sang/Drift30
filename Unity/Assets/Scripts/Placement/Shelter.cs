using UnityEngine;

// 놓인 거처: 2×2칸 천막 (세부 기획서 007 Q2). 벽 없이 걸어 들어갈 수 있고, 발이 영역 안이면 "거처 안"이다.
// 체온 유지는 EnvironmentSensor가 Contains로 판단해 SurvivalStats에 알린다. 잠들기는 008.
public class Shelter : MonoBehaviour
{
    [Tooltip("천막 바닥을 덮는 트리거")]
    [SerializeField] private Collider2D area;

    public bool Contains(Vector2 point)
    {
        return area.OverlapPoint(point);
    }
}
