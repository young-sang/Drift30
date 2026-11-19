using UnityEngine;

// 대상이 도구에 맞으면 맞음 애니메이션을 한 번 재생한다 (ACT-01 맞은 반응).
// 판정 로직(Choppable)과 그림 반응을 나눠, 돌무더기처럼 다른 반응을 쓰는 대상도 같은 신호를 받게 한다.
public class ChopHitAnimation : MonoBehaviour
{
    private static readonly int HitTrigger = Animator.StringToHash("Hit");

    [SerializeField] private Choppable choppable;

    [Tooltip("Hit 트리거로 맞음 클립을 재생하는 Animator (예: CoastalTreeHit)")]
    [SerializeField] private Animator animator;

    private void OnEnable()
    {
        choppable.Hit += PlayHit;
    }

    private void OnDisable()
    {
        choppable.Hit -= PlayHit;
    }

    private void PlayHit()
    {
        // 짧은 간격으로 다시 맞아도 처음부터 흔들리게 트리거를 새로 건다
        animator.ResetTrigger(HitTrigger);
        animator.SetTrigger(HitTrigger);
    }
}
