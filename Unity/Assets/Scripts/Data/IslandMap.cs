using UnityEngine;

// 섬 지도 한 장. 칸마다 바닥 종류를 글자로 적는다 (세부 기획서 SYS-03).
// 글자 격자로 둔 이유: AI와 사람이 텍스트로 바로 읽고 고칠 수 있게. 1칸 = 1유닛.
[CreateAssetMenu(fileName = "IslandMap", menuName = "Drift30/Island Map")]
public class IslandMap : ScriptableObject
{
    public const char Sea = '~';

    [Tooltip("위 줄이 북쪽(+Z). 글자: ~ 바다, g 풀, d 흙, y 마른 풀. 공백은 무시한다")]
    [SerializeField] [TextArea(8, 30)] private string rows =
        "~ ~ y y y y y ~ ~ ~\n" +
        "~ ~ y g g g g y ~ ~\n" +
        "~ y g g d d g g y ~\n" +
        "~ g g d d d g g g ~\n" +
        "~ g g g d d g g g y\n" +
        "~ ~ g g g g g y y ~\n" +
        "~ ~ ~ y g g y ~ ~ ~\n" +
        "~ ~ ~ ~ y y y ~ ~ ~";

    [Tooltip("바닥 글자 순서. 같은 순서로 텍스처를 넣는다. SYS-03: g(풀) d(흙) y(마른 풀)")]
    [SerializeField] private string groundKeys = "gdy";

    [Tooltip("바닥 텍스처. groundKeys와 같은 순서, 최대 3장 (셰이더가 R·G·B 세 칸으로 섞는다)")]
    [SerializeField] private Texture2D[] groundTextures = new Texture2D[3];

    [Tooltip("텍스처 한 장이 덮는 칸 수. SYS-03: 4")]
    [SerializeField] private float textureTiles = 4f;

    [Tooltip("바다 색 (Unlit). 어두운 물빛")]
    [SerializeField] private Color seaColor = new Color(0.16f, 0.22f, 0.26f);

    [Tooltip("지도 바깥으로 바다를 더 까는 칸 수. 화면 끝까지 바다로 보이게")]
    [SerializeField] private int seaMargin = 30;

    private char[,] cells;

    public int Width { get { Parse(); return cells.GetLength(0); } }
    public int Height { get { Parse(); return cells.GetLength(1); } }
    public Texture2D[] GroundTextures => groundTextures;
    public float TextureTiles => textureTiles;
    public Color SeaColor => seaColor;
    public int SeaMargin => seaMargin;

    // (x, z): x는 서→동, z는 남→북. 지도 밖은 바다
    public char Get(int x, int z)
    {
        Parse();
        if (x < 0 || z < 0 || x >= cells.GetLength(0) || z >= cells.GetLength(1))
        {
            return Sea;
        }
        return cells[x, z];
    }

    // 실행 중에 만든 섬 지도로 바꾼다 (MAP-01 섬 생성). 에셋 사본에만 쓴다
    public void SetRows(string newRows)
    {
        rows = newRows;
        cells = null;
    }

    public bool IsLand(int x, int z)
    {
        return GroundIndex(Get(x, z)) >= 0;
    }

    // 바닥 글자가 몇 번째 텍스처인지. 바다·모르는 글자는 -1
    public int GroundIndex(char key)
    {
        return key == Sea ? -1 : groundKeys.IndexOf(key);
    }

    private void OnValidate()
    {
        textureTiles = Mathf.Max(0.5f, textureTiles);
        seaMargin = Mathf.Max(0, seaMargin);
        cells = null;
    }

    private void Parse()
    {
        if (cells != null)
        {
            return;
        }
        string[] lines = rows.Replace("\r", "").Split('\n');
        int height = 0;
        int width = 0;
        foreach (string line in lines)
        {
            string compact = line.Replace(" ", "");
            if (compact.Length == 0)
            {
                continue;
            }
            height++;
            width = Mathf.Max(width, compact.Length);
        }
        cells = new char[Mathf.Max(1, width), Mathf.Max(1, height)];
        for (int x = 0; x < cells.GetLength(0); x++)
        {
            for (int z = 0; z < cells.GetLength(1); z++)
            {
                cells[x, z] = Sea;
            }
        }
        // 글자 첫 줄이 북쪽 끝(가장 큰 z)이다
        int row = height - 1;
        foreach (string line in lines)
        {
            string compact = line.Replace(" ", "");
            if (compact.Length == 0)
            {
                continue;
            }
            for (int x = 0; x < compact.Length; x++)
            {
                cells[x, row] = compact[x];
            }
            row--;
        }
    }
}
