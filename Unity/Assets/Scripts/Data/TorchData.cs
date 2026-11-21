using UnityEngine;

// 횃불 (세부 기획서 LIT-01, GAME_SPEC 5-3). 타는 시간은 아이템(ItemData.burnSeconds)에, 빛은 여기에 둔다.
[CreateAssetMenu(fileName = "TorchData", menuName = "Drift30/Torch Data")]
public class TorchData : ScriptableObject
{
    [Tooltip("횃불 아이템. 손 칸에 이것이 있으면 빛이 켜지고 닳는다")]
    [SerializeField] private ItemData item;

    [Tooltip("들고 있을 때 밝히는 반경 (칸). 이 안은 어둠이 아니다. LIT-01 Q4-1: 2")]
    [SerializeField] private float lightRadius = 2f;

    [Tooltip("빛 가장자리의 부드러운 폭 (칸)")]
    [SerializeField] private float lightFeather = 0.7f;

    public ItemData Item => item;
    public float LightRadius => lightRadius;
    public float LightFeather => lightFeather;

    private void OnValidate()
    {
        lightRadius = Mathf.Max(0.5f, lightRadius);
        lightFeather = Mathf.Max(0f, lightFeather);
    }
}
