using UnityEngine;
using UnityEngine.Rendering.Universal;

// CameraConfig의 "가로 칸 수"를 Pixel Perfect Camera 기준 해상도로 바꾼다.
// 화면 범위를 에셋 값 하나로 바꾸면서도 정수 배율(픽셀 번짐 없음)을 지키기 위해서다.
[RequireComponent(typeof(PixelPerfectCamera))]
public class PixelCameraSizer : MonoBehaviour
{
    // 기준 화면 비율. 1920×1080 등 16:9 화면에서 배율이 정수로 떨어진다.
    private const float AspectWidth = 16f;
    private const float AspectHeight = 9f;

    [SerializeField] private CameraConfig config;
    [SerializeField] private PixelPerfectCamera pixelPerfectCamera;

    private void Awake()
    {
        Apply();
    }

    private void OnValidate()
    {
        // 에디터에서 값을 바꾸면 바로 보이게 한다
        if (config != null && pixelPerfectCamera != null)
        {
            Apply();
        }
    }

    private void Apply()
    {
        int ppu = pixelPerfectCamera.assetsPPU;
        int width = config.VisibleTilesWidth * ppu;
        int height = Mathf.RoundToInt(width * AspectHeight / AspectWidth);
        // 세로가 홀수면 카메라 중심이 반 픽셀 어긋나, 간격 없는 타일 시트에서 옆 타일의
        // 테두리가 섞여 검은 가로줄이 생긴다. 항상 짝수로 맞춘다.
        if (height % 2 == 1)
        {
            height += 1;
        }
        pixelPerfectCamera.refResolutionX = width;
        pixelPerfectCamera.refResolutionY = height;
    }
}
