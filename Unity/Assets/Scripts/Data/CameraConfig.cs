using UnityEngine;

// 카메라 수치 (세부 기획서 SYS-03). 각도·화각은 플레이 테스트로 조정할 값이라 에셋으로 뺐다.
[CreateAssetMenu(fileName = "CameraConfig", menuName = "Drift30/Camera Config")]
public class CameraConfig : ScriptableObject
{
    [Tooltip("땅을 내려다보는 각도 (도). 0 = 수평, 90 = 바로 위. SYS-03: 50")]
    [SerializeField] private float pitch = 50f;

    [Tooltip("세로 화각 (도). 작을수록 원근 왜곡이 줄어든다. SYS-03: 30")]
    [SerializeField] private float fieldOfView = 30f;

    [Tooltip("플레이어 위치에서 화면 가로에 보이는 칸 수. 001·SYS-03: 12")]
    [SerializeField] private float visibleTilesWidth = 12f;

    public float Pitch => pitch;
    public float FieldOfView => fieldOfView;
    public float VisibleTilesWidth => visibleTilesWidth;

    private void OnValidate()
    {
        pitch = Mathf.Clamp(pitch, 10f, 90f);
        fieldOfView = Mathf.Clamp(fieldOfView, 5f, 90f);
        visibleTilesWidth = Mathf.Clamp(visibleTilesWidth, 4f, 64f);
    }
}
