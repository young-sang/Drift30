using System;
using System.Collections.Generic;
using UnityEngine;

// 섬·플레이어 상태를 저장 파일로 모으고, 이어하기면 되살린다 (세부 기획서 SAV-01).
// 새벽마다 자동 저장, Esc 메뉴의 [저장]도 Save()를 부른다. 쓰러지면 저장을 지운다(영구 죽음).
// 불러오기 순서: IslandBuilder(Awake)가 저장 시드로 섬을 만든 뒤, 여기 Start가 바뀐 것을 덮어쓴다.
// TimeManager.Start보다 먼저 돌아야 그 날·그 시각으로 시작하므로 실행 순서를 앞당긴다.
[DefaultExecutionOrder(-50)]
public class SaveManager : MonoBehaviour
{
    [SerializeField] private SaveCatalog catalog;
    [SerializeField] private IslandBuilder builder;
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private SurvivalStats stats;
    [SerializeField] private Inventory inventory;
    [SerializeField] private PlayerEquipment equipment;
    [SerializeField] private HeldItem held;
    [SerializeField] private SaplingTender saplingTender;

    [Tooltip("처음 얻은 아이템 목록 (UX-01)")]
    [SerializeField] private FirstFindTracker firstFind;
    [SerializeField] private Transform player;
    [SerializeField] private Rigidbody playerBody;

    [Tooltip("살아 있는 들개 수 (THR-01). 비우면 저장하지 않는다")]
    [SerializeField] private BeastSpawner beasts;

    [Tooltip("놓인 것·자란 나무를 다시 만들 부모")]
    [SerializeField] private Transform placedParent;

    [Tooltip("다시 만든 땅 아이템의 부모와 그림 설정")]
    [SerializeField] private Transform groundItemParent;
    [SerializeField] private CameraConfig cameraConfig;
    [SerializeField] private Material itemMaterial;

    // 이어하기로 연 그 새벽에는 다시 저장하지 않는다
    private bool skipNextDawn;

    public event Action Saved;

    private void OnEnable()
    {
        timeManager.DayStarted += HandleDayStarted;
        stats.Died += HandleDied;
    }

    private void OnDisable()
    {
        timeManager.DayStarted -= HandleDayStarted;
        stats.Died -= HandleDied;
    }

    private void Start()
    {
        SaveData data = GameSession.PendingSave;
        GameSession.PendingSave = null;
        if (data == null)
        {
            return;
        }
        Apply(data);
        skipNextDawn = true;
    }

    private void HandleDayStarted(int day)
    {
        if (skipNextDawn)
        {
            skipNextDawn = false;
            return;
        }
        Save();
    }

    private void HandleDied()
    {
        // 처음부터만(영구 죽음): 쓰러지면 이어할 저장을 없앤다
        SaveSystem.Delete();
    }

    public void Save()
    {
        if (stats.IsDead || builder.Layout == null)
        {
            return;
        }
        SaveSystem.Write(Capture());
        Saved?.Invoke();
    }

    public SaveData Capture()
    {
        var data = new SaveData
        {
            Seed = builder.Layout.Seed,
            Day = timeManager.Day,
            TimeOfDay = timeManager.TimeOfDay,
            PlayerPosition = player.position,
            Hunger = stats.Hunger,
            Health = stats.Health
        };
        for (int i = 0; i < inventory.SlotCount; i++)
        {
            Inventory.Slot slot = inventory.GetSlot(i);
            data.Inventory.Add(ToSave(slot.Item, slot.Count, slot.Used));
        }
        foreach (EquipSlot slot in Enum.GetValues(typeof(EquipSlot)))
        {
            if (slot != EquipSlot.None)
            {
                ItemData item = equipment.Get(slot);
                data.Equipment.Add(ToSave(item, item != null ? 1 : 0, equipment.GetUsed(slot)));
            }
        }
        data.Held = ToSave(held.Item, held.HasItem ? held.Count : 0, held.Used);
        if (firstFind != null)
        {
            data.FoundItems.AddRange(firstFind.Found);
        }
        if (beasts != null)
        {
            data.BeastCount = beasts.AliveCount;
        }

        foreach (WorldItem item in WorldItem.Active)
        {
            data.GroundItems.Add(new GroundItemSave { ItemId = item.Item.Id, Count = item.Count, Position = item.transform.position, Used = item.Used });
        }
        foreach (SaveTag tag in SaveTag.Active)
        {
            if (tag.GeneratedIndex >= 0)
            {
                data.Generated.Add(CaptureNode(tag));
            }
            else if (!string.IsNullOrEmpty(tag.PrefabId))
            {
                data.Placed.Add(CapturePlaced(tag));
            }
        }
        return data;
    }

    private static NodeSave CaptureNode(SaveTag tag)
    {
        var save = new NodeSave { Index = tag.GeneratedIndex, Ready = true };
        ResourceNode node = tag.GetComponent<ResourceNode>();
        if (node != null)
        {
            save.Hits = node.Hits;
            save.Depleted = node.IsDepleted;
        }
        HandHarvestable harvestable = tag.GetComponent<HandHarvestable>();
        if (harvestable != null)
        {
            save.Ready = harvestable.IsReady;
            save.RegrowRemaining = harvestable.RegrowRemaining;
        }
        return save;
    }

    private static PlacedSave CapturePlaced(SaveTag tag)
    {
        var save = new PlacedSave { PrefabId = tag.PrefabId, Position = tag.transform.position };
        Campfire campfire = tag.GetComponent<Campfire>();
        if (campfire != null)
        {
            save.Burning = campfire.IsBurning;
            save.Remaining = campfire.Remaining;
        }
        Sapling sapling = tag.GetComponent<Sapling>();
        if (sapling != null)
        {
            save.Days = sapling.DaysPassed;
        }
        Shelter shelter = tag.GetComponent<Shelter>();
        if (shelter != null)
        {
            save.Used = shelter.Used;
        }
        ResourceNode node = tag.GetComponent<ResourceNode>();
        if (node != null)
        {
            save.Hits = node.Hits;
            save.Depleted = node.IsDepleted;
        }
        return save;
    }

    private void Apply(SaveData data)
    {
        timeManager.Restore(data.Day, data.TimeOfDay);
        stats.Restore(data.Hunger, data.Health);
        MovePlayer(data.PlayerPosition);
        ApplyGenerated(data);
        ApplyGroundItems(data);
        ApplyPlaced(data);
        ApplyInventory(data);
        if (firstFind != null)
        {
            firstFind.Restore(data.FoundItems);
        }
        // 플레이어를 옮긴 뒤에 불러야 플레이어에게서 먼 곳에 나타난다
        if (beasts != null && data.BeastCount > 0)
        {
            beasts.Restore(data.BeastCount);
        }
    }

    private void MovePlayer(Vector3 position)
    {
        player.position = position;
        if (playerBody != null)
        {
            playerBody.position = position;
        }
    }

    // 저장에 없는 생성 자원은 없어진 것(캔 돌무더기 등), 있는 것은 상태를 되살린다
    private void ApplyGenerated(SaveData data)
    {
        var saved = new Dictionary<int, NodeSave>();
        foreach (NodeSave node in data.Generated)
        {
            saved[node.Index] = node;
        }
        foreach (SaveTag tag in new List<SaveTag>(SaveTag.Active))
        {
            if (tag.GeneratedIndex < 0)
            {
                continue;
            }
            if (!saved.TryGetValue(tag.GeneratedIndex, out NodeSave node))
            {
                Destroy(tag.gameObject);
                continue;
            }
            ResourceNode resource = tag.GetComponent<ResourceNode>();
            if (resource != null)
            {
                resource.RestoreState(node.Hits, node.Depleted);
            }
            HandHarvestable harvestable = tag.GetComponent<HandHarvestable>();
            if (harvestable != null)
            {
                harvestable.RestoreState(node.Ready, node.RegrowRemaining);
            }
        }
    }

    // 생성이 놓은 땅 아이템은 지우고 저장된 땅 아이템을 그대로 다시 놓는다
    private void ApplyGroundItems(SaveData data)
    {
        foreach (WorldItem item in new List<WorldItem>(WorldItem.Active))
        {
            item.Collect();
        }
        foreach (GroundItemSave save in data.GroundItems)
        {
            ItemData item = catalog.FindItem(save.ItemId);
            if (item != null)
            {
                WorldItem.Spawn(item, save.Position, cameraConfig, itemMaterial, groundItemParent, save.Count).Used = save.Used;
            }
        }
    }

    private void ApplyPlaced(SaveData data)
    {
        foreach (PlacedSave save in data.Placed)
        {
            GameObject prefab = catalog.FindPrefab(save.PrefabId);
            if (prefab == null)
            {
                continue;
            }
            GameObject placed = Instantiate(prefab, save.Position, Quaternion.identity, placedParent);
            placed.name = prefab.name;
            Campfire campfire = placed.GetComponent<Campfire>();
            if (campfire != null)
            {
                campfire.RestoreState(save.Burning, save.Remaining);
            }
            Sapling sapling = placed.GetComponent<Sapling>();
            if (sapling != null)
            {
                saplingTender.Tend(placed);
                sapling.RestoreDays(save.Days);
            }
            ResourceNode node = placed.GetComponent<ResourceNode>();
            if (node != null)
            {
                node.RestoreState(save.Hits, save.Depleted);
            }
            Shelter shelter = placed.GetComponent<Shelter>();
            if (shelter != null)
            {
                shelter.SetUsed(save.Used);
            }
        }
    }

    private void ApplyInventory(SaveData data)
    {
        for (int i = 0; i < inventory.SlotCount && i < data.Inventory.Count; i++)
        {
            SlotSave save = data.Inventory[i];
            ItemData item = catalog.FindItem(save.ItemId);
            inventory.SetSlot(i, item != null && save.Count > 0
                ? new Inventory.Slot { Item = item, Count = save.Count, Used = save.Used }
                : new Inventory.Slot());
        }
        int index = 0;
        foreach (EquipSlot slot in Enum.GetValues(typeof(EquipSlot)))
        {
            if (slot == EquipSlot.None)
            {
                continue;
            }
            if (index < data.Equipment.Count)
            {
                equipment.Restore(slot, catalog.FindItem(data.Equipment[index].ItemId), data.Equipment[index].Used);
            }
            index++;
        }
        held.Restore(catalog.FindItem(data.Held.ItemId), data.Held.Count, data.Held.Used);
    }

    private static SlotSave ToSave(ItemData item, int count, float used)
    {
        return item != null && count > 0 ? new SlotSave { ItemId = item.Id, Count = count, Used = used } : new SlotSave();
    }
}
