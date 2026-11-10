using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// 횃불을 든다: 가방에서 클릭하면 1개를 쓰고 정해진 시간 동안 플레이어 주변을 밝힌다 (GAME_SPEC 5-3, 세부 기획서 008 Q3).
// 켜진 동안에는 새로 붙이지 않는다. 남은 시간 표시는 TorchTimerUI가 읽는다.
public class TorchHolder : MonoBehaviour
{
    [SerializeField] private Inventory inventory;

    [Tooltip("플레이어 자식 Point Light 2D. 켜진 동안만 켠다")]
    [SerializeField] private Light2D torchLight;

    [SerializeField] private string alreadyLitText = "이미 들고 있다";

    [Tooltip("빛 세기 흔들림 폭")]
    [SerializeField] private float flickerAmount = 0.08f;

    [Tooltip("빛 세기 흔들림 빠르기")]
    [SerializeField] private float flickerSpeed = 11f;

    private float baseIntensity;

    public bool IsLit => RemainingSeconds > 0f;
    public float RemainingSeconds { get; private set; }
    public ItemData CurrentItem { get; private set; }

    public event Action LitChanged;
    public event Action<string> Feedback;

    private void Awake()
    {
        baseIntensity = torchLight.intensity;
        torchLight.enabled = false;
    }

    // 빛 아이템 칸을 쓴다. 켜진 동안에는 아이템을 빼지 않고 안내만 한다
    public bool TryLight(int slotIndex)
    {
        Inventory.Slot slot = inventory.GetSlot(slotIndex);
        if (slot.IsEmpty || !slot.Item.IsCarriedLight)
        {
            return false;
        }
        if (IsLit)
        {
            Feedback?.Invoke(alreadyLitText);
            return false;
        }

        ItemData item = slot.Item;
        inventory.RemoveFromSlot(slotIndex, 1);
        CurrentItem = item;
        RemainingSeconds = item.CarriedLightSeconds;
        torchLight.pointLightOuterRadius = item.CarriedLightRadius;
        torchLight.enabled = true;
        LitChanged?.Invoke();
        return true;
    }

    // 저장에서 불러올 때. 남은 시간이 0이면 꺼진 상태로 둔다
    public void LoadState(ItemData item, float seconds)
    {
        bool lit = item != null && seconds > 0f;
        CurrentItem = lit ? item : null;
        RemainingSeconds = lit ? seconds : 0f;
        torchLight.enabled = lit;
        if (lit)
        {
            torchLight.pointLightOuterRadius = item.CarriedLightRadius;
        }
        LitChanged?.Invoke();
    }

    private void Update()
    {
        if (!IsLit)
        {
            return;
        }
        RemainingSeconds = Mathf.Max(0f, RemainingSeconds - Time.deltaTime);
        torchLight.intensity = baseIntensity + Mathf.Sin(Time.time * flickerSpeed) * flickerAmount;
        if (!IsLit)
        {
            torchLight.enabled = false;
            CurrentItem = null;
            LitChanged?.Invoke();
        }
    }
}
