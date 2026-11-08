using UnityEngine;
using UnityEngine.UI;

// 지금 E로 상호작용할 대상(자원·샘물·설치물) 위에 "E"를 띄운다 (세부 기획서 002 Q3, 005).
// 모닥불·빗물받이처럼 상태가 있는 대상은 아래 줄에 남은 시간·고인 양을 덧붙인다 (세부 기획서 007).
// 화면 오버레이 캔버스라 매 프레임 월드 위치를 화면 좌표로 옮긴다.
// 카메라가 LateUpdate에서 플레이어를 따라가므로, 그 뒤 위치로 맞추려고 실행 순서를 늦춘다.
[DefaultExecutionOrder(100)]
public class GatherPromptUI : MonoBehaviour
{
    [SerializeField] private ResourceGatherer gatherer;
    [SerializeField] private GatheringConfig config;
    [SerializeField] private Camera worldCamera;
    [SerializeField] private RectTransform prompt;
    [SerializeField] private Text promptLabel;

    [Tooltip("상태 글자 줄. {0} = 상태 (작은 글씨)")]
    [SerializeField] private string detailFormat = "E\n<size=24>{0}</size>";

    [SerializeField] private string keyText = "E";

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

        // 남은 시간은 계속 바뀌므로 매 프레임 맞춘다
        string detail = target.GetPromptDetail();
        promptLabel.text = string.IsNullOrEmpty(detail) ? keyText : string.Format(detailFormat, detail);
    }
}
