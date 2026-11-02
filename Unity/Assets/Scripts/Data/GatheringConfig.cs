using UnityEngine;

// 채집 공통 수치와 연출 값. 자원별 값은 ResourceNodeData에 있다.
[CreateAssetMenu(fileName = "GatheringConfig", menuName = "Drift30/Gathering Config")]
public class GatheringConfig : ScriptableObject
{
    [Header("감지·입력")]
    [Tooltip("플레이어 중심에서 자원을 찾는 반경 (칸). 세부 기획서 002: 1.2")]
    [SerializeField] private float detectRadius = 1.2f;

    [Tooltip("연속 채집 최소 간격 (초). 큰 나무 3번 치기가 한순간에 끝나지 않게")]
    [SerializeField] private float gatherCooldown = 0.3f;

    [Header("문구")]
    [Tooltip("채집·제작으로 얻었을 때. {0} = 개수, {1} = 아이템 이름")]
    [SerializeField] private string gatheredFormat = "+{0} {1}";

    [Tooltip("샘에서 물병을 채웠을 때. {0} = 아이템 이름")]
    [SerializeField] private string containerFilledFormat = "{0}을 채웠다";

    [Header("연출")]
    [Tooltip("머리 위 글자가 보이는 시간 (초)")]
    [SerializeField] private float floatingTextDuration = 1f;

    [Tooltip("머리 위 글자가 떠오르는 높이 (칸)")]
    [SerializeField] private float floatingTextRise = 0.75f;

    [Tooltip("머리 위 글자가 처음 뜨는 높이 (플레이어 발에서, 칸)")]
    [SerializeField] private float floatingTextStartHeight = 1.2f;

    [Tooltip("E 표시 높이 (자원 밑동에서, 칸)")]
    [SerializeField] private float promptHeight = 1.2f;

    [Tooltip("맞을 때 흔들리는 시간 (초)")]
    [SerializeField] private float hitShakeDuration = 0.2f;

    [Tooltip("맞을 때 흔들리는 폭 (유닛). 0.0625 = 1픽셀")]
    [SerializeField] private float hitShakeAmplitude = 0.0625f;

    public float DetectRadius => detectRadius;
    public float GatherCooldown => gatherCooldown;
    public string GatheredFormat => gatheredFormat;
    public string ContainerFilledFormat => containerFilledFormat;
    public float FloatingTextDuration => floatingTextDuration;
    public float FloatingTextRise => floatingTextRise;
    public float FloatingTextStartHeight => floatingTextStartHeight;
    public float PromptHeight => promptHeight;
    public float HitShakeDuration => hitShakeDuration;
    public float HitShakeAmplitude => hitShakeAmplitude;

    private void OnValidate()
    {
        detectRadius = Mathf.Max(0.1f, detectRadius);
        gatherCooldown = Mathf.Max(0f, gatherCooldown);
        floatingTextDuration = Mathf.Max(0.1f, floatingTextDuration);
        hitShakeDuration = Mathf.Max(0f, hitShakeDuration);
    }
}
