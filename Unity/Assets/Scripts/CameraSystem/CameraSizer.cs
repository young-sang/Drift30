using UnityEngine;

// CameraConfig의 "가로 칸 수"가 늘 화면 가로에 맞게 직교 크기를 정한다.
// ART-01에서 손그림(Bilinear) 그림으로 바꾸며 Pixel Perfect Camera를 뺐다.
// 정수 배율이 필요 없어졌으니 창 비율이 바뀌어도 여백 없이 가로 칸 수만 지킨다.
[RequireComponent(typeof(Camera))]
public class CameraSizer : MonoBehaviour
{
    [SerializeField] private CameraConfig config;
    [SerializeField] private Camera targetCamera;

    private float appliedAspect = -1f;

    private void Awake()
    {
        Apply();
    }

    private void OnValidate()
    {
        // 에디터에서 값을 바꾸면 바로 보이게 한다
        if (config != null && targetCamera != null)
        {
            Apply();
        }
    }

    private void LateUpdate()
    {
        // 창 크기를 바꾸면 비율이 바뀌므로 다시 맞춘다
        if (!Mathf.Approximately(targetCamera.aspect, appliedAspect))
        {
            Apply();
        }
    }

    private void Apply()
    {
        appliedAspect = targetCamera.aspect;
        targetCamera.orthographicSize = config.VisibleTilesWidth / appliedAspect * 0.5f;
    }
}
