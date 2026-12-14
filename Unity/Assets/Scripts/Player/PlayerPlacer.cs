using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// 제작대처럼 땅에 놓는 것을 마우스로 고른 칸에 놓는다 (세부 기획서 CRF-02).
// 반투명 미리보기가 마우스가 가리키는 칸을 따라다니고, 놓을 수 있으면 초록·없으면 빨강.
// 왼쪽 클릭한 칸이 손 닿는 거리 밖이면 곧장 걸어가서 닿을 때 놓는다. 재료는 놓이는 순간에만 뺀다.
// 우클릭·걷는 중 이동 키는 취소. 걸어가다 막혀 오래 다가가지 못해도 그만둔다(길 찾기는 하지 않음).
// 씨앗처럼 심을 수 있는 것을 커서에 들면 같은 방식으로 심기 미리보기를 띄우고, 심을 때 커서에서 하나 쓴다 (RES-01).
public class PlayerPlacer : MonoBehaviour
{
    private enum State
    {
        Idle,
        Previewing,
        Walking
    }

    [SerializeField] private PlacementConfig config;
    [SerializeField] private Crafter crafter;
    [SerializeField] private PlayerMover mover;
    [Tooltip("땅·바다 판정은 지금 깔린 섬 지도(생성된 섬 포함)를 읽는다 (MAP-01)")]
    [SerializeField] private IslandGround ground;
    [SerializeField] private Camera worldCamera;

    [Tooltip("놓인 것을 담을 부모")]
    [SerializeField] private Transform placedParent;

    [Tooltip("커서에 든 씨앗을 심는다 (RES-01)")]
    [SerializeField] private HeldItem held;

    private readonly List<SpriteRenderer> ghostRenderers = new List<SpriteRenderer>();
    private State state;
    private RecipeData recipe;
    private ItemData plantItem;
    private GameObject ghost;
    private Vector2Int targetCell;
    private float bestDistance;
    private float stuckTime;

    // 놓기를 취소한 우클릭이 손을 뗄 때 칸의 우클릭(들기)으로 또 쓰이지 않게 막는다 (FIX-01)
    private bool swallowRightClick;

    // 놓지 못하고 그만둘 때 안내 ("갈 수 없다" 등). UI가 구독한다
    public event Action<string> Failed;

    // 놓였을 때 (놓인 오브젝트)
    public event Action<GameObject> Placed;

    public bool IsPlacing => state != State.Idle;

    // 방금 커서에서 펼친 것의 닳은 값 (NOM-01 은신처의 잔 횟수). Placed를 받는 쪽이 읽는다
    public float LastPlacedUsed { get; private set; }

    // 방금 놓은 것의 아이템 (커서에서 펼친 것이면 그 아이템, 제작법으로 놓았으면 결과). 처음 놓음 혼잣말(NOM-03)이 읽는다
    public ItemData LastPlacedItem { get; private set; }

    // 지금의 우클릭을 다른 곳(인벤토리·전용 칸)이 쓰면 안 되는지. 놓는 중이거나, 놓기를 취소한 그 우클릭일 때
    public bool BlocksRightClick => IsPlacing || swallowRightClick;

    // 놓는 제작법으로 자리 고르기를 시작한다. 이미 고르던 것이 있으면 바꾼다
    public bool Begin(RecipeData placeRecipe)
    {
        if (placeRecipe == null || !placeRecipe.IsPlaceable)
        {
            return false;
        }
        Cancel();
        recipe = placeRecipe;
        StartPreview(placeRecipe.PlacePrefab);
        return true;
    }

    // 커서에 든 씨앗으로 심을 자리 고르기를 시작한다
    public bool BeginPlant(ItemData seed)
    {
        if (seed == null || !seed.IsPlantable)
        {
            return false;
        }
        Cancel();
        plantItem = seed;
        StartPreview(seed.PlantPrefab);
        return true;
    }

    private void OnEnable()
    {
        if (held != null)
        {
            held.Changed += HandleHeldChanged;
        }
    }

    // 심을 수 있는 것을 들면 심기 미리보기, 내려놓거나 다른 것을 들면 그만둔다
    private void HandleHeldChanged()
    {
        bool holdingPlantable = held.HasItem && held.Item.IsPlantable;
        if (holdingPlantable && (state == State.Idle || (plantItem != null && plantItem != held.Item)))
        {
            BeginPlant(held.Item);
        }
        else if (!holdingPlantable && plantItem != null)
        {
            Cancel();
        }
    }

    private void StartPreview(GameObject prefab)
    {
        ghost = Instantiate(prefab);
        ghost.name = prefab.name + "_Preview";
        // 미리보기는 부딪히지도, 놓기 검사에 걸리지도 않게 충돌을 끈다
        foreach (Collider part in ghost.GetComponentsInChildren<Collider>())
        {
            part.enabled = false;
        }
        // 미리보기는 모습만 보여 준다. 모닥불처럼 놓이면 움직이는 동작(불 붙기·빛)은 끈다 (CRF-03)
        foreach (MonoBehaviour behaviour in ghost.GetComponentsInChildren<MonoBehaviour>())
        {
            if (!(behaviour is CameraFacingSprite))
            {
                behaviour.enabled = false;
            }
        }
        ghost.GetComponentsInChildren(ghostRenderers);
        state = State.Previewing;
    }

    public void Cancel()
    {
        if (state == State.Walking)
        {
            mover.StopAutoMove();
        }
        if (ghost != null)
        {
            Destroy(ghost);
        }
        ghost = null;
        ghostRenderers.Clear();
        recipe = null;
        plantItem = null;
        state = State.Idle;
    }

    // 지도 밖·바다, 충돌체(나무·돌무더기·다른 놓인 것·플레이어), 건초·떨어진 아이템이 없는 칸만
    public bool CanPlaceAt(Vector2Int cell)
    {
        if (!ground.Map.IsLand(cell.x, cell.y))
        {
            return false;
        }
        Vector3 center = CellCenter(cell);
        float half = config.CellCheckHalf;
        Collider[] hits = Physics.OverlapBox(center + Vector3.up * 0.6f, new Vector3(half, 0.45f, half),
            Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
        if (hits.Length > 0)
        {
            return false;
        }
        foreach (HandHarvestable harvestable in HandHarvestable.Active)
        {
            if (InCell(harvestable.transform.position, center))
            {
                return false;
            }
        }
        foreach (Sapling sapling in Sapling.Active)
        {
            if (InCell(sapling.transform.position, center))
            {
                return false;
            }
        }
        foreach (WorldItem item in WorldItem.Active)
        {
            if (InCell(item.transform.position, center))
            {
                return false;
            }
        }
        return true;
    }

    private void OnDisable()
    {
        if (held != null)
        {
            held.Changed -= HandleHeldChanged;
        }
        Cancel();
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        // 칸의 우클릭은 손을 뗄 때 일어나므로, 뗀 다음 프레임까지 막아 둔다
        if (swallowRightClick && (mouse == null || (!mouse.rightButton.isPressed && !mouse.rightButton.wasReleasedThisFrame)))
        {
            swallowRightClick = false;
        }
        if (state == State.Idle)
        {
            return;
        }
        if (mouse != null && mouse.rightButton.wasPressedThisFrame)
        {
            Cancel();
            swallowRightClick = true;
            return;
        }
        if (state == State.Previewing)
        {
            UpdatePreview(mouse);
        }
        else
        {
            UpdateWalking();
        }
    }

    private void UpdatePreview(Mouse mouse)
    {
        if (mouse == null || !TryGetMouseCell(mouse.position.ReadValue(), out Vector2Int cell))
        {
            return;
        }
        bool valid = CanPlaceAt(cell);
        ghost.transform.position = CellCenter(cell);
        Tint(valid ? config.ValidColor : config.InvalidColor);
        // 왼쪽 목록 등 화면 UI 위에서 누른 클릭은 받지 않는다
        if (!valid || !mouse.leftButton.wasPressedThisFrame || IsPointerOverUI())
        {
            return;
        }
        targetCell = cell;
        if (PlanarDistance(cell) <= config.Reach)
        {
            PlaceNow();
            return;
        }
        state = State.Walking;
        bestDistance = PlanarDistance(cell);
        stuckTime = 0f;
    }

    private void UpdateWalking()
    {
        // 플레이어가 직접 움직이면 놓기를 그만둔다
        if (mover.HasMoveInput)
        {
            Cancel();
            return;
        }
        float distance = PlanarDistance(targetCell);
        if (distance <= config.Reach)
        {
            mover.StopAutoMove();
            PlaceNow();
            return;
        }
        Vector3 offset = CellCenter(targetCell) - transform.position;
        mover.SetAutoMove(new Vector2(offset.x, offset.z).normalized);

        // 벽에 막혀 제자리걸음이면 시간을 센다
        if (distance < bestDistance - config.ProgressEpsilon)
        {
            bestDistance = distance;
            stuckTime = 0f;
        }
        else
        {
            stuckTime += Time.deltaTime;
            if (stuckTime > config.StuckSeconds)
            {
                Cancel();
                Failed?.Invoke(config.CantReachMessage);
            }
        }
    }

    private void PlaceNow()
    {
        // 쓰는 순간 커서가 바뀌어 상태가 풀릴 수 있으므로 놓을 것을 먼저 잡아 둔다
        RecipeData placingRecipe = recipe;
        ItemData seed = plantItem;
        float used = seed != null ? held.Used : 0f;
        GameObject prefab = seed != null ? seed.PlantPrefab : placingRecipe.PlacePrefab;
        Vector2Int cell = targetCell;
        // 걸어가는 사이 그 칸이 막혔거나 재료(씨앗)가 없어졌으면 놓지 않는다
        bool consumed = CanPlaceAt(cell)
            && (seed != null ? held.ConsumeOne(seed) : crafter.TryConsume(placingRecipe));
        if (!consumed)
        {
            Cancel();
            Failed?.Invoke(config.CantPlaceMessage);
            return;
        }
        GameObject placed = Instantiate(prefab, CellCenter(cell), Quaternion.identity, placedParent);
        placed.name = prefab.name;
        Cancel();
        LastPlacedUsed = used;
        LastPlacedItem = seed != null ? seed : placingRecipe.Result;
        Placed?.Invoke(placed);
        // 씨앗이 커서에 남았으면 이어서 심을 수 있게 다시 미리보기
        if (seed != null && held.HasItem && held.Item == seed)
        {
            BeginPlant(seed);
        }
    }

    private bool TryGetMouseCell(Vector2 screen, out Vector2Int cell)
    {
        cell = default;
        Ray ray = worldCamera.ScreenPointToRay(screen);
        Plane ground = new Plane(Vector3.up, Vector3.zero);
        if (!ground.Raycast(ray, out float enter))
        {
            return false;
        }
        Vector3 point = ray.GetPoint(enter);
        cell = new Vector2Int(Mathf.FloorToInt(point.x), Mathf.FloorToInt(point.z));
        return true;
    }

    private void Tint(Color color)
    {
        foreach (SpriteRenderer part in ghostRenderers)
        {
            part.color = color;
        }
    }

    private float PlanarDistance(Vector2Int cell)
    {
        Vector3 offset = CellCenter(cell) - transform.position;
        offset.y = 0f;
        return offset.magnitude;
    }

    private static bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }

    private static bool InCell(Vector3 position, Vector3 center)
    {
        return Mathf.Abs(position.x - center.x) < 0.5f && Mathf.Abs(position.z - center.z) < 0.5f;
    }

    // 섬 칸 (x, z)는 [x, x+1] × [z, z+1]을 덮는다 (IslandGround)
    private static Vector3 CellCenter(Vector2Int cell)
    {
        return new Vector3(cell.x + 0.5f, 0f, cell.y + 0.5f);
    }
}
