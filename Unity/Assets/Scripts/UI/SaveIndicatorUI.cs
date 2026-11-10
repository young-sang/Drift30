using UnityEngine;
using UnityEngine.UI;

// 새벽 자동 저장이 끝나면 오른쪽 아래에 "저장됨"을 잠깐 보인다 (세부 기획서 009).
// 디버그 배속에서도 읽을 수 있게 실제 시간으로 잰다.
public class SaveIndicatorUI : MonoBehaviour
{
    [SerializeField] private GameSaver saver;
    [SerializeField] private SaveConfig config;
    [SerializeField] private Text label;

    private float hideAt;

    private void Awake()
    {
        label.enabled = false;
    }

    private void OnEnable()
    {
        saver.Saved += HandleSaved;
    }

    private void OnDisable()
    {
        saver.Saved -= HandleSaved;
    }

    private void HandleSaved()
    {
        label.text = config.SavedText;
        label.enabled = true;
        hideAt = Time.unscaledTime + config.SavedShowSeconds;
    }

    private void Update()
    {
        if (label.enabled && Time.unscaledTime >= hideAt)
        {
            label.enabled = false;
        }
    }
}
