using UnityEngine;

// 효과 프레임을 한 번 재생하고 스스로 사라지는 그림 (UX-02). 다른 세워진 그림처럼 카메라 기울기만큼 세운다.
// 크기는 그림 해상도와 상관없이 데이터의 칸 수로 맞춘다.
public class SpriteSheetPlayer : MonoBehaviour
{
    private const int SortInFront = 10;

    private HitEffectData data;
    private SpriteRenderer spriteRenderer;
    private float age;

    public static void Spawn(HitEffectData data, Vector3 groundOrigin, bool flipHorizontally)
    {
        var go = new GameObject("HitEffect");
        go.transform.position = groundOrigin;
        go.AddComponent<CameraFacingSprite>().SetConfig(data.CameraConfig);

        var visual = new GameObject("Visual");
        visual.transform.SetParent(go.transform, false);
        // 대상 그림과 같은 평면에서 수관과 바위 외곽에 맞춘다.
        float horizontalOffset = flipHorizontally ? -data.HorizontalOffset : data.HorizontalOffset;
        visual.transform.localPosition = new Vector3(horizontalOffset, data.HeightAbove, 0f);
        SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
        renderer.flipX = flipHorizontally;
        if (data.Material != null)
        {
            renderer.sharedMaterial = data.Material;
        }
        renderer.sprite = data.Frames[0];
        // 맞은 대상과 같은 자리라 거리 순서로는 줄기·돌 뒤에 가려진다. 맞은 대상보다 늘 앞에 그린다
        renderer.sortingOrder = SortInFront;
        float spriteWidth = Mathf.Max(0.0001f, data.Frames[0].bounds.size.x);
        visual.transform.localScale = Vector3.one * (data.WidthInCells / spriteWidth);

        SpriteSheetPlayer player = go.AddComponent<SpriteSheetPlayer>();
        player.data = data;
        player.spriteRenderer = renderer;
    }

    private void Update()
    {
        age += Time.deltaTime;
        int frame = Mathf.FloorToInt(age * data.FramesPerSecond);
        if (frame >= data.Frames.Length)
        {
            Destroy(gameObject);
            return;
        }
        spriteRenderer.sprite = data.Frames[frame];
    }
}
