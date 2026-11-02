using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

// 플레이어를 부드럽게 따라가되 지도 바깥은 보이지 않게 한다.
// 경계를 Tilemap에서 직접 계산하므로 맵 크기가 바뀌어도 다시 맞출 필요가 없다.
[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private CameraConfig config;
    [SerializeField] private Transform target;
    [Tooltip("지도 전체를 덮는 Tilemap. 이 크기가 카메라 이동 한계가 된다")]
    [SerializeField] private Tilemap boundsTilemap;
    [SerializeField] private Camera cam;
    [SerializeField] private PixelPerfectCamera pixelPerfectCamera;

    private Bounds mapBounds;
    private Vector3 smoothVelocity;

    private void Start()
    {
        // 지운 타일 자리가 경계에 남지 않게 실제 타일 범위로 줄인다
        boundsTilemap.CompressBounds();
        Bounds local = boundsTilemap.localBounds;
        mapBounds = new Bounds(boundsTilemap.transform.TransformPoint(local.center), local.size);

        // 첫 화면부터 플레이어 위치에서 시작해 카메라가 날아오는 모습이 보이지 않게 한다
        transform.position = Clamp(WithCameraZ(target.position));
    }

    private void LateUpdate()
    {
        Vector3 desired = WithCameraZ(target.position);
        Vector3 next = Vector3.SmoothDamp(transform.position, desired, ref smoothVelocity, config.FollowSmoothTime);
        next = Clamp(next);
        // 카메라를 픽셀 격자에 맞춰 타일 이음매가 떨리지 않게 한다
        next = pixelPerfectCamera.RoundToPixel(next);
        transform.position = next;
    }

    private Vector3 WithCameraZ(Vector3 point)
    {
        return new Vector3(point.x, point.y, transform.position.z);
    }

    private Vector3 Clamp(Vector3 position)
    {
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        position.x = ClampAxis(position.x, mapBounds.min.x, mapBounds.max.x, halfWidth);
        position.y = ClampAxis(position.y, mapBounds.min.y, mapBounds.max.y, halfHeight);
        return position;
    }

    private static float ClampAxis(float value, float min, float max, float halfView)
    {
        // 지도가 화면보다 작은 축은 지도 가운데에 고정한다
        if (max - min <= halfView * 2f)
        {
            return (min + max) * 0.5f;
        }
        return Mathf.Clamp(value, min + halfView, max - halfView);
    }
}
