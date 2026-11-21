using UnityEngine;

// 그림이 오기 전 UI가 함께 쓰는 단순한 모양 (게이지·시계). 한 번 만들어 같이 쓴다.
public static class UiShapes
{
    private const int CircleSize = 256;

    private static Sprite circle;

    // 가장자리를 부드럽게 한 흰 원
    public static Sprite Circle
    {
        get
        {
            if (circle == null)
            {
                circle = MakeCircle();
            }
            return circle;
        }
    }

    private static Sprite MakeCircle()
    {
        var texture = new Texture2D(CircleSize, CircleSize, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        float r = CircleSize * 0.5f;
        var pixels = new Color32[CircleSize * CircleSize];
        for (int y = 0; y < CircleSize; y++)
        {
            for (int x = 0; x < CircleSize; x++)
            {
                float dx = x + 0.5f - r;
                float dy = y + 0.5f - r;
                float alpha = Mathf.Clamp01(r - Mathf.Sqrt(dx * dx + dy * dy));
                pixels[y * CircleSize + x] = new Color32(255, 255, 255, (byte)(alpha * 255));
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, CircleSize, CircleSize), new Vector2(0.5f, 0.5f));
    }

    // 가운데는 투명하고 가장자리로 갈수록 진해지는 흰 테두리 (어둠 경고, SUR-02). 화면 전체에 늘려 쓴다.
    public static Sprite Vignette
    {
        get
        {
            if (vignette == null)
            {
                vignette = MakeVignette();
            }
            return vignette;
        }
    }

    private static Sprite vignette;

    private static Sprite MakeVignette()
    {
        const int size = 256;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // 가운데에서 둥근 네모(초타원) 거리로 재어, 가운데 70%는 비우고 바깥으로 갈수록 부드럽게 진해진다
                float u = Mathf.Abs((x + 0.5f) / size * 2f - 1f);
                float v = Mathf.Abs((y + 0.5f) / size * 2f - 1f);
                float r = Mathf.Pow(u * u * u * u + v * v * v * v, 0.25f);
                float alpha = Mathf.Clamp01((r - 0.7f) / 0.4f);
                alpha *= alpha;
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255));
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}
