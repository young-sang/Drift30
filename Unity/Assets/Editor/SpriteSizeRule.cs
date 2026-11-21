using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

// 월드 그림의 크기·기준점 규칙.
// 이유: 그림마다 해상도와 여백이 달라 PPU·오브젝트 배율·데이터 배율을 손으로 맞추다 보니
// 같은 물건의 상태 그림(열매 딴 덤불, 그루터기 등)끼리 크기를 맞추는 일이 그림이 늘수록 늘어난다.
// 규칙: 크기는 "불투명 부분의 가로 칸 수"(SpriteSizeTable)로 정하고, PPU는 거기서 계산한다.
//       기준점은 불투명 부분의 맨 아래 가운데. 그림자·뿌리 때문에 어긋나면 표에서 손으로 덮어쓴다.
// 표의 값은 그림의 .meta(userData)에 적혀서 다른 PC에서 다시 가져와도 같은 결과가 나온다.
public class SpriteSizeRule : AssetPostprocessor
{
    // 새 그림을 자동 규칙으로 가져올 폴더 (하위 폴더 제외: Player 동작 그림, UI 그림은 손으로 둔다)
    public const string WorldArtFolder = "Assets/Art/Sprites";
    private const string Tag = "drift30-size:";
    // 이 값보다 불투명해야 그림으로 본다 (가장자리 번짐 제외)
    private const byte AlphaThreshold = 8;

    public struct Opaque
    {
        public int Width;
        public int Height;
        public int MinX;
        public int MaxX;
        public int MinY;
        public bool Empty;

        public int OpaqueWidth => MaxX - MinX + 1;
        public Vector2 AutoPivot => new Vector2((MinX + MaxX + 1) * 0.5f / Width, (float)MinY / Height);
    }

    private void OnPreprocessTexture()
    {
        TextureImporter importer = (TextureImporter)assetImporter;
        bool tagged = TryParse(importer.userData, out float cells, out bool keepPivot, out Vector2 pivot);
        bool fresh = importer.importSettingsMissing && Path.GetDirectoryName(assetPath).Replace('\\', '/') == WorldArtFolder;
        if (!tagged && !fresh)
        {
            return;
        }

        Opaque opaque = Measure(assetPath);
        if (opaque.Empty)
        {
            return;
        }
        if (!tagged)
        {
            // 표에 아직 없는 새 그림은 1칸 폭으로 가져온다. 크기는 표에 넣어 정한다
            cells = 1f;
            Debug.Log($"새 월드 그림을 1칸 폭으로 가져왔습니다. 크기는 Data/SpriteSizeTable에 넣어 정하세요: {assetPath}");
        }

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        TextureImporterSettings settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.Custom;
        settings.spritePivot = keepPivot ? pivot : opaque.AutoPivot;
        settings.spritePixelsPerUnit = opaque.OpaqueWidth / Mathf.Max(0.001f, cells);
        importer.SetTextureSettings(settings);
    }

    // 원본 PNG를 직접 읽어 잰다 (가져오기 설정의 최대 크기와 상관없이 같은 값이 나오게)
    public static Opaque Measure(string path)
    {
        Opaque result = new Opaque { Empty = true };
        Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        try
        {
            if (!texture.LoadImage(File.ReadAllBytes(path)))
            {
                return result;
            }
            Color32[] pixels = texture.GetPixels32();
            int width = texture.width;
            int height = texture.height;
            int minX = width, maxX = -1, minY = height;
            for (int y = 0; y < height; y++)
            {
                int row = y * width;
                for (int x = 0; x < width; x++)
                {
                    if (pixels[row + x].a > AlphaThreshold)
                    {
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                        if (y < minY) minY = y;
                    }
                }
            }
            if (maxX < 0)
            {
                return result;
            }
            return new Opaque { Width = width, Height = height, MinX = minX, MaxX = maxX, MinY = minY, Empty = false };
        }
        finally
        {
            Object.DestroyImmediate(texture);
        }
    }

    public static string Format(float cells, bool keepPivot, Vector2 pivot)
    {
        string text = Tag + "cells=" + cells.ToString("0.####", CultureInfo.InvariantCulture);
        if (keepPivot)
        {
            text += ";pivot=" + pivot.x.ToString("0.####", CultureInfo.InvariantCulture) + "," + pivot.y.ToString("0.####", CultureInfo.InvariantCulture);
        }
        return text;
    }

    public static bool TryParse(string userData, out float cells, out bool keepPivot, out Vector2 pivot)
    {
        cells = 1f;
        keepPivot = false;
        pivot = new Vector2(0.5f, 0f);
        if (string.IsNullOrEmpty(userData) || !userData.StartsWith(Tag))
        {
            return false;
        }
        foreach (string part in userData.Substring(Tag.Length).Split(';'))
        {
            string[] pair = part.Split('=');
            if (pair.Length != 2)
            {
                continue;
            }
            if (pair[0] == "cells")
            {
                float.TryParse(pair[1], NumberStyles.Float, CultureInfo.InvariantCulture, out cells);
            }
            else if (pair[0] == "pivot")
            {
                string[] xy = pair[1].Split(',');
                if (xy.Length == 2
                    && float.TryParse(xy[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float x)
                    && float.TryParse(xy[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float y))
                {
                    keepPivot = true;
                    pivot = new Vector2(x, y);
                }
            }
        }
        return cells > 0f;
    }
}
