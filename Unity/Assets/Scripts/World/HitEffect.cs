using UnityEngine;

// 나무·돌무더기를 도구로 맞힐 때 효과 그림(잎·돌 조각이 튀는 프레임)을 맞은 자리에서 한 번 재생한다 (UX-02).
// 판정(Choppable)의 Hit 신호만 받는다. 흔들림은 ChopHitAnimation이 따로 한다.
public class HitEffect : MonoBehaviour
{
    [SerializeField] private Choppable choppable;
    [SerializeField] private HitEffectData data;

    private void OnEnable()
    {
        choppable.Hit += Play;
    }

    private void OnDisable()
    {
        choppable.Hit -= Play;
    }

    private void Play()
    {
        if (data == null || data.Frames.Length == 0)
        {
            return;
        }
        SpriteSheetPlayer.Spawn(data, transform.position, flipHorizontally: false);
        SpriteSheetPlayer.Spawn(data, transform.position, flipHorizontally: true);
    }
}
