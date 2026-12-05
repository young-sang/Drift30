using System;
using System.Collections.Generic;
using UnityEngine;

// 맨손으로 뜯는 대상(건초) 하나 (세부 기획서 GAT-02). 자라 있으면 뜯을 수 있고,
// 뜯으면 밑동 그림으로 바뀌었다가 다시 자라는 시간이 지나면 원래 모습으로 돌아온다.
// 아이템을 인벤토리에 넣는 일은 PlayerPickup이 한다. 여기는 자람 상태와 그림만 맡는다.
public class HandHarvestable : MonoBehaviour
{
    [SerializeField] private HandHarvestData data;

    [Tooltip("모습을 바꿀 그림")]
    [SerializeField] private SpriteRenderer visual;

    [Tooltip("다시 자라는 시간 배율 (RES-01). 비우면 1")]
    [SerializeField] private RegrowthConfig regrowth;

    // 켜져 있는 대상 전부. 장면 전체를 뒤지지 않고 가까운 것을 고르려고 둔다
    private static readonly List<HandHarvestable> active = new List<HandHarvestable>();

    private float regrowLeft;

    public static IReadOnlyList<HandHarvestable> Active => active;
    public HandHarvestData Data => data;
    public bool IsReady { get; private set; } = true;

    public event Action<HandHarvestable> Harvested;
    public event Action<HandHarvestable> Regrown;

    private void OnEnable()
    {
        active.Add(this);
        ShowGrown(IsReady);
    }

    private void OnDisable()
    {
        active.Remove(this);
    }

    // 다시 자라기까지 남은 시간 (저장용, SAV-01)
    public float RegrowRemaining => IsReady ? 0f : Mathf.Max(0f, regrowLeft);

    public void RestoreState(bool ready, float regrowRemaining)
    {
        IsReady = ready;
        regrowLeft = regrowRemaining;
        ShowGrown(ready);
    }

    public void Harvest()
    {
        if (!IsReady)
        {
            return;
        }
        IsReady = false;
        // 게임 시간(배속·멈춤을 따름)으로 줄여 간다
        regrowLeft = data.RegrowSeconds * (regrowth != null ? regrowth.RegrowMultiplier : 1f);
        ShowGrown(false);
        Harvested?.Invoke(this);
    }

    private void Update()
    {
        if (IsReady || !data.Regrows)
        {
            return;
        }
        // 겨울에는 열매·잔가지 덤불이 자라지 않고 멈춰 있다가 겨울이 끝나면 이어서 자란다 (WIN-01)
        if (WinterCycle.RegrowPaused && data.PausesInWinter)
        {
            return;
        }
        regrowLeft -= Time.deltaTime;
        if (regrowLeft <= 0f)
        {
            IsReady = true;
            ShowGrown(true);
            Regrown?.Invoke(this);
        }
    }

    private void ShowGrown(bool grown)
    {
        if (data == null || visual == null)
        {
            return;
        }
        // 크기는 그림 크기 표가 정하므로 그림만 바꾼다
        visual.sprite = grown ? data.GrownSprite : data.HarvestedSprite;
    }

    private void OnValidate()
    {
        ShowGrown(true);
    }
}
