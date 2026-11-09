using System;
using UnityEngine;

// 놓인 모닥불 (GAME_SPEC 5-3). 연료가 있는 동안 타고, 다 타면 꺼진 채 남는다 (세부 기획서 007 Q3).
// 체온·구운 열매는 EnvironmentSensor가 IsBurning과 반경을 읽어 판단한다. 그림·빛은 CampfireVisual이 맡는다.
public class Campfire : Interactable
{
    [SerializeField] private PlaceablesConfig config;

    public event Action<Campfire> BurningChanged;

    public float FuelSeconds { get; private set; }
    public bool IsBurning => FuelSeconds > 0f;
    public float Radius => config.CampfireRadius;

    // 꺼진 모닥불에도 나뭇가지를 넣을 수 있어야 하므로 늘 E 대상이다
    public override bool IsAvailable => true;

    private void Awake()
    {
        FuelSeconds = config.CampfireStartFuel;
    }

    private void Update()
    {
        if (!IsBurning)
        {
            return;
        }

        // 배속(디버그)·게임 오버(멈춤)를 따라가도록 스케일된 시간을 쓴다
        FuelSeconds = Mathf.Max(0f, FuelSeconds - Time.deltaTime);
        if (!IsBurning)
        {
            BurningChanged?.Invoke(this);
        }
    }

    public bool CanAddFuel => FuelSeconds < config.CampfireMaxFuel;

    // 연료 한 개분을 넣는다. 최대를 넘는 만큼은 버린다. 아이템 빼기는 넣는 쪽(ResourceGatherer)이 한다
    public void AddFuel()
    {
        bool wasBurning = IsBurning;
        FuelSeconds = Mathf.Min(config.CampfireMaxFuel, FuelSeconds + config.CampfireFuelPerItem);
        if (!wasBurning)
        {
            BurningChanged?.Invoke(this);
        }
    }

    // 저장에서 불러올 때 남은 연료를 그대로 맞춘다
    public void SetFuel(float seconds)
    {
        bool wasBurning = IsBurning;
        FuelSeconds = Mathf.Clamp(seconds, 0f, config.CampfireMaxFuel);
        if (wasBurning != IsBurning)
        {
            BurningChanged?.Invoke(this);
        }
    }

    // 폭풍(011)처럼 불을 끄는 재난이 쓴다
    public void Extinguish()
    {
        if (!IsBurning)
        {
            return;
        }
        FuelSeconds = 0f;
        BurningChanged?.Invoke(this);
    }

    public override string GetPromptDetail()
    {
        if (!IsBurning)
        {
            return config.CampfireOutText;
        }
        int seconds = Mathf.CeilToInt(FuelSeconds);
        return string.Format(config.CampfireTimeFormat, seconds / 60, seconds % 60);
    }
}
