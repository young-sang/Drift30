using UnityEngine;

// 제작대·모닥불을 놓거나 씨앗을 심으면 아래에서 자라나듯 나타나게 한다 (세부 기획서 UX-02 R4).
// 놓기 로직(PlayerPlacer)의 Placed 신호만 받는다. 저장에서 다시 만든 것은 이 신호가 없어 그대로 나타난다.
public class PlaceFeel : MonoBehaviour
{
    [SerializeField] private PlayerPlacer placer;
    [SerializeField] private FeelConfig feel;

    private void OnEnable()
    {
        placer.Placed += HandlePlaced;
    }

    private void OnDisable()
    {
        placer.Placed -= HandlePlaced;
    }

    private void HandlePlaced(GameObject placed)
    {
        // 밑동이 뿌리(루트) 위치에 있으므로 루트를 세로로 키우면 땅에서 솟아난다
        FeelTween.On(placed.transform).Grow(feel);
    }
}
