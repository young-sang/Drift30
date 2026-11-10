using UnityEngine;

// 이동 방향에 맞는 걷기 프레임을 보여 준다 (ART-01: 정면·뒷모습·옆모습 × 4프레임).
// 왼쪽은 따로 그리지 않고 옆모습(오른쪽)을 뒤집어 쓴다.
// 멈추면 마지막으로 본 방향의 0번 프레임(서 있기)으로 돌아간다.
public class PlayerWalkVisual : MonoBehaviour
{
    private const float WalkThreshold = 0.01f;

    [SerializeField] private PlayerMovementConfig config;
    [SerializeField] private PlayerMover mover;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Tooltip("아래(정면)로 걸을 때 프레임")]
    [SerializeField] private Sprite[] frontFrames;

    [Tooltip("위(뒷모습)로 걸을 때 프레임")]
    [SerializeField] private Sprite[] backFrames;

    [Tooltip("오른쪽(옆모습)으로 걸을 때 프레임. 왼쪽은 뒤집어 쓴다")]
    [SerializeField] private Sprite[] sideFrames;

    private Sprite[] currentFrames;
    private bool facingLeft;
    private float walkTime;

    private void Awake()
    {
        currentFrames = frontFrames;
    }

    private void LateUpdate()
    {
        Vector2 velocity = mover.CurrentVelocity;
        bool walking = velocity.sqrMagnitude > WalkThreshold * WalkThreshold;

        if (walking)
        {
            // 대각선은 더 크게 움직이는 축을 따른다. 같으면 옆모습이 걷는 느낌이 더 분명하다
            if (Mathf.Abs(velocity.x) >= Mathf.Abs(velocity.y))
            {
                currentFrames = sideFrames;
                facingLeft = velocity.x < 0f;
            }
            else
            {
                currentFrames = velocity.y > 0f ? backFrames : frontFrames;
                facingLeft = false;
            }
            walkTime += Time.deltaTime;
        }
        else
        {
            walkTime = 0f;
        }

        spriteRenderer.flipX = facingLeft;
        if (currentFrames == null || currentFrames.Length == 0)
        {
            return;
        }
        int frame = walking ? Mathf.FloorToInt(walkTime / config.WalkFrameInterval) % currentFrames.Length : 0;
        spriteRenderer.sprite = currentFrames[frame];
    }
}
