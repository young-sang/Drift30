using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

// 설치물 놓기 모드 (세부 기획서 007 Q1). 가방에서 설치물을 고르면 시작해, 마우스가 가리키는 칸에 놓을 수 있는지 판단하고
// 왼쪽 클릭으로 놓는다. 오른쪽 클릭·Esc로 취소한다. 미리보기 그림은 PlacementPreview가 PreviewChanged를 받아 그린다.
public class PlacementController : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private PlaceablesConfig config;
    [SerializeField] private Camera worldCamera;

    [Header("땅 판정")]
    [SerializeField] private Tilemap groundTilemap;
    [SerializeField] private Tilemap beachTilemap;
    [SerializeField] private Tilemap seaTilemap;

    [Tooltip("놓은 설치물을 모아 둘 부모")]
    [SerializeField] private Transform placedParent;

    [Header("입력 (UI 맵)")]
    [SerializeField] private InputActionReference pointAction;
    [SerializeField] private InputActionReference clickAction;
    [SerializeField] private InputActionReference rightClickAction;
    [SerializeField] private InputActionReference cancelAction;

    private readonly List<Collider2D> overlaps = new List<Collider2D>();
    private ContactFilter2D filter;
    private int slotIndex = -1;
    private ItemData item;

    // 놓일 자리(밑동 가운데), 놓을 아이템(그림·크기), 놓을 수 있는지
    public event Action<Vector3, ItemData, bool> PreviewChanged;
    public event Action<bool> PlacingChanged;
    public event Action<ItemData> Placed;

    public bool IsPlacing => item != null;

    private void Awake()
    {
        // 덤불·샘물처럼 트리거인 것 위에도 놓으면 안 되므로 트리거도 잡는다
        filter = ContactFilter2D.noFilter;
        filter.useTriggers = true;
    }

    private void OnDisable()
    {
        // 게임 오버로 꺼지면 놓기를 그만둔다
        Cancel();
    }

    public void Begin(int index)
    {
        Inventory.Slot slot = inventory.GetSlot(index);
        if (slot.IsEmpty || !slot.Item.IsPlaceable)
        {
            return;
        }

        slotIndex = index;
        item = slot.Item;
        SetActionsEnabled(true);
        PlacingChanged?.Invoke(true);
    }

    public void Cancel()
    {
        if (!IsPlacing)
        {
            return;
        }
        item = null;
        slotIndex = -1;
        SetActionsEnabled(false);
        PlacingChanged?.Invoke(false);
    }

    private void Update()
    {
        if (!IsPlacing)
        {
            return;
        }

        if (rightClickAction.action.WasPressedThisFrame() || cancelAction.action.WasPressedThisFrame())
        {
            Cancel();
            return;
        }

        Vector2 screen = pointAction.action.ReadValue<Vector2>();
        Vector2 world = worldCamera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -worldCamera.transform.position.z));
        Vector2Int origin = OriginUnder(world, item.Footprint);
        bool valid = CanPlace(origin, item.Footprint, item.RequiresBeach);
        Vector3 position = BasePosition(origin, item.Footprint);
        PreviewChanged?.Invoke(position, item, valid);

        if (valid && clickAction.action.WasPressedThisFrame())
        {
            Place(position);
        }
    }

    // 마우스가 설치물 가운데쯤 오도록 왼쪽 아래 칸을 고른다
    public static Vector2Int OriginUnder(Vector2 world, Vector2Int footprint)
    {
        return new Vector2Int(
            Mathf.RoundToInt(world.x - footprint.x * 0.5f),
            Mathf.RoundToInt(world.y - footprint.y * 0.5f));
    }

    // 설치물 프리팹은 자원처럼 밑동 가운데가 기준점이다
    public static Vector3 BasePosition(Vector2Int origin, Vector2Int footprint)
    {
        return new Vector3(origin.x + footprint.x * 0.5f, origin.y, 0f);
    }

    public bool CanPlace(Vector2Int origin, Vector2Int footprint)
    {
        return CanPlace(origin, footprint, false);
    }

    // 해변에만 놓는 설치물(requiresBeach)은 모든 칸이 모래여야 한다. 지금은 쓰는 아이템이 없다
    public bool CanPlace(Vector2Int origin, Vector2Int footprint, bool requiresBeach)
    {
        for (int x = 0; x < footprint.x; x++)
        {
            for (int y = 0; y < footprint.y; y++)
            {
                Vector3Int cell = new Vector3Int(origin.x + x, origin.y + y, 0);
                if (requiresBeach ? !IsBeach(cell) : !IsLand(cell))
                {
                    return false;
                }
            }
        }

        Vector2 center = new Vector2(origin.x + footprint.x * 0.5f, origin.y + footprint.y * 0.5f);
        if (Vector2.Distance(center, transform.position) > config.PlaceRange)
        {
            return false;
        }

        // 자원·설치물·샘물·플레이어와 겹치면 안 된다. 칸 경계에 걸친 이웃은 빼려고 조금 줄여서 잰다
        Physics2D.OverlapBox(center, (Vector2)footprint - new Vector2(0.1f, 0.1f), 0f, filter, overlaps);
        foreach (Collider2D hit in overlaps)
        {
            // 바다 타일맵 충돌체는 위에서 칸으로 이미 걸렀다
            if (hit.GetComponentInParent<Grid>() == null)
            {
                return false;
            }
        }
        return true;
    }

    private bool IsLand(Vector3Int cell)
    {
        return !seaTilemap.HasTile(cell) && (groundTilemap.HasTile(cell) || beachTilemap.HasTile(cell));
    }

    // 모래사장 타일맵은 풀 위에 덧그린 층이라, 모래 타일이 있는 칸이면 해변이다
    private bool IsBeach(Vector3Int cell)
    {
        return beachTilemap.HasTile(cell) && !seaTilemap.HasTile(cell);
    }

    private void Place(Vector3 position)
    {
        ItemData placing = item;
        Inventory.Slot slot = inventory.GetSlot(slotIndex);
        // 놓는 동안 가방 칸이 바뀌었으면(있을 수 없지만) 엉뚱한 아이템을 빼지 않게 그만둔다
        if (slot.IsEmpty || slot.Item != placing || !inventory.RemoveFromSlot(slotIndex, 1))
        {
            Cancel();
            return;
        }

        Instantiate(placing.PlaceablePrefab, position, Quaternion.identity, placedParent);
        Cancel();
        Placed?.Invoke(placing);
    }

    private void SetActionsEnabled(bool enabled)
    {
        foreach (InputActionReference action in new[] { pointAction, clickAction, rightClickAction, cancelAction })
        {
            if (enabled)
            {
                action.action.Enable();
            }
            else
            {
                action.action.Disable();
            }
        }
    }
}
