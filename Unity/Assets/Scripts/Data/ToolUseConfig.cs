using UnityEngine;

// 도구 휘두르기 수치 (세부 기획서 ACT-01). 손맛은 플레이로 조정할 값이라 에셋으로 뺐다.
[CreateAssetMenu(fileName = "ToolUseConfig", menuName = "Drift30/Tool Use Config")]
public class ToolUseConfig : ScriptableObject
{
    [Tooltip("플레이어 중심에서 대상 충돌체 가장자리까지 이 거리(칸) 안이면 휘두를 수 있다. ACT-01: 1.2")]
    [SerializeField] private float reach = 1.2f;

    [Tooltip("들어 올리는 시간 (초). ACT-01: 0.2")]
    [SerializeField] private float raiseSeconds = 0.2f;

    [Tooltip("내려치는 시간 (초). 끝나는 순간이 타격이다. ACT-01: 0.1 (타격 = 시작 후 0.3초)")]
    [SerializeField] private float strikeSeconds = 0.1f;

    [Tooltip("타격 뒤 들고 있던 자세로 돌아오는 시간 (초). ACT-01: 0.15")]
    [SerializeField] private float recoverSeconds = 0.15f;

    [Tooltip("임시 휘두르기: 들어 올렸을 때 도구를 뒤로 젖히는 각도 (도). ART-03 애니메이션이 오면 쓰지 않는다")]
    [SerializeField] private float raiseAngle = 70f;

    [Tooltip("임시 휘두르기: 내려쳤을 때 도구를 앞으로 숙이는 각도 (도)")]
    [SerializeField] private float strikeAngle = -45f;

    [Header("측면 휘두르기 클립 (ART-03, 0~1 = 클립 처음~끝)")]
    [Tooltip("들어 올림이 끝나는 클립 위치. SideSwing_03(가장 높이 든 자세)까지: 0.48")]
    [SerializeField] private float clipRaiseEnd = 0.48f;

    [Tooltip("타격 순간의 클립 위치. 도끼날이 대상에 닿는 SideSwing_06: 0.78")]
    [SerializeField] private float clipImpact = 0.78f;

    [Header("안내 (GAME_SPEC 5-2, FIX-01)")]
    [Tooltip("손 닿는 곳에 나무가 있는데 돌도끼가 없을 때")]
    [SerializeField] private string needAxeMessage = "도끼가 있어야 해.";

    [Tooltip("손 닿는 곳에 돌무더기가 있는데 곡괭이가 없을 때")]
    [SerializeField] private string needPickaxeMessage = "곡괭이가 있어야 해.";

    [Tooltip("손 닿는 곳에 들개만 있는데 돌창이 없을 때 (THR-01: 돌도끼·곡괭이로는 맞힐 수 없음)")]
    [SerializeField] private string needSpearMessage = "창이 있어야 해.";

    public float Reach => reach;

    public string NeedToolMessage(PlayerToolCarry.Tool tool)
    {
        switch (tool)
        {
            case PlayerToolCarry.Tool.StoneAxe:
                return needAxeMessage;
            case PlayerToolCarry.Tool.Pickaxe:
                return needPickaxeMessage;
            case PlayerToolCarry.Tool.Spear:
                return needSpearMessage;
            default:
                return string.Empty;
        }
    }
    public float ClipRaiseEnd => clipRaiseEnd;
    public float ClipImpact => clipImpact;
    public float RaiseSeconds => raiseSeconds;
    public float StrikeSeconds => strikeSeconds;
    public float RecoverSeconds => recoverSeconds;
    public float RaiseAngle => raiseAngle;
    public float StrikeAngle => strikeAngle;

    private void OnValidate()
    {
        reach = Mathf.Max(0.1f, reach);
        raiseSeconds = Mathf.Max(0.01f, raiseSeconds);
        strikeSeconds = Mathf.Max(0.01f, strikeSeconds);
        recoverSeconds = Mathf.Max(0.01f, recoverSeconds);
        clipRaiseEnd = Mathf.Clamp(clipRaiseEnd, 0.05f, 0.9f);
        clipImpact = Mathf.Clamp(clipImpact, clipRaiseEnd + 0.01f, 0.99f);
    }
}
