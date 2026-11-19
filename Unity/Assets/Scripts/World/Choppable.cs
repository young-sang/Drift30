using System;
using UnityEngine;

// 도구로 칠 수 있는 대상의 표식 (세부 기획서 ACT-01). 어떤 도구가 맞는지만 알려 준다.
// 맞았을 때의 반응(흔들림·자원 지급)은 이 대상의 Hit을 구독해 붙인다.
[RequireComponent(typeof(Collider))]
public class Choppable : MonoBehaviour
{
    [Tooltip("이 대상에 맞는 도구. 나무 = 돌도끼, 돌무더기 = 곡괭이 (GAME_SPEC 5-2)")]
    [SerializeField] private PlayerToolCarry.Tool requiredTool = PlayerToolCarry.Tool.StoneAxe;

    [SerializeField] private Collider body;

    public PlayerToolCarry.Tool RequiredTool => requiredTool;

    // 도구에 맞은 순간. 흔들림 같은 그림 반응과 나중의 채집이 구독한다
    public event Action Hit;

    public void ReceiveHit()
    {
        Hit?.Invoke();
    }

    // 플레이어 위치에서 이 대상 겉면까지의 거리. 큰 대상도 밑동 가장자리 기준으로 재려고 충돌체를 쓴다
    public float DistanceFrom(Vector3 position)
    {
        Vector3 closest = body.ClosestPoint(position);
        closest.y = position.y;
        return Vector3.Distance(position, closest);
    }

    private void Reset()
    {
        body = GetComponent<Collider>();
    }
}
