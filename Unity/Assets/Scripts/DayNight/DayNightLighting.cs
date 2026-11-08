using UnityEngine;
using UnityEngine.Rendering.Universal;

// 전역 조명(Global Light 2D) 세기를 시간대 밝기에 맞춘다 (GAME_SPEC 5-5).
// 밤 0.15에서는 모닥불·횃불 빛 안만 보인다 (세부 기획서 008 Q4).
public class DayNightLighting : MonoBehaviour
{
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private Light2D globalLight;

    private void LateUpdate()
    {
        // 새벽·해질녘은 매 순간 바뀌므로 event 대신 매 프레임 읽는다
        float brightness = timeManager.Brightness;

        // 기획서 밝기는 눈에 보이는 밝기다. Linear 색 공간에서 세기 0.15를 그대로 넣으면
        // 화면에는 약 42% 밝기로 보여 밤이 어둡지 않으므로, 감마 값을 Linear 값으로 바꿔 넣는다
        if (QualitySettings.activeColorSpace == ColorSpace.Linear)
        {
            brightness = Mathf.GammaToLinearSpace(brightness);
        }
        globalLight.intensity = brightness;
    }
}
