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
}
