using UnityEngine;

// 지금 E로 상호작용할 대상(자원·샘물) 위에 "E"를 띄운다 (세부 기획서 002 Q3, 005).
// 화면 오버레이 캔버스라 매 프레임 월드 위치를 화면 좌표로 옮긴다.
// 카메라가 LateUpdate에서 플레이어를 따라가므로, 그 뒤 위치로 맞추려고 실행 순서를 늦춘다.
[DefaultExecutionOrder(100)]
public class GatherPromptUI : MonoBehaviour
{
    [SerializeField] private ResourceGatherer gatherer;
    [SerializeField] private GatheringConfig config;
    [SerializeField] private Camera worldCamera;
    [SerializeField] private RectTransform prompt;

    private void OnEnable()
    {
        gatherer.TargetChanged += HandleTargetChanged;
        HandleTargetChanged(gatherer.CurrentTarget);
    }

    private void OnDisable()
    {
        gatherer.TargetChanged -= HandleTargetChanged;
    }

    private void HandleTargetChanged(Interactable target)
    {
        prompt.gameObject.SetActive(target != null);
    }

    private void LateUpdate()
    {
        Interactable target = gatherer.CurrentTarget;
        if (target == null)
        {
            return;
        }

        Vector3 world = (Vector3)target.GetPromptAnchor(gatherer.transform.position) + Vector3.up * config.PromptHeight;
        prompt.position = worldCamera.WorldToScreenPoint(world);
    }
}
