using UnityEngine;
using UnityEngine.UI;

// 쉬는 동안 화면을 살짝 어둡게 덮는다 (세부 기획서 008 5장). 클릭은 막지 않는다.
public class RestOverlayUI : MonoBehaviour
{
    [SerializeField] private ShelterRest shelterRest;
    [SerializeField] private Image overlay;

    private void OnEnable()
    {
        shelterRest.RestingChanged += HandleRestingChanged;
        HandleRestingChanged(shelterRest.IsResting);
    }

    private void OnDisable()
    {
        shelterRest.RestingChanged -= HandleRestingChanged;
    }

    private void HandleRestingChanged(bool resting)
    {
        overlay.enabled = resting;
    }
}
