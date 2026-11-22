using UnityEngine;

// 맞히거나 뜯을 때 튀는 작은 조각 (세부 기획서 UX-02 R8, 굶지마식). 그림만이고 주울 수 없다.
// 조각 그림이 아직 없으면 같은 색의 작은 점으로 보여 준다(그림이 오면 데이터에 넣기만 하면 됨).
public class ChipBurst : MonoBehaviour
{
    private static Sprite dotSprite;

    private FeelConfig feel;
    private SpriteRenderer spriteRenderer;
    private Vector3 start;
    private Vector3 end;
    private float age;
    private Color baseColor;

    // origin: 조각이 튀어나오는 곳(월드). sprites가 비면 color의 점을 쓴다
    public static void Spawn(Vector3 origin, int count, Sprite[] sprites, Color color, FeelConfig feel)
    {
        if (feel == null || count <= 0)
        {
            return;
        }
        for (int i = 0; i < count; i++)
        {
            // 고르게 돌리되 조금씩 흔들어 둘레로 흩는다
            float angle = (360f * i / count + Random.Range(-25f, 25f)) * Mathf.Deg2Rad;
            float distance = Random.Range(feel.ChipSpreadMin, feel.ChipSpreadMax);
            Vector3 landing = origin + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * distance;
            landing.y = origin.y - feel.ChipOriginHeight;
            Sprite sprite = sprites != null && sprites.Length > 0 ? sprites[Random.Range(0, sprites.Length)] : null;
            Create(origin, landing, sprite, sprite != null ? Color.white : color, feel);
        }
    }

    private static void Create(Vector3 origin, Vector3 landing, Sprite sprite, Color color, FeelConfig feel)
    {
        var go = new GameObject("Chip");
        go.transform.position = origin;
        // 다른 세워진 그림처럼 카메라 기울기만큼 세운다
        CameraFacingSprite facing = go.AddComponent<CameraFacingSprite>();
        facing.SetConfig(feel.CameraConfig);

        var visual = new GameObject("Visual");
        visual.transform.SetParent(go.transform, false);
        SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
        if (feel.SpriteMaterial != null)
        {
            renderer.sharedMaterial = feel.SpriteMaterial;
        }
        renderer.sprite = sprite != null ? sprite : Dot();
        renderer.color = color;
        // 크기는 그림 해상도와 상관없이 칸으로 맞춘다
        float width = Random.Range(feel.ChipSizeMin, feel.ChipSizeMax);
        float spriteWidth = Mathf.Max(0.0001f, renderer.sprite.bounds.size.x);
        visual.transform.localScale = Vector3.one * (width / spriteWidth);
        visual.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

        ChipBurst chip = go.AddComponent<ChipBurst>();
        chip.feel = feel;
        chip.spriteRenderer = renderer;
        chip.start = origin;
        chip.end = landing;
        chip.baseColor = color;
    }

    private void Update()
    {
        age += Time.deltaTime;
        float flight = Mathf.Clamp01(age / feel.ChipFlightSeconds);
        // 위로 살짝 튀었다가 땅으로 떨어지는 포물선(시작 높이 → 땅)
        Vector3 position = Vector3.Lerp(start, end, flight);
        position.y += feel.ChipHopHeight * 4f * flight * (1f - flight);
        transform.position = position;
        // 땅에 닿은 뒤 남은 시간 동안 흐려진다
        float fadeTime = feel.ChipLifeSeconds - feel.ChipFlightSeconds;
        float fade = fadeTime > 0f ? Mathf.Clamp01((age - feel.ChipFlightSeconds) / fadeTime) : (flight >= 1f ? 1f : 0f);
        Color color = baseColor;
        color.a *= 1f - fade;
        spriteRenderer.color = color;
        if (age >= feel.ChipLifeSeconds)
        {
            Destroy(gameObject);
        }
    }

    // 조각 그림이 오기 전 임시 점 (둥근 흰 점, 색은 렌더러 색으로)
    private static Sprite Dot()
    {
        if (dotSprite != null)
        {
            return dotSprite;
        }
        const int size = 16;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color32[size * size];
        float r = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = new Vector2(x + 0.5f - r, y + 0.5f - r).magnitude;
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(r - d) * 255));
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply();
        dotSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return dotSprite;
    }
}
