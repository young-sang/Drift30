using UnityEngine;
using UnityEngine.InputSystem;

// 입력을 받아 Rigidbody2D 속도로 옮기는 로직만 맡는다. 그림 표현은 PlayerWalkVisual이 한다.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private PlayerMovementConfig config;
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private CircleCollider2D footCollider;

    private Vector2 input;

    // 걷기 표현이 매 프레임 읽는다. 물리 결과(벽에 막힘 포함)를 그대로 보여 주려고 실제 속도를 쓴다.
    public Vector2 CurrentVelocity => body.linearVelocity;

    private void Awake()
    {
        // 충돌 크기도 수치이므로 에셋 값으로 맞춘다
        footCollider.radius = config.ColliderRadius;
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
    }

    private void Update()
    {
        input = moveAction.action.ReadValue<Vector2>();
        // 키보드 대각선은 길이 1.41이라 정규화해야 직선과 속도가 같다. 스틱의 살짝 기울임은 그대로 둔다.
        if (input.sqrMagnitude > 1f)
        {
            input.Normalize();
        }
    }

    private void FixedUpdate()
    {
        // 가감속 없이 바로 최고 속도·바로 정지 (세부 기획서 001)
        body.linearVelocity = input * config.MoveSpeed;
    }
}
