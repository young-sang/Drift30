using UnityEngine;

// 게임이 켜질 때 섬을 만들어 세운다 (세부 기획서 MAP-01).
// 시드로 IslandGenerator가 섬을 만들면, 지도 사본에 글자 지도를 넣어 바닥을 다시 깔고,
// 자원을 놓고, 플레이어를 남쪽 해변 시작 자리로 옮긴다. 시드는 개발용 로그에만 남긴다.
// 다시 하기는 씬을 다시 불러오므로 그때마다 새 시드로 새 섬이 된다.
[DefaultExecutionOrder(-100)]
public class IslandBuilder : MonoBehaviour
{
    [SerializeField] private IslandGenConfig config;
    [SerializeField] private IslandGround ground;

    [Tooltip("모양·텍스처·바다 색을 빌려 올 지도. 사본에 생성된 글자 지도를 넣는다")]
    [SerializeField] private IslandMap templateMap;

    [SerializeField] private Transform player;
    [SerializeField] private Rigidbody playerBody;

    [Tooltip("만든 자원을 담을 부모")]
    [SerializeField] private Transform resourceParent;

    [Tooltip("땅 아이템(나뭇가지·조약돌)을 세울 기울기·재질")]
    [SerializeField] private CameraConfig cameraConfig;
    [SerializeField] private Material itemMaterial;

    [Tooltip("생성 섬을 쓸 때 끌 시험 섬 소품 묶음. 생성을 끄면 그대로 쓴다")]
    [SerializeField] private GameObject testIslandProps;

    [Tooltip("끄면 시험 섬(에셋 지도와 씬 소품) 그대로 시작한다")]
    [SerializeField] private bool generate = true;

    private IslandMap runtimeMap;

    public IslandLayout Layout { get; private set; }

    private void Awake()
    {
        if (!generate)
        {
            return;
        }
        // 이어하기면 저장된 시드로 같은 섬을 다시 만든다 (SAV-01)
        int seed = GameSession.PendingSave != null ? GameSession.PendingSave.Seed
            : config.FixedSeed != 0 ? config.FixedSeed
            : System.Environment.TickCount & int.MaxValue;
        Layout = IslandGenerator.Generate(config, seed);
        bool ok = IslandGenerator.MeetsGuarantees(config, Layout);
        Debug.Log($"섬 시드 {Layout.Seed} (시도 {Layout.Attempts}번, 자원 {Layout.Placements.Count}개{(ok ? "" : ", 보장 못 지킴")})");

        if (testIslandProps != null)
        {
            testIslandProps.SetActive(false);
        }
        runtimeMap = Instantiate(templateMap);
        runtimeMap.name = templateMap.name + "_Generated";
        runtimeMap.SetRows(Layout.ToRows());
        ground.SetMap(runtimeMap);
        SpawnResources();
        MovePlayer();
    }

    private void OnDestroy()
    {
        if (runtimeMap != null)
        {
            Destroy(runtimeMap);
        }
    }

    private void SpawnResources()
    {
        for (int i = 0; i < Layout.Placements.Count; i++)
        {
            IslandLayout.Placement placement = Layout.Placements[i];
            Vector3 position = new Vector3(placement.Position.x, 0f, placement.Position.y);
            IslandGenConfig.KindSource source = config.SourceOf(placement.Kind);
            if (source.Prefab != null)
            {
                GameObject spawned = Instantiate(source.Prefab, position, Quaternion.identity, resourceParent);
                spawned.name = source.Prefab.name;
                // 저장이 생성 순번으로 이 자원의 상태를 다시 찾는다 (SAV-01)
                SaveTag tag = spawned.GetComponent<SaveTag>();
                if (tag == null)
                {
                    tag = spawned.AddComponent<SaveTag>();
                }
                tag.GeneratedIndex = i;
            }
            else if (source.Item != null)
            {
                WorldItem.Spawn(source.Item, position, cameraConfig, itemMaterial, resourceParent);
            }
        }
    }

    private void MovePlayer()
    {
        Vector2 start = Layout.StartPosition;
        Vector3 position = new Vector3(start.x, player.position.y, start.y);
        player.position = position;
        if (playerBody != null)
        {
            playerBody.position = position;
        }
    }
}
