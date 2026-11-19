using UnityEngine;

// 원근 카메라를 정해진 각도로 플레이어 뒤 위쪽에 두고 지연 없이 따라간다 (세부 기획서 SYS-03).
// 창 비율이 바뀌어도 플레이어 위치에서 가로 칸 수가 같게 보이도록 매 프레임 거리를 다시 구한다.
[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Camera cam;
    [SerializeField] private CameraConfig config;

    private void Start()
    {
        LateUpdate();
    }

    private void LateUpdate()
    {
        cam.orthographic = false;
        cam.fieldOfView = config.FieldOfView;

        // 세로 화각과 화면 비율로 가로 화각을 구하고, 그 폭이 칸 수만큼 되는 거리를 잡는다
        float halfVertical = config.FieldOfView * 0.5f * Mathf.Deg2Rad;
        float halfHorizontal = Mathf.Atan(Mathf.Tan(halfVertical) * cam.aspect);
        float distance = config.VisibleTilesWidth * 0.5f / Mathf.Tan(halfHorizontal);

        Quaternion rotation = Quaternion.Euler(config.Pitch, 0f, 0f);
        transform.rotation = rotation;
        transform.position = target.position - rotation * Vector3.forward * distance;
    }
}
