using UnityEngine;

// 땅 위에 세운 2D 그림(나무·돌 등)을 카메라 기울기만큼 기울여, 원근 카메라에서 납작해 보이지 않게 한다 (SYS-03 방식).
// 그림의 기준점이 밑동에 있으므로 기준점을 축으로 기울이면 밑동은 땅에 붙은 채로 남는다.
// 에디터에서도 바로 같은 모습으로 보이도록 항상 실행한다.
[ExecuteAlways]
public class CameraFacingSprite : MonoBehaviour
{
    [SerializeField] private CameraConfig cameraConfig;

    // 런타임에 만든 그림(떨어진 아이템 등)에 설정을 넘길 때 쓴다
    public void SetConfig(CameraConfig config)
    {
        cameraConfig = config;
        Apply();
    }

    private void OnEnable()
    {
        Apply();
    }

    private void LateUpdate()
    {
        // 카메라 각도를 플레이 중에 바꿔 볼 수 있게 매 프레임 맞춘다
        Apply();
    }

    private void Apply()
    {
        if (cameraConfig == null)
        {
            return;
        }
        transform.localRotation = Quaternion.Euler(cameraConfig.Pitch, 0f, 0f);
    }
}
