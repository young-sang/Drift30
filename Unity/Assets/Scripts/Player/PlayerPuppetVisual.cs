using UnityEngine;

// 이동 속도를 보고 선원 퍼펫(정면·측면·후면) 중 하나를 켜고 대기·걷기를 고른다 (세부 기획서 SYS-03).
// 왼쪽은 측면 퍼펫을 X축으로 뒤집는다. 2D 그림이 납작해 보이지 않게 카메라 기울기만큼 기울여 세운다.
public class PlayerPuppetVisual : MonoBehaviour
{
    private static readonly int LocomotionId = Animator.StringToHash("Locomotion");

    private enum Facing
    {
        Front,
        Back,
        Side
    }

    [SerializeField] private PlayerMover mover;
    [SerializeField] private PlayerMovementConfig config;
    [SerializeField] private CameraConfig cameraConfig;

    [Tooltip("퍼펫 셋을 담은 묶음. 이 묶음을 기울인다")]
    [SerializeField] private Transform tiltRoot;

    [SerializeField] private Animator front;
    [SerializeField] private Animator side;
    [SerializeField] private Animator back;

    // 처음엔 카메라를 보고 서 있다
    private Facing facing = Facing.Front;
    private bool faceLeft;

    private void LateUpdate()
    {
        Vector3 velocity = mover.CurrentVelocity;
        bool moving = new Vector2(velocity.x, velocity.z).magnitude > config.IdleSpeed;
        if (moving)
        {
            // 대각선은 가로·세로 중 큰 쪽으로 정한다. 같으면 옆모습이 걷는 방향을 더 잘 보여 준다
            if (Mathf.Abs(velocity.x) >= Mathf.Abs(velocity.z))
            {
                facing = Facing.Side;
                faceLeft = velocity.x < 0f;
            }
            else
            {
                facing = velocity.z > 0f ? Facing.Back : Facing.Front;
            }
        }

        Show(front, facing == Facing.Front, moving);
        Show(back, facing == Facing.Back, moving);
        Show(side, facing == Facing.Side, moving);

        Vector3 scale = side.transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (faceLeft ? -1f : 1f);
        side.transform.localScale = scale;

        // 그림 면이 카메라 화면과 나란하도록 카메라와 같은 각도로 기울인다.
        // 기울이면 발이 땅 아래로 내려가므로, 기울인 위쪽 방향으로 발 거리만큼 올린다
        Quaternion tilt = Quaternion.Euler(cameraConfig.Pitch, 0f, 0f);
        tiltRoot.localRotation = tilt;
        tiltRoot.localScale = Vector3.one * config.PuppetScale;
        tiltRoot.localPosition = tilt * Vector3.up * (config.PuppetFootOffset * config.PuppetScale);
    }

    private static void Show(Animator puppet, bool active, bool moving)
    {
        if (puppet.gameObject.activeSelf != active)
        {
            puppet.gameObject.SetActive(active);
        }
        if (active)
        {
            // 0 대기, 1 걷기. 2(달리기)는 쓰지 않는다
            puppet.SetFloat(LocomotionId, moving ? 1f : 0f);
        }
    }
}
