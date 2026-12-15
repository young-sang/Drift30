using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlayerDirectionalAnimation : MonoBehaviour
{
    private static readonly int FrontIdle = Animator.StringToHash("Base Layer.FrontIdle");
    private static readonly int FrontWalk = Animator.StringToHash("Base Layer.FrontWalk");
    private static readonly int BackIdle = Animator.StringToHash("Base Layer.BackIdle");
    private static readonly int BackWalk = Animator.StringToHash("Base Layer.BackWalk");
    private static readonly int SideIdle = Animator.StringToHash("Base Layer.SideIdle");
    private static readonly int SideWalk = Animator.StringToHash("Base Layer.SideWalk");

    [SerializeField] private PlayerMover mover;
    [SerializeField] private PlayerMovementConfig config;
    [SerializeField] private Animator animator;

    [Tooltip("컷아웃 리그 루트 (CHAR-02). 왼쪽을 볼 때 좌우로 뒤집는다(옆 모습은 오른쪽을 보고 그려져 있다)")]
    [SerializeField] private Transform flipRoot;

    private Facing facing;
    private int activeState;
    private bool wasMoving;
    private bool overriding;
    private bool faceLeft;

    public bool IsFacingSide => facing == Facing.Side;

    private enum Facing
    {
        Front,
        Back,
        Side
    }

    // 멈춘 채로 어떤 방향을 보게 한다 (ACT-01 휘두르기). 이동 방향과 같은 규칙으로 앞·뒤·옆을 고른다
    public void Face(Vector3 direction)
    {
        if (new Vector2(direction.x, direction.z).sqrMagnitude < 1e-6f)
        {
            return;
        }
        facing = Mathf.Abs(direction.x) >= Mathf.Abs(direction.z)
            ? Facing.Side
            : direction.z > 0f ? Facing.Back : Facing.Front;
        SetFaceLeft(facing == Facing.Side && direction.x < 0f);
    }

    // 그림 뒤집기(flipX) 대신 리그 전체를 좌우 반전한다. 부위·손에 든 도구가 함께 뒤집힌다 (CHAR-02)
    private void SetFaceLeft(bool left)
    {
        faceLeft = left;
        Vector3 scale = flipRoot.localScale;
        scale.x = Mathf.Abs(scale.x) * (left ? -1f : 1f);
        flipRoot.localScale = scale;
    }

    // 줍기처럼 한 번만 재생하는 동작을 이동 애니메이션 대신 보여 준다 (INV-01 줍기).
    // 지금 보는 방향(정면·후면·옆)의 상태를 고른다. 옆은 지금 리그 반전(왼쪽)을 그대로 쓴다.
    // 끝나면 EndOverride로 이동 애니메이션으로 돌아온다
    public void PlayOverride(int front, int back, int side)
    {
        overriding = true;
        animator.speed = 1f;
        animator.Play(ByFacing(front, back, side), 0, 0f);
    }

    // 왼쪽·오른쪽 상태가 따로 있는 동작(뜯기, GAT-02). 컷아웃 리그는 두 상태가 같은 옆 클립이고 왼쪽은 리그 반전을 그대로 쓴다
    public void PlayOverride(int front, int back, int left, int right)
    {
        int side = facing == Facing.Side && faceLeft ? left : right;
        overriding = true;
        animator.speed = 1f;
        animator.Play(ByFacing(front, back, side), 0, 0f);
    }

    // 휘두르기처럼 진행도를 로직이 정하는 동작은 재생하지 않고 그 시점 자세로 멈춰 보여 준다 (ACT-01)
    public void HoldOverride(int front, int back, int side, float normalizedTime)
    {
        overriding = true;
        animator.speed = 0f;
        animator.Play(ByFacing(front, back, side), 0, Mathf.Clamp01(normalizedTime));
        animator.Update(0f);
    }

    private int ByFacing(int front, int back, int side)
    {
        return facing switch
        {
            Facing.Back => back,
            Facing.Side => side,
            _ => front
        };
    }

    public void EndOverride()
    {
        overriding = false;
        animator.speed = 1f;
        // 다음 Update에서 지금 상태(대기·걷기)를 처음부터 다시 틀게 한다
        activeState = 0;
    }

    private void Update()
    {
        if (overriding)
        {
            return;
        }
        Vector3 velocity = mover.CurrentVelocity;
        bool moving = velocity.sqrMagnitude > config.IdleSpeed * config.IdleSpeed;
        if (moving)
        {
            // 대각선의 두 축이 같으면 측면을 써서 좌우 전환 기준을 일정하게 유지한다.
            facing = Mathf.Abs(velocity.x) >= Mathf.Abs(velocity.z)
                ? Facing.Side
                : velocity.z > 0f ? Facing.Back : Facing.Front;
            SetFaceLeft(facing == Facing.Side && velocity.x < 0f);
        }

        int state = facing switch
        {
            Facing.Back => moving ? BackWalk : BackIdle,
            Facing.Side => moving ? SideWalk : SideIdle,
            _ => moving ? FrontWalk : FrontIdle
        };

        // 측면의 짧은 보폭에 맞춰 발 교대 간격을 줄이고, 스틱으로 천천히 움직일 때는 함께 늦춘다.
        animator.speed = state == SideWalk
            ? config.SideWalkPlaybackRate * Mathf.Clamp01(velocity.magnitude / config.MoveSpeed)
            : 1f;

        if (state != activeState)
        {
            // 방향만 바뀌는 동안에는 현재 보행 주기를 이어 간다.
            float phase = moving && wasMoving
                ? Mathf.Repeat(animator.GetCurrentAnimatorStateInfo(0).normalizedTime, 1f)
                : 0f;
            animator.Play(state, 0, phase);
            activeState = state;
        }

        wasMoving = moving;
    }
}
