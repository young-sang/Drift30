using UnityEngine;
using UnityEngine.InputSystem;

// 입력을 받아 땅 평면(X·Z) 위 Rigidbody 속도로 옮기는 로직만 맡는다 (세부 기획서 SYS-03).
// 화면 위 = 북쪽 = +Z. 방향별 애니메이션은 별도 컴포넌트가 맡는다.
[RequireComponent(typeof(Rigidbody))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private PlayerMovementConfig config;
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private Rigidbody body;
    [SerializeField] private CapsuleCollider bodyCollider;

    private Vector2 input;
    private InputAction moveAction;

    // 그림 표현이 매 프레임 읽는다. 물리 결과(벽에 막힘 포함)를 그대로 보여 주려고 실제 속도를 쓴다.
    public Vector3 CurrentVelocity => body.linearVelocity;

    private void Awake()
    {
        moveAction = actions.FindAction("Player/Move", throwIfNotFound: true);
        // 충돌 크기도 수치이므로 에셋 값으로 맞춘다
        bodyCollider.radius = config.ColliderRadius;
        // 땅 위에서만 움직이므로 높이와 회전은 물리가 바꾸지 못하게 묶는다
        body.useGravity = false;
        body.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
    }

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        input = Vector2.zero;
        body.linearVelocity = Vector3.zero;
    }

    private void Update()
    {
        input = moveAction.ReadValue<Vector2>();
        // 키보드 대각선은 길이 1.41이라 정규화해야 직선과 속도가 같다. 스틱의 살짝 기울임은 그대로 둔다.
        if (input.sqrMagnitude > 1f)
        {
            input.Normalize();
        }
    }

    private void FixedUpdate()
    {
        // 가감속 없이 바로 최고 속도·바로 정지 (세부 기획서 001)
        body.linearVelocity = new Vector3(input.x, 0f, input.y) * config.MoveSpeed;
    }
}
