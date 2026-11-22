using UnityEngine;

// 도구로 맞힐 때 한 번 재생하는 효과 그림 (세부 기획서 UX-02, 피드백 ②: 코드 움직임 대신 그림).
// 그림은 다른 도구가 그린 프레임 시트를 잘라 넣는다. 프레임이 비어 있으면 아무것도 재생하지 않는다.
[CreateAssetMenu(fileName = "HitEffect", menuName = "Drift30/Hit Effect Data")]
public class HitEffectData : ScriptableObject
{
    [Tooltip("재생할 프레임 (시트를 잘라 순서대로). 비우면 재생 안 함")]
    [SerializeField] private Sprite[] frames = new Sprite[0];

    [Tooltip("초당 프레임. UX-02: 12")]
    [SerializeField] private float framesPerSecond = 12f;

    [Tooltip("화면에 보이는 프레임 한 장의 가로 폭 (칸). UX-02: 1.0")]
    [SerializeField] private float widthInCells = 1f;

    [Tooltip("대상 그림의 밑동에서 효과 가운데까지 그림 위쪽으로 떨어진 거리 (칸)")]
    [SerializeField] private float heightAbove = 0.5f;

    [Tooltip("대상 그림의 밑동에서 효과 가운데까지 그림 오른쪽으로 떨어진 거리 (칸)")]
    [SerializeField] private float horizontalOffset;

    [Tooltip("3D 렌더러에서 보이는 내장 Sprites-Default 재질")]
    [SerializeField] private Material material;
    [SerializeField] private CameraConfig cameraConfig;

    public Sprite[] Frames => frames;
    public float FramesPerSecond => framesPerSecond;
    public float WidthInCells => widthInCells;
    public float HeightAbove => heightAbove;
    public float HorizontalOffset => horizontalOffset;
    public Material Material => material;
    public CameraConfig CameraConfig => cameraConfig;

    private void OnValidate()
    {
        framesPerSecond = Mathf.Max(1f, framesPerSecond);
        widthInCells = Mathf.Max(0.05f, widthInCells);
    }
}
