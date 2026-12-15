using System;
using UnityEngine;

// 찾아온 들개 한 마리 (세부 기획서 THR-01). 죽을 때까지 플레이어를 쫓고, 1칸 안이면 정해진 간격마다 문다.
// 맞는 것은 돌창 휘두르기(ACT-01)와 같은 길을 쓴다: Choppable(돌창 전용)의 Hit을 받아 맞은 수를 센다.
// 실행 중에 생기므로 장면 참조 대신 BeastSpawner가 Init으로 필요한 것을 넘긴다.
// 게임 시간(Time.deltaTime)으로 움직이므로 빨리 감기·게임 오버 멈춤을 그대로 따른다.
[RequireComponent(typeof(Choppable))]
public class Beast : MonoBehaviour
{
    [SerializeField] private Choppable choppable;

    [Tooltip("걷기·물기 프레임을 보일 그림")]
    [SerializeField] private SpriteRenderer visual;

    private BeastConfig config;
    private Transform target;
    private SurvivalStats stats;
    private IslandLayout layout;

    private float biteCooldown;
    private float biteShownFor;
    private float walkClock;
    private bool facingLeft;
    private bool dead;

    // 물어서 체력을 깎은 순간. 인자는 깎은 양
    public event Action<Beast, float> Bit;

    // 돌창에 맞은 순간 (몇 번째인지)
    public event Action<Beast, int> Struck;

    // 맞힐 횟수를 채워 죽은 순간. 이 뒤 바로 사라진다
    public event Action<Beast> Died;

    public int Hits { get; private set; }
    public bool IsBiting => biteShownFor > 0f;

    public void Init(BeastConfig beastConfig, Transform player, SurvivalStats playerStats, IslandLayout island)
    {
        config = beastConfig;
        target = player;
        stats = playerStats;
        layout = island;
        FitVisual();
    }

    private void OnEnable()
    {
        choppable.Hit += HandleHit;
    }

    private void OnDisable()
    {
        choppable.Hit -= HandleHit;
    }

    private void Update()
    {
        if (config == null || dead)
        {
            return;
        }
        float dt = Time.deltaTime;
        if (dt <= 0f)
        {
            return;
        }
        biteCooldown = Mathf.Max(0f, biteCooldown - dt);
        biteShownFor = Mathf.Max(0f, biteShownFor - dt);

        Vector3 here = transform.position;
        Vector3 toTarget = target.position - here;
        toTarget.y = 0f;
        float distance = toTarget.magnitude;
        bool moved = false;

        if (stats.IsDead)
        {
            ShowFrame(false);
            return;
        }
        if (distance <= config.BiteRange)
        {
            if (biteCooldown <= 0f)
            {
                Bite();
            }
        }
        // 1칸 안이어도 너무 붙지 않을 만큼만 다가간다(그림이 플레이어와 겹치지 않게)
        float stopAt = config.BiteRange * 0.8f;
        if (distance > stopAt)
        {
            moved = Step(toTarget / Mathf.Max(0.0001f, distance), dt, distance - stopAt);
        }
        if (Mathf.Abs(toTarget.x) > 0.05f)
        {
            facingLeft = toTarget.x < 0f;
        }
        if (moved)
        {
            walkClock += dt;
        }
        ShowFrame(moved);
    }

    private void Bite()
    {
        biteCooldown = config.BiteInterval;
        Sprite[] frames = config.BiteFrames;
        biteShownFor = frames.Length > 0 ? frames.Length / config.BiteFramesPerSecond : 0.3f;
        float amount = config.BiteDamage;
        stats.TakeDamage(amount, SurvivalStats.DamageCause.Beast);
        Bit?.Invoke(this, amount);
    }

    // 한 걸음. 켜진 모닥불 둘레 안·바다로는 들어가지 않는다. 움직였으면 true
    // maxLength = 멈출 자리까지 남은 거리. 프레임이 길어도 플레이어를 지나쳐 겹쳐 서지 않게 자른다
    private bool Step(Vector3 direction, float dt, float maxLength)
    {
        Vector3 here = transform.position;
        float stepLength = Mathf.Min(config.MoveSpeed * dt, maxLength);
        Campfire inside = FireContaining(here, 0f);
        if (inside != null)
        {
            // 불이 곁에서 새로 붙었으면 바깥쪽으로 물러난다
            Vector3 away = here - inside.transform.position;
            away.y = 0f;
            direction = away.sqrMagnitude > 0.0001f ? away.normalized : Vector3.right;
        }
        Vector3 next = here + direction * stepLength;
        if (inside == null)
        {
            next = KeepOutOfFires(next);
        }
        if (!IsLand(next))
        {
            // 바닷가에 막히면 한 축으로만 미끄러져 본다
            Vector3 alongX = new Vector3(next.x, here.y, here.z);
            Vector3 alongZ = new Vector3(here.x, here.y, next.z);
            next = IsLand(alongX) ? alongX : IsLand(alongZ) ? alongZ : here;
        }
        next.y = here.y;
        if ((next - here).sqrMagnitude < 0.000001f)
        {
            return false;
        }
        transform.position = next;
        return true;
    }

    // 둘레 안으로 들어가는 걸음은 둘레 가장자리로 밀어낸다(가장자리를 따라 돌게 된다)
    private Vector3 KeepOutOfFires(Vector3 position)
    {
        float radius = config.CampfireBlockRadius;
        foreach (Campfire fire in Campfire.Active)
        {
            if (!fire.IsBurning)
            {
                continue;
            }
            Vector3 center = fire.transform.position;
            Vector3 offset = position - center;
            offset.y = 0f;
            if (offset.sqrMagnitude < radius * radius)
            {
                Vector3 push = offset.sqrMagnitude > 0.0001f ? offset.normalized : Vector3.right;
                position = new Vector3(center.x + push.x * radius, position.y, center.z + push.z * radius);
            }
        }
        return position;
    }

    private Campfire FireContaining(Vector3 position, float margin)
    {
        float radius = config.CampfireBlockRadius - margin;
        foreach (Campfire fire in Campfire.Active)
        {
            if (!fire.IsBurning)
            {
                continue;
            }
            Vector3 offset = position - fire.transform.position;
            offset.y = 0f;
            // 가장자리에 밀려나 선 자리(반경과 같음)는 안으로 치지 않는다
            if (offset.sqrMagnitude < (radius - 0.01f) * (radius - 0.01f))
            {
                return fire;
            }
        }
        return null;
    }

    private bool IsLand(Vector3 position)
    {
        // 시험 섬(생성 끔)은 지도 정보가 없으므로 막지 않는다
        return layout == null || layout.IsLand(Mathf.FloorToInt(position.x), Mathf.FloorToInt(position.z));
    }

    private void HandleHit()
    {
        if (dead)
        {
            return;
        }
        Hits++;
        Struck?.Invoke(this, Hits);
        if (Hits >= config.HitsToKill)
        {
            dead = true;
            choppable.enabled = false;
            Died?.Invoke(this);
            Destroy(gameObject);
        }
    }

    private void ShowFrame(bool walking)
    {
        if (visual == null)
        {
            return;
        }
        visual.flipX = facingLeft;
        Sprite[] bite = config.BiteFrames;
        if (IsBiting && bite.Length > 0)
        {
            float shown = bite.Length / config.BiteFramesPerSecond - biteShownFor;
            visual.sprite = bite[Mathf.Clamp(Mathf.FloorToInt(shown * config.BiteFramesPerSecond), 0, bite.Length - 1)];
            return;
        }
        Sprite[] walk = config.WalkFrames;
        if (walk.Length == 0)
        {
            return;
        }
        // 서 있을 때는 첫 장(모은 자세가 아니어도 걷기의 한 장면이라 어색하지 않다)
        int frame = walking ? Mathf.FloorToInt(walkClock * config.WalkFramesPerSecond) % walk.Length : 0;
        visual.sprite = walk[frame];
    }

    // 그림 해상도와 상관없이 정해진 칸 폭으로 맞춘다
    private void FitVisual()
    {
        if (visual == null)
        {
            return;
        }
        Sprite first = config.WalkFrames.Length > 0 ? config.WalkFrames[0] : visual.sprite;
        if (first == null)
        {
            return;
        }
        visual.sprite = first;
        float width = Mathf.Max(0.0001f, first.bounds.size.x);
        visual.transform.localScale = Vector3.one * (config.WidthInCells / width);
    }

    private void Reset()
    {
        choppable = GetComponent<Choppable>();
        visual = GetComponentInChildren<SpriteRenderer>();
    }
}
