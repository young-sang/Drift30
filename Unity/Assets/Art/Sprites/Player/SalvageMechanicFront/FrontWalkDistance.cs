using UnityEngine;

[DefaultExecutionOrder(100)]
[DisallowMultipleComponent]
public sealed class FrontWalkDistance : MonoBehaviour
{
    private static readonly int Moving = Animator.StringToHash("Moving");
    private static readonly int WalkPhase = Animator.StringToHash("WalkPhase");

    [SerializeField] private Animator animator;
    [SerializeField, Min(0.01f)] private float cycleDistance = 0.48f;

    private Vector3 previousPosition;
    private float phase;
    private bool wasMoving;

    private void OnEnable()
    {
        previousPosition = transform.position;
        phase = 0f;
        wasMoving = false;
    }

    private void Update()
    {
        Vector3 position = transform.position;
        Vector3 frameMovement = position - previousPosition;
        previousPosition = position;

        // 정면 보행은 화면 아래쪽 이동을 기준으로 지지발을 역방향으로 움직인다.
        float forwardDistance = -frameMovement.y;
        bool moving = forwardDistance > 0f;
        if (moving)
        {
            float worldCycleDistance = cycleDistance * Mathf.Abs(transform.lossyScale.y);
            if (worldCycleDistance > 0f)
                phase = Mathf.Repeat(phase + forwardDistance / worldCycleDistance, 1f);
        }

        animator.SetFloat(WalkPhase, phase);
        if (moving != wasMoving)
            animator.SetBool(Moving, moving);
        wasMoving = moving;
    }

    private void OnDisable()
    {
        animator.SetBool(Moving, false);
    }
}
