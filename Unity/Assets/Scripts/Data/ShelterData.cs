using UnityEngine;

// 접어 지고 다니는 잠자리 한 종류 (세부 기획서 NOM-01 임시 은신처, DIR-02 6장 텐트 단계).
// 다음 단계의 가죽 텐트·천 텐트는 이 SO를 하나 더 만들고 값만 바꿔 쓴다.
// 쓸 수 있는 횟수(3밤)는 인벤토리 막대가 아이템만 보고 그리므로 아이템(ItemData.useCount)에 둔다 — 횃불의 타는 시간과 같은 자리.
[CreateAssetMenu(fileName = "ShelterData", menuName = "Drift30/Shelter Data")]
public class ShelterData : ScriptableObject
{
    [Tooltip("접은 모습의 아이템. 거두면 이것이 인벤토리에 들어온다")]
    [SerializeField] private ItemData item;

    [Tooltip("자는 동안 시간이 흐르는 배율. NOM-01: ×20 (밤 140초가 약 7초)")]
    [SerializeField] private float sleepTimeScale = 20f;

    [Header("[E] 안내 옆 말")]
    [SerializeField] private string sleepPrompt = "자기";
    [SerializeField] private string packPrompt = "거두기";

    [Header("문구")]
    [Tooltip("자는 동안 화면 가운데 글자")]
    [SerializeField] private string sleepingText = "잠들었다…";
    [SerializeField] private string wokeText = "잘 잤다.";
    [SerializeField] private string packedText = "은신처를 챙겼어.";
    [SerializeField] private string fullText = "짐이 꽉 찼어.";
    [SerializeField] private string collapsedText = "은신처가 무너졌어.";

    [Header("자는 화면")]
    [Tooltip("자는 동안 화면을 덮는 색 (알파 = 진하기)")]
    [SerializeField] private Color sleepCoverColor = new Color(0.02f, 0.03f, 0.06f, 0.88f);

    public ItemData Item => item;
    public float SleepTimeScale => sleepTimeScale;
    public string SleepPrompt => sleepPrompt;
    public string PackPrompt => packPrompt;
    public string SleepingText => sleepingText;
    public string WokeText => wokeText;
    public string PackedText => packedText;
    public string FullText => fullText;
    public string CollapsedText => collapsedText;
    public Color SleepCoverColor => sleepCoverColor;

    // 쓸 수 있는 횟수 (아이템에서 읽는다). 아이템이 없거나 0이면 닳지 않는다
    public int Nights => item != null ? item.UseCount : 0;

    private void OnValidate()
    {
        sleepTimeScale = Mathf.Max(1f, sleepTimeScale);
    }
}
