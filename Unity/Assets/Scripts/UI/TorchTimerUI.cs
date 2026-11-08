using UnityEngine;
using UnityEngine.UI;

// 횃불이 켜진 동안 왼쪽 위 생존 바 아래에 "횃불 3:20"을 보인다 (세부 기획서 008 5장).
public class TorchTimerUI : MonoBehaviour
{
    [SerializeField] private TorchHolder torchHolder;
    [SerializeField] private Text label;

    [Tooltip("{0} = 아이템 이름, {1} = 분, {2} = 초(두 자리)")]
    [SerializeField] private string format = "{0} {1}:{2:00}";

    private void Update()
    {
        bool lit = torchHolder.IsLit;
        label.enabled = lit;
        if (!lit)
        {
            return;
        }
        // 0:00이 보이는 순간 없이 꺼지도록 올림한다
        int seconds = Mathf.CeilToInt(torchHolder.RemainingSeconds);
        label.text = string.Format(format, torchHolder.CurrentItem.DisplayName, seconds / 60, seconds % 60);
    }
}
