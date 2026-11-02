using UnityEngine;

// 걷기 프레임이 없는 한 장짜리 캐릭터라, 좌우 뒤집기와 통통 튀기로 걷는 느낌을 낸다.
// 충돌체가 있는 부모는 움직이지 않고 그림(자식)만 움직여 물리에 영향을 주지 않는다.
public class PlayerWalkVisual : MonoBehaviour
{
    private const float WalkThreshold = 0.01f;

    [SerializeField] private PlayerMovementConfig config;
    [SerializeField] private PlayerMover mover;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Tooltip("원본 그림이 오른쪽을 보고 있으면 체크. 캐릭터 그림을 바꿀 때 맞춘다")]
    [SerializeField] private bool spriteFacesRight = true;

    [Tooltip("튀는 높이를 픽셀 단위로 맞추기 위한 값. 아트 임포트 PPU와 같아야 한다")]
    [SerializeField] private float pixelsPerUnit = 16f;

    private float walkTime;

    private void LateUpdate()
    {
        Vector2 velocity = mover.CurrentVelocity;

        if (velocity.x > WalkThreshold)
        {
            spriteRenderer.flipX = !spriteFacesRight;
        }
        else if (velocity.x < -WalkThreshold)
        {
            spriteRenderer.flipX = spriteFacesRight;
        }
        // 위아래로만 움직일 때는 마지막으로 본 방향을 유지한다

        float bob = 0f;
        if (velocity.sqrMagnitude > WalkThreshold * WalkThreshold)
        {
            walkTime += Time.deltaTime;
            // |sin|은 반 주기마다 한 번 튀므로 π × 빈도로 1초에 빈도만큼 튄다
            bob = config.BobHeight * Mathf.Abs(Mathf.Sin(Mathf.PI * config.BobFrequency * walkTime));
            // 픽셀 아트가 번지지 않게 1픽셀 단위로 맞춘다
            bob = Mathf.Round(bob * pixelsPerUnit) / pixelsPerUnit;
        }
        else
        {
            walkTime = 0f;
        }

        transform.localPosition = new Vector3(0f, bob, 0f);
    }
}
