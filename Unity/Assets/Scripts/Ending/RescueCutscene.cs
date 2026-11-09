using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

// 구조 엔딩 연출: 카메라가 봉화와 앞바다를 비추고, 배가 바다에서 봉화 쪽 물가로 다가온다 (GAME_SPEC 5-6, 세부 기획서 009).
// 결말 때는 시간이 멈춰 있으므로 실제 시간(unscaled)으로 움직인다.
public class RescueCutscene : MonoBehaviour
{
    [SerializeField] private Camera worldCamera;

    [Tooltip("연출 동안 끌 카메라 따라가기")]
    [SerializeField] private Behaviour cameraFollow;

    [Tooltip("평소에는 꺼 둔 배 그림. 밤에도 보이게 조명을 받지 않는 재질을 쓴다")]
    [SerializeField] private SpriteRenderer ship;

    [Tooltip("물가를 찾을 바다 타일맵. 배는 바다 위에서만 움직인다")]
    [SerializeField] private Tilemap seaTilemap;

    [Tooltip("연출 길이 (실제 초). 세부 기획서 009: 약 5")]
    [SerializeField] private float duration = 5f;

    [Tooltip("가장 가까운 바다 칸에서 배가 더 나가 멈추는 거리 / 배가 출발하는 거리 (칸)")]
    [SerializeField] private float shipStopPastShore = 1.5f;
    [SerializeField] private float shipTravelDistance = 6f;

    [Tooltip("봉화에서 바다를 찾는 최대 거리 (칸)")]
    [SerializeField] private int maxSeaSearch = 20;

    [Tooltip("카메라가 처음 옮겨 가는 데 걸리는 비율 (연출 길이 중)")]
    [SerializeField] private float cameraMoveFraction = 0.3f;

    private void Awake()
    {
        ship.enabled = false;
    }

    public void Play(Vector2 beaconPosition, Action onFinished)
    {
        StartCoroutine(Run(beaconPosition, onFinished));
    }

    private IEnumerator Run(Vector2 beacon, Action onFinished)
    {
        cameraFollow.enabled = false;

        // 섬 모양이 둥글지 않아 "섬 바깥쪽"이 바다라는 보장이 없으므로, 봉화에서 가장 가까운 바다 칸 쪽으로 배를 부른다
        Vector2 sea = FindNearestSea(beacon);
        Vector2 toSea = sea - beacon;
        float shore = toSea.magnitude;
        toSea = shore > 0.001f ? toSea / shore : Vector2.down;

        Vector2 shipTo = beacon + toSea * (shore + shipStopPastShore);
        Vector2 shipFrom = shipTo + toSea * shipTravelDistance;

        // 봉화와 다가온 배가 한 화면에 들어오게 둘의 가운데를 비춘다
        Vector3 cameraFrom = worldCamera.transform.position;
        Vector2 cameraTarget = (beacon + shipTo) * 0.5f;
        Vector3 cameraTo = new Vector3(cameraTarget.x, cameraTarget.y, cameraFrom.z);
        ship.transform.position = shipFrom;
        // 배 그림은 오른쪽을 본다. 왼쪽으로 다가오면(바다가 오른쪽) 뒤집는다
        ship.flipX = toSea.x > 0f;
        ship.enabled = true;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float cameraT = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / Mathf.Max(0.01f, cameraMoveFraction)));
            worldCamera.transform.position = Vector3.Lerp(cameraFrom, cameraTo, cameraT);
            ship.transform.position = Vector2.Lerp(shipFrom, shipTo, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        onFinished?.Invoke();
    }

    // 봉화 둘레를 넓혀 가며 바다 칸 중 가장 가까운 칸의 가운데를 찾는다. 없으면 남쪽 먼 곳
    private Vector2 FindNearestSea(Vector2 from)
    {
        Vector3Int center = seaTilemap.WorldToCell(from);
        Vector2 best = from + Vector2.down * maxSeaSearch;
        float bestDistance = float.MaxValue;
        for (int dy = -maxSeaSearch; dy <= maxSeaSearch; dy++)
        {
            for (int dx = -maxSeaSearch; dx <= maxSeaSearch; dx++)
            {
                Vector3Int cell = new Vector3Int(center.x + dx, center.y + dy, 0);
                if (!seaTilemap.HasTile(cell))
                {
                    continue;
                }
                Vector2 world = seaTilemap.GetCellCenterWorld(cell);
                float distance = Vector2.Distance(world, from);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = world;
                }
            }
        }
        return best;
    }
}
