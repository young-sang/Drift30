using UnityEngine;

// 카메라 수치. 화면 범위는 바뀔 가능성이 높다는 피드백이 있어 값 하나로 바꿀 수 있게 했다.
[CreateAssetMenu(fileName = "CameraConfig", menuName = "Drift30/Camera Config")]
public class CameraConfig : ScriptableObject
{
    [Tooltip("화면에 보이는 가로 칸 수. 세부 기획서 001: 12 (1080p에서 10배)")]
    [SerializeField] private int visibleTilesWidth = 12;

    [Tooltip("카메라가 따라오는 지연 시간 (초). 0이면 딱 붙어 따라간다")]
    [SerializeField] private float followSmoothTime = 0.15f;

    public int VisibleTilesWidth => visibleTilesWidth;
    public float FollowSmoothTime => followSmoothTime;

    private void OnValidate()
    {
        visibleTilesWidth = Mathf.Clamp(visibleTilesWidth, 8, 64);
        followSmoothTime = Mathf.Max(0f, followSmoothTime);
    }
}
