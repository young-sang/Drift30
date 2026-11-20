using UnityEngine;
using UnityEngine.UI;

// 밤에 땅·그림을 어둡게 덮는 막 (세부 기획서 TIM-01·CRF-03).
// 땅과 그림은 빛을 받지 않는 재질이라 Global Light 대신 화면 덮개를 쓴다.
// 이 막은 HUD보다 정렬 순서가 낮은 캔버스에 있어 UI는 밝게 남는다.
// 켜진 빛(NightLight)마다 땅 위 원이 화면에서 보이는 타원을 구해 셰이더에 넘겨 그 둘레만 뚫는다.
public class NightOverlayUI : MonoBehaviour
{
    private const int MaxLights = 8;

    private static readonly int LightCountId = Shader.PropertyToID("_LightCount");
    private static readonly int LightsId = Shader.PropertyToID("_Lights");
    private static readonly int FeathersId = Shader.PropertyToID("_Feathers");

    [SerializeField] private TimeManager timeManager;
    [SerializeField] private Image overlay;
    [SerializeField] private Camera worldCamera;

    [Tooltip("빛 둘레를 뚫는 셰이더 재질 (Drift30/NightOverlay). 비우면 빛 없이 덮기만 한다")]
    [SerializeField] private Material lightMaterial;

    private readonly Vector4[] lights = new Vector4[MaxLights];
    private readonly float[] feathers = new float[MaxLights];
    private Material material;

    private void Awake()
    {
        RectTransform rect = overlay.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        overlay.raycastTarget = false;
        if (lightMaterial != null)
        {
            // 에셋을 바꾸지 않게 실행 중에만 쓰는 사본에 값을 넣는다
            material = new Material(lightMaterial);
            overlay.material = material;
        }
    }

    private void OnDestroy()
    {
        if (material != null)
        {
            Destroy(material);
        }
    }

    private void LateUpdate()
    {
        Color color = timeManager.Config.NightColor;
        color.a = 1f - timeManager.Brightness;
        overlay.color = color;
        if (material != null)
        {
            SendLights();
        }
    }

    private void SendLights()
    {
        int count = 0;
        float width = Screen.width;
        float height = Screen.height;
        foreach (NightLight light in NightLight.Active)
        {
            if (count >= MaxLights)
            {
                break;
            }
            Vector3 center = light.transform.position;
            center.y = 0f;
            Vector3 screenCenter = worldCamera.WorldToScreenPoint(center);
            if (screenCenter.z <= 0f)
            {
                continue;
            }
            // 땅 위 원이 기울어진 카메라에서 타원으로 보이므로 가로·세로 반지름을 따로 잰다
            Vector3 side = worldCamera.WorldToScreenPoint(center + Vector3.right * light.Radius);
            Vector3 near = worldCamera.WorldToScreenPoint(center - Vector3.forward * light.Radius);
            Vector3 far = worldCamera.WorldToScreenPoint(center + Vector3.forward * light.Radius);
            float rx = Mathf.Abs(side.x - screenCenter.x);
            float ry = Mathf.Abs(far.y - near.y) * 0.5f;
            float cy = (far.y + near.y) * 0.5f;
            lights[count] = new Vector4(screenCenter.x / width, cy / height, rx / width, ry / height);
            feathers[count] = light.Radius > 0f ? light.Feather / light.Radius : 0f;
            count++;
        }
        material.SetInt(LightCountId, count);
        material.SetVectorArray(LightsId, lights);
        material.SetFloatArray(FeathersId, feathers);
    }
}
