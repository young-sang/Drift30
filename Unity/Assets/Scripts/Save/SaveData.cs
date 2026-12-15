using System;
using System.Collections.Generic;
using UnityEngine;

// 저장 파일 한 장의 모양 (세부 기획서 SAV-01). JsonUtility로 쓰고 읽는다.
// 섬 모양과 처음 자원은 시드로 다시 만들고, 그 뒤 바뀐 것만 적는다.
[Serializable]
public class SaveData
{
    // 형식이 바뀌면 올린다. 다르면 이어하지 않는다(옛 저장으로 깨지지 않게)
    public const int CurrentVersion = 1;

    public int Version = CurrentVersion;
    public int Seed;
    public int Day;
    public float TimeOfDay;

    public Vector3 PlayerPosition;
    public float Hunger;
    public float Health;

    public List<SlotSave> Inventory = new List<SlotSave>();
    public List<SlotSave> Equipment = new List<SlotSave>();
    public SlotSave Held;

    // 생성된 자원 중 아직 남아 있는 것의 상태. 목록에 없는 순번은 없어진 것(캔 돌무더기 등)
    public List<NodeSave> Generated = new List<NodeSave>();

    // 땅에 놓인 아이템 전부(생성된 것 + 떨어뜨린 것)
    public List<GroundItemSave> GroundItems = new List<GroundItemSave>();

    // 플레이어가 놓거나 자라서 생긴 것(제작대·모닥불·묘목·나무)
    public List<PlacedSave> Placed = new List<PlacedSave>();

    // 이번 판에서 처음 얻은 아이템 id (UX-01). 예전 저장에는 없어서 빈 목록으로 읽힌다
    public List<string> FoundItems = new List<string>();

    // 살아 있는 들개 수 (THR-01). 위치는 저장하지 않고 이어하면 새로 먼 곳에 나타난다. 예전 저장에는 없어 0으로 읽힌다
    public int BeastCount;
}

[Serializable]
public struct SlotSave
{
    public string ItemId;
    public int Count;

    // 쓰던 횃불의 닳은 시간 (초, LIT-01). 예전 저장에는 없어 0으로 읽힌다
    public float Used;
}

[Serializable]
public struct NodeSave
{
    public int Index;
    public int Hits;
    public bool Depleted;
    public bool Ready;
    public float RegrowRemaining;
}

[Serializable]
public struct GroundItemSave
{
    public string ItemId;
    public int Count;
    public Vector3 Position;
    public float Used;
}

[Serializable]
public struct PlacedSave
{
    public string PrefabId;
    public Vector3 Position;
    // 모닥불: 타는 중인지·남은 시간 / 묘목: 지난 날 수 / 나무: 맞은 수·다 벰
    public bool Burning;
    public float Remaining;
    public int Days;
    public int Hits;
    public bool Depleted;

    // 펼친 은신처: 잔 횟수 (NOM-01). 예전 저장에는 없어 0으로 읽힌다
    public float Used;
}
