using System.Collections.Generic;
using UnityEngine;

// 심은 묘목 하나 (세부 기획서 RES-01). 새벽(하루 시작)을 정해진 수만큼 지나면 다 자란 나무로 바뀐다.
// 묘목은 충돌이 없어 지나갈 수 있다. 자랄 때 그 칸에 플레이어가 있으면 비킬 때까지 미룬다.
// 시간·설정은 놓일 때 SaplingTender가 Init으로 넘긴다(씬 참조를 프리팹이 직접 갖지 않게).
public class Sapling : MonoBehaviour
{
    private static readonly List<Sapling> active = new List<Sapling>();

    [Tooltip("다 자라면 바뀔 나무 프리팹")]
    [SerializeField] private GameObject treePrefab;

    [Tooltip("자라는 단계 그림. 지난 새벽 수 = 칸 번호 (0 = 새싹, 1 = 어린 나무). 마지막 칸 뒤로는 마지막 그림")]
    [SerializeField] private Sprite[] stageSprites = new Sprite[0];

    [SerializeField] private SpriteRenderer visual;

    [Tooltip("자랄 때 이 반경 안에 움직이는 몸(플레이어)이 있으면 미룬다 (칸)")]
    [SerializeField] private float blockRadius = 0.45f;

    private TimeManager timeManager;
    private RegrowthConfig config;
    private Transform treeParent;
    private int daysPassed;
    // 마지막으로 센 날짜. 게임 시작·이어하기 때 다시 알리는 같은 날을 새 새벽으로 세지 않게 (SAV-01)
    private int lastCountedDay;
    private bool ready;

    public static IReadOnlyList<Sapling> Active => active;
    public int DaysPassed => daysPassed;
    public bool IsReady => ready;

    public void Init(TimeManager time, RegrowthConfig regrowth, Transform parent)
    {
        timeManager = time;
        config = regrowth;
        treeParent = parent;
        lastCountedDay = time.Day;
        timeManager.DayStarted += HandleDayStarted;
    }

    // 저장에서 되살린다 (SAV-01)
    public void RestoreDays(int days)
    {
        daysPassed = days;
        ShowStage();
        if (config != null && daysPassed >= config.SaplingGrowDays)
        {
            ready = true;
        }
    }

    private void OnEnable()
    {
        active.Add(this);
        ShowStage();
    }

    private void ShowStage()
    {
        if (visual == null || stageSprites.Length == 0)
        {
            return;
        }
        visual.sprite = stageSprites[Mathf.Min(daysPassed, stageSprites.Length - 1)];
    }

    private void OnDisable()
    {
        active.Remove(this);
        if (timeManager != null)
        {
            timeManager.DayStarted -= HandleDayStarted;
        }
    }

    private void HandleDayStarted(int day)
    {
        if (day <= lastCountedDay)
        {
            return;
        }
        lastCountedDay = day;
        daysPassed++;
        ShowStage();
        if (daysPassed >= config.SaplingGrowDays)
        {
            ready = true;
        }
    }

    private void Update()
    {
        if (ready && !IsBlocked())
        {
            Grow();
        }
    }

    private void Grow()
    {
        GameObject tree = Instantiate(treePrefab, transform.position, Quaternion.identity, treeParent);
        tree.name = treePrefab.name;
        Destroy(gameObject);
    }

    // 플레이어처럼 Rigidbody가 있는 몸이 칸에 있으면 나무 충돌 속에 갇히므로 기다린다
    private bool IsBlocked()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position + Vector3.up * 0.5f, blockRadius, ~0,
            QueryTriggerInteraction.Ignore);
        foreach (Collider hit in hits)
        {
            if (hit.attachedRigidbody != null)
            {
                return true;
            }
        }
        return false;
    }
}
