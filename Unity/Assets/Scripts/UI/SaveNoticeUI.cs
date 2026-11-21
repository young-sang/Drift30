using UnityEngine;
using UnityEngine.UI;

// 저장할 때 잠깐 "저장됨"을 띄운다 (세부 기획서 SAV-01). 메뉴로 시간이 멈춰도 보이게 화면 시간으로 잰다.
public class SaveNoticeUI : MonoBehaviour
{
    [SerializeField] private SaveManager saveManager;
    [SerializeField] private MenuConfig config;
    [SerializeField] private Text label;

    private float hideAt;

    private void OnEnable()
    {
        saveManager.Saved += Show;
        label.enabled = false;
    }

    private void OnDisable()
    {
        saveManager.Saved -= Show;
    }

    private void Show()
    {
        label.text = config.SavedText;
        label.enabled = true;
        hideAt = Time.unscaledTime + config.SavedSeconds;
    }

    private void LateUpdate()
    {
        if (label.enabled && Time.unscaledTime >= hideAt)
        {
            label.enabled = false;
        }
    }
}
