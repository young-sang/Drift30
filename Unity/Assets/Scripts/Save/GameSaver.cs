using System;
using System.Collections.Generic;
using UnityEngine;

// 새벽마다 게임 상태를 모아 파일로 저장하고, 이어하기 때 각 컴포넌트에 되돌린다 (GAME_SPEC 3장·5-5, 세부 기획서 009 Q3).
// 1일째 새벽(시작 직후)은 저장하지 않는다. 결말이 나면 EndingController가 DeleteSave를 부른다.
public class GameSaver : MonoBehaviour
{
    [SerializeField] private SaveConfig config;
    [SerializeField] private TimeManager timeManager;

    [Header("플레이어")]
    [SerializeField] private Rigidbody2D playerBody;
    [SerializeField] private SurvivalStats stats;
    [SerializeField] private Inventory inventory;
    [SerializeField] private Crafter crafter;
    [SerializeField] private TorchHolder torchHolder;

    [Header("섬")]
    [Tooltip("자원 노드들의 부모. 저장은 이 아래 순서로 노드를 맞춘다")]
    [SerializeField] private Transform resourceNodesParent;

    [Tooltip("놓은 설치물의 부모 (PlacementController와 같은 것)")]
    [SerializeField] private Transform placedParent;

    private bool isLoading;

    public event Action Saved;

    public bool HasSave => SaveFile.Exists(config.FileName);

    private void OnEnable()
    {
        timeManager.DayStarted += HandleDayStarted;
    }

    private void OnDisable()
    {
        timeManager.DayStarted -= HandleDayStarted;
    }

    private void HandleDayStarted(int day)
    {
        // 불러오면서 다시 알린 새벽은 방금 읽은 것과 같으니 다시 쓰지 않는다
        if (day < 2 || isLoading)
        {
            return;
        }
        SaveNow();
    }

    public void SaveNow()
    {
        SaveFile.Write(config.FileName, Capture());
        Saved?.Invoke();
    }

    public void DeleteSave()
    {
        SaveFile.Delete(config.FileName);
    }

    public bool Load()
    {
        if (!SaveFile.TryRead(config.FileName, out SaveData data))
        {
            return false;
        }

        isLoading = true;
        try
        {
            Apply(data);
        }
        finally
        {
            isLoading = false;
        }
        return true;
    }

    private SaveData Capture()
    {
        SaveData data = new SaveData
        {
            elapsedSeconds = timeManager.ElapsedSeconds,
            playerX = playerBody.position.x,
            playerY = playerBody.position.y,
            health = stats.Health,
            hunger = stats.Hunger,
            thirst = stats.Thirst,
            temperature = stats.Temperature,
            craftCount = crafter.CraftCount,
            torchItem = torchHolder.IsLit ? torchHolder.CurrentItem.Id : null,
            torchSeconds = torchHolder.RemainingSeconds
        };

        data.slots = new SlotSave[inventory.SlotCount];
        for (int i = 0; i < inventory.SlotCount; i++)
        {
            Inventory.Slot slot = inventory.GetSlot(i);
            data.slots[i] = slot.IsEmpty
                ? new SlotSave()
                : new SlotSave { item = slot.Item.Id, count = slot.Count, charges = slot.Charges };
        }

        ResourceNode[] nodes = resourceNodesParent.GetComponentsInChildren<ResourceNode>(true);
        data.nodes = new NodeSave[nodes.Length];
        for (int i = 0; i < nodes.Length; i++)
        {
            ResourceRespawner respawner = nodes[i].GetComponent<ResourceRespawner>();
            data.nodes[i] = new NodeSave
            {
                hitsLeft = nodes[i].HitsLeft,
                available = nodes[i].IsAvailable,
                waiting = respawner != null && respawner.IsWaiting,
                timeLeft = respawner != null ? respawner.TimeLeft : 0f
            };
        }

        List<PlacedSave> placed = new List<PlacedSave>();
        foreach (Placeable placeable in placedParent.GetComponentsInChildren<Placeable>())
        {
            PlacedSave entry = new PlacedSave
            {
                item = placeable.Item.Id,
                x = placeable.transform.position.x,
                y = placeable.transform.position.y
            };
            Campfire campfire = placeable.GetComponent<Campfire>();
            if (campfire != null)
            {
                entry.fuel = campfire.FuelSeconds;
            }
            RainCollector collector = placeable.GetComponent<RainCollector>();
            if (collector != null)
            {
                entry.charges = collector.Charges;
                entry.timer = collector.Timer;
            }
            placed.Add(entry);
        }
        data.placed = placed.ToArray();
        return data;
    }

    private void Apply(SaveData data)
    {
        timeManager.LoadElapsed(data.elapsedSeconds);

        Vector2 position = new Vector2(data.playerX, data.playerY);
        playerBody.position = position;
        playerBody.transform.position = position;

        stats.SetValues(data.health, data.hunger, data.thirst, data.temperature);
        crafter.SetCraftCount(data.craftCount);
        torchHolder.LoadState(config.FindItem(data.torchItem), data.torchSeconds);

        Inventory.Slot[] slots = new Inventory.Slot[data.slots != null ? data.slots.Length : 0];
        for (int i = 0; i < slots.Length; i++)
        {
            ItemData item = config.FindItem(data.slots[i].item);
            if (item != null && data.slots[i].count > 0)
            {
                slots[i] = new Inventory.Slot { Item = item, Count = data.slots[i].count, Charges = data.slots[i].charges };
            }
        }
        inventory.SetSlots(slots);

        // 씬의 노드 수가 저장 때와 다르면(섬을 고친 경우) 앞에서부터 맞는 만큼만 되돌린다
        ResourceNode[] nodes = resourceNodesParent.GetComponentsInChildren<ResourceNode>(true);
        int nodeCount = data.nodes != null ? Mathf.Min(nodes.Length, data.nodes.Length) : 0;
        for (int i = 0; i < nodeCount; i++)
        {
            NodeSave saved = data.nodes[i];
            nodes[i].LoadState(saved.hitsLeft, saved.available);
            ResourceRespawner respawner = nodes[i].GetComponent<ResourceRespawner>();
            if (respawner != null)
            {
                respawner.LoadState(saved.waiting, saved.timeLeft);
            }
        }

        // 씬에 미리 놓인 설치물은 없지만, 같은 씬에서 다시 불러와도 겹치지 않게 비우고 다시 놓는다
        foreach (Placeable existing in placedParent.GetComponentsInChildren<Placeable>())
        {
            Destroy(existing.gameObject);
        }
        if (data.placed != null)
        {
            foreach (PlacedSave saved in data.placed)
            {
                ItemData item = config.FindItem(saved.item);
                if (item == null || item.PlaceablePrefab == null)
                {
                    continue;
                }
                GameObject placed = Instantiate(item.PlaceablePrefab, new Vector3(saved.x, saved.y, 0f), Quaternion.identity, placedParent);
                Campfire campfire = placed.GetComponent<Campfire>();
                if (campfire != null)
                {
                    campfire.SetFuel(saved.fuel);
                }
                RainCollector collector = placed.GetComponent<RainCollector>();
                if (collector != null)
                {
                    collector.LoadState(saved.charges, saved.timer);
                }
            }
        }
        Physics2D.SyncTransforms();
    }
}
