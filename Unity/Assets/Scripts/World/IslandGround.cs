using UnityEngine;

// IslandMap 한 장으로 섬 바닥을 만든다 (세부 기획서 SYS-03).
// 땅 칸만 이은 메시(해안선이 칸 모양으로 또렷), 바닥 종류 가중치 텍스처, 넓은 바다 면, 해안 충돌 상자.
// 생성물은 씬에 저장하지 않고 켜질 때마다 지도에서 다시 만든다. 지도를 고치면 그대로 반영되게 하려는 것이다.
[ExecuteAlways]
public class IslandGround : MonoBehaviour
{
    private const string GeneratedName = "Generated";

    [SerializeField] private IslandMap map;
    [SerializeField] private Shader groundShader;

    [Tooltip("바다 면 셰이더. URP Unlit")]
    [SerializeField] private Shader seaShader;

    [Tooltip("해안 충돌 상자 높이 (유닛). 플레이어가 넘지 못할 만큼")]
    [SerializeField] private float wallHeight = 2f;

    public IslandMap Map => map;

    // 실행 중 만든 섬으로 바닥·바다·해안을 다시 만든다 (MAP-01)
    public void SetMap(IslandMap newMap)
    {
        map = newMap;
        Build();
    }

    private void OnEnable()
    {
        Build();
    }

    private void OnDisable()
    {
        Clear();
    }

    private void OnValidate()
    {
        wallHeight = Mathf.Max(0.5f, wallHeight);
    }

    [ContextMenu("Rebuild")]
    public void Build()
    {
        Clear();
        if (map == null || groundShader == null || seaShader == null)
        {
            return;
        }

        GameObject root = new GameObject(GeneratedName);
        root.hideFlags = HideFlags.DontSave;
        root.transform.SetParent(transform, false);

        BuildGround(root.transform);
        BuildSea(root.transform);
        BuildCoast(root.transform);
    }

    private void Clear()
    {
        // 끄는 도중에는 부모를 바꿀 수 없으므로 떼지 않고 그 자리에서 지운다
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name == GeneratedName)
            {
                DestroySafe(child.gameObject);
            }
        }
    }

    private void BuildGround(Transform parent)
    {
        int width = map.Width;
        int height = map.Height;

        Mesh mesh = new Mesh { name = "IslandGround", hideFlags = HideFlags.DontSave };
        var vertices = new System.Collections.Generic.List<Vector3>();
        var triangles = new System.Collections.Generic.List<int>();
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                if (!map.IsLand(x, z))
                {
                    continue;
                }
                int start = vertices.Count;
                vertices.Add(new Vector3(x, 0f, z));
                vertices.Add(new Vector3(x, 0f, z + 1));
                vertices.Add(new Vector3(x + 1, 0f, z + 1));
                vertices.Add(new Vector3(x + 1, 0f, z));
                triangles.Add(start); triangles.Add(start + 1); triangles.Add(start + 2);
                triangles.Add(start); triangles.Add(start + 2); triangles.Add(start + 3);
            }
        }
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        Material material = new Material(groundShader) { name = "IslandGround", hideFlags = HideFlags.DontSave };
        Texture2D[] textures = map.GroundTextures;
        for (int i = 0; i < 3; i++)
        {
            material.SetTexture("_Tex" + i, i < textures.Length ? textures[i] : null);
        }
        material.SetTexture("_Weights", BuildWeights(width, height));
        material.SetFloat("_TextureTiles", map.TextureTiles);
        material.SetVector("_MapSize", new Vector4(width, height, 0f, 0f));

        GameObject ground = new GameObject("Ground");
        ground.hideFlags = HideFlags.DontSave;
        ground.transform.SetParent(parent, false);
        ground.AddComponent<MeshFilter>().sharedMesh = mesh;
        ground.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    // 칸당 1픽셀. R·G·B가 바닥 0·1·2번의 비율이다. 쌍선형으로 읽으면 칸 경계 양쪽 반 칸씩 섞인다
    private Texture2D BuildWeights(int width, int height)
    {
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false, true)
        {
            name = "IslandWeights",
            hideFlags = HideFlags.DontSave,
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                texture.SetPixel(x, z, WeightAt(x, z));
            }
        }
        texture.Apply(false, false);
        return texture;
    }

    private Color WeightAt(int x, int z)
    {
        int index = map.GroundIndex(map.Get(x, z));
        if (index >= 0)
        {
            return OneHot(index);
        }
        // 바다 칸은 이웃 땅 값으로 채운다. 그대로 두면 해안 쪽 땅이 바다 쪽 0과 섞여 어두워진다
        Color sum = Color.clear;
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dz = -1; dz <= 1; dz++)
            {
                int neighbor = map.GroundIndex(map.Get(x + dx, z + dz));
                if (neighbor >= 0)
                {
                    sum += OneHot(neighbor);
                }
            }
        }
        return sum.r + sum.g + sum.b > 0f ? sum : OneHot(0);
    }

    private static Color OneHot(int index)
    {
        return new Color(index == 0 ? 1f : 0f, index == 1 ? 1f : 0f, index == 2 ? 1f : 0f, 1f);
    }

    private void BuildSea(Transform parent)
    {
        int margin = map.SeaMargin;
        float minX = -margin;
        float minZ = -margin;
        float maxX = map.Width + margin;
        float maxZ = map.Height + margin;
        // 땅과 같은 높이면 겹쳐 깜빡이므로 아주 조금 아래에 깐다
        const float y = -0.01f;

        Mesh mesh = new Mesh { name = "Sea", hideFlags = HideFlags.DontSave };
        mesh.vertices = new[]
        {
            new Vector3(minX, y, minZ), new Vector3(minX, y, maxZ),
            new Vector3(maxX, y, maxZ), new Vector3(maxX, y, minZ)
        };
        mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        Material material = new Material(seaShader) { name = "Sea", hideFlags = HideFlags.DontSave };
        material.SetColor("_BaseColor", map.SeaColor);

        GameObject sea = new GameObject("Sea");
        sea.hideFlags = HideFlags.DontSave;
        sea.transform.SetParent(parent, false);
        sea.AddComponent<MeshFilter>().sharedMesh = mesh;
        sea.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    // 땅과 맞닿은(대각선 포함) 바다 칸마다 상자를 세운다. 대각선까지 막아야 모서리로 빠져나가지 않는다
    private void BuildCoast(Transform parent)
    {
        GameObject coast = new GameObject("Coast");
        coast.hideFlags = HideFlags.DontSave;
        coast.transform.SetParent(parent, false);
        for (int x = -1; x <= map.Width; x++)
        {
            for (int z = -1; z <= map.Height; z++)
            {
                if (map.IsLand(x, z) || !TouchesLand(x, z))
                {
                    continue;
                }
                BoxCollider box = coast.AddComponent<BoxCollider>();
                box.center = new Vector3(x + 0.5f, wallHeight * 0.5f, z + 0.5f);
                box.size = new Vector3(1f, wallHeight, 1f);
            }
        }
    }

    private bool TouchesLand(int x, int z)
    {
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dz = -1; dz <= 1; dz++)
            {
                if ((dx != 0 || dz != 0) && map.IsLand(x + dx, z + dz))
                {
                    return true;
                }
            }
        }
        return false;
    }

    private static void DestroySafe(Object target)
    {
        if (Application.isPlaying)
        {
            Destroy(target);
        }
        else
        {
            DestroyImmediate(target);
        }
    }
}
