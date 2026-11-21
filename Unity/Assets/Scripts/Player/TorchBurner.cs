using UnityEngine;

// 손에 든 횃불을 태운다 (세부 기획서 LIT-01). 손 칸에 횃불이 있는 동안만 빛을 켜고 닳게 하며,
// 다 타면 손 칸에서 없앤다. 인벤토리에 넣어 둔 횃불은 닳지 않는다(Q4).
// 빛은 플레이어에 붙은 NightLight라 밤 덮개(NightOverlayUI)와 어둠 판정(DarknessDanger)이 그대로 읽는다.
public class TorchBurner : MonoBehaviour
{
    [SerializeField] private TorchData data;
    [SerializeField] private PlayerEquipment equipment;
    [SerializeField] private NightLight torchLight;

    // 게임 시간으로 잰다 (Esc 메뉴·게임 오버 멈춤, 빨리 감기를 따른다)
    private void Update()
    {
        ItemData hand = equipment.Get(EquipSlot.Hand);
        if (hand == null || hand != data.Item || !hand.Burns)
        {
            torchLight.TurnOff();
            return;
        }
        torchLight.TurnOn(data.LightRadius, data.LightFeather);
        equipment.AddUsed(EquipSlot.Hand, Time.deltaTime);
        if (equipment.GetUsed(EquipSlot.Hand) >= hand.BurnSeconds)
        {
            equipment.Remove(EquipSlot.Hand);
            torchLight.TurnOff();
        }
    }

    private void OnDisable()
    {
        torchLight.TurnOff();
    }
}
