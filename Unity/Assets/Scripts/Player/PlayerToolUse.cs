using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// 스페이스 바(Player/Use)로 든 도구를 휘두른다 (세부 기획서 ACT-01).
// 맞는 도구 + 가까운 대상이 있을 때만 휘두르고, 아니면 아무 일도 하지 않는다.
// 휘두르는 동안은 이동을 끈다. 맞았을 때의 반응(흔들림·자원)은 Hit을 구독해 나중에 붙인다.
public class PlayerToolUse : MonoBehaviour
{
    [SerializeField] private ToolUseConfig config;
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private PlayerToolCarry toolCarry;
    [SerializeField] private PlayerMover mover;
    [SerializeField] private PlayerDirectionalAnimation directionalAnimation;

    [Tooltip("스페이스는 줍기가 먼저다 (INV-01). 비우면 휘두르기만 한다")]
    [SerializeField] private PlayerPickup pickup;

    private readonly Collider[] nearby = new Collider[16];
    private InputAction useAction;

    private static readonly int FrontSwingState = Animator.StringToHash("Base Layer.FrontToolSwing");
    private static readonly int BackSwingState = Animator.StringToHash("Base Layer.BackToolSwing");

    // 옆이면 측면 휘두르기 클립(PlayerToolCarry), 앞·뒤면 몸 클립을 쓴다.
    // 앞·뒤 몸 프레임은 PlayerToolCarry가 빈손 그림으로 바꾸고 든 도구를 얹는다 (FIX-01)
    private bool bodySwing;

    public event Action<Choppable> SwingStarted;
    public event Action<Choppable> Hit;
    public event Action SwingEnded;

    // 손 닿는 곳에 대상은 있는데 든 도구가 맞지 않을 때 안내 문구 (GAME_SPEC 5-2, FIX-01)
    public event Action<string> ToolMissing;

    public bool IsSwinging { get; private set; }

    private void Awake()
    {
        useAction = actions.FindAction("Player/Use", throwIfNotFound: true);
    }

    private void OnEnable()
    {
        useAction.Enable();
    }

    private void OnDisable()
    {
        useAction.Disable();
        if (IsSwinging)
        {
            StopAllCoroutines();
            Finish();
        }
    }

    private void Update()
    {
        // 누른 순간만 본다. 누르고 있어도 한 번, 휘두르는 중에 누른 것은 버린다
        if (IsSwinging || !useAction.WasPressedThisFrame())
        {
            return;
        }
        // 손 닿는 거리에 떨어진 아이템이 있으면 줍고 끝낸다 (INV-01 Q1-1)
        if (pickup != null && pickup.TryPickupNearest())
        {
            return;
        }
        PlayerToolCarry.Tool tool = toolCarry.EquippedTool;
        Choppable target = tool == PlayerToolCarry.Tool.EmptyHand ? null : FindNearest(true, tool);
        if (target != null)
        {
            StartCoroutine(Swing(target));
            return;
        }
        // 맞는 도구가 없어 아무 반응이 없으면 이유를 모르므로, 가장 가까운 대상이 원하는 도구를 알린다
        Choppable other = FindNearest(false, tool);
        if (other != null)
        {
            ToolMissing?.Invoke(config.NeedToolMessage(other.RequiredTool));
        }
    }

    // 지금 스페이스를 누르면 반응할 대상 (UX-01 대상 표시). Update와 같은 순서(줍기 → 뜯기 → 맞는 도구로 휘두르기)로 고르고 계산만 한다.
    // 맞는 도구가 없으면 null(누르면 "도끼가 있어야 해"가 뜨는 경우)
    public Component PeekTarget()
    {
        Component pick = pickup != null ? pickup.PeekTarget() : null;
        if (pick != null)
        {
            return pick;
        }
        PlayerToolCarry.Tool tool = toolCarry.EquippedTool;
        return tool == PlayerToolCarry.Tool.EmptyHand ? null : FindNearest(true, tool);
    }

    // 손이 닿는 대상 중 가장 가까운 것. matchTool이면 든 도구와 짝이 맞는 것만
    private Choppable FindNearest(bool matchTool, PlayerToolCarry.Tool tool)
    {
        Vector3 origin = transform.position;
        // 큰 충돌체도 놓치지 않게 넉넉히 모은 뒤 겉면 거리로 다시 거른다
        int count = Physics.OverlapSphereNonAlloc(origin, config.Reach + 2f, nearby, ~0, QueryTriggerInteraction.Collide);
        Choppable best = null;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            Choppable candidate = nearby[i].GetComponentInParent<Choppable>();
            // 다 캔 대상(그루터기)은 Choppable이 꺼져 있어 고르지 않는다 (GAT-01)
            if (candidate == null || !candidate.isActiveAndEnabled || (matchTool && candidate.RequiredTool != tool))
            {
                continue;
            }
            float distance = candidate.DistanceFrom(origin);
            if (distance <= config.Reach && distance < bestDistance)
            {
                best = candidate;
                bestDistance = distance;
            }
        }
        return best;
    }

    private IEnumerator Swing(Choppable target)
    {
        IsSwinging = true;
        mover.enabled = false;
        directionalAnimation.Face(target.transform.position - transform.position);
        bodySwing = !directionalAnimation.IsFacingSide;
        toolCarry.BeginSwing(!bodySwing);
        SwingStarted?.Invoke(target);

        // 들어 올림 → 내려침(끝 = 타격) → 들던 자세로 복귀.
        // 클립 구간은 그림에서 도끼날이 대상에 닿는 프레임에 타격 시각이 오도록 설정에서 나눈다
        yield return Tween(0f, config.RaiseAngle, 0f, config.ClipRaiseEnd, config.RaiseSeconds);
        yield return Tween(config.RaiseAngle, config.StrikeAngle, config.ClipRaiseEnd, config.ClipImpact, config.StrikeSeconds);
        if (target != null)
        {
            target.ReceiveHit();
            Hit?.Invoke(target);
        }
        yield return Tween(config.StrikeAngle, 0f, config.ClipImpact, 1f, config.RecoverSeconds);

        Finish();
    }

    private IEnumerator Tween(float from, float to, float clipFrom, float clipTo, float seconds)
    {
        for (float t = 0f; t < seconds; t += Time.deltaTime)
        {
            float progress = t / seconds;
            ShowPose(Mathf.Lerp(clipFrom, clipTo, progress), Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, progress)));
            yield return null;
        }
        ShowPose(clipTo, to);
    }

    private void ShowPose(float clipTime, float angle)
    {
        if (bodySwing)
        {
            // 몸 프레임만 고르면 도구 자세 목록(ToolCarryPoses)이 빈손 그림과 든 도구의 손잡이·각도를 맞춘다
            directionalAnimation.HoldOverride(FrontSwingState, BackSwingState, FrontSwingState, clipTime);
            return;
        }
        toolCarry.SetSwingPose(clipTime, angle);
    }

    private void Finish()
    {
        toolCarry.EndSwing();
        if (bodySwing)
        {
            directionalAnimation.EndOverride();
            bodySwing = false;
        }
        mover.enabled = true;
        IsSwinging = false;
        SwingEnded?.Invoke();
    }
}
