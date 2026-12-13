using UnityEngine;

// 손에 든 도구 그림 칸이 지금 어느 각도 그림을 보여야 하는지 담는다 (CHAR-02).
// 값은 애니메이션 클립이 키로 바꾼다(휘두르기 중 날이 화면 쪽을 향하는 순간 등).
// 그림을 실제로 바꿔 끼우는 일은 PlayerToolCarry가 한다. 도구마다 그림 묶음이 달라서다
[DisallowMultipleComponent]
public sealed class ToolView : MonoBehaviour
{
    // 0 옆모습, 1 날 쪽에서 본 모습, 2 화면 쪽을 향한 모습.
    // 애니메이션 커브가 정수 필드를 다루기 불편해 float로 두고 반올림해 읽는다
    [SerializeField] private float view;

    public int View => Mathf.RoundToInt(view);
}
