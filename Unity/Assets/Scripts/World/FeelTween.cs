using System.Collections;
using UnityEngine;

// 그림 하나의 짧은 반응 움직임 (세부 기획서 UX-02). 그림(Transform)에 붙어 원래 크기·위치를 기억하고,
// 움직임이 끝나면 정확히 원래대로 돌려 둔다. 판정·충돌·저장 위치는 건드리지 않는다(R6).
// 같은 그림에 새 움직임이 오면 앞 움직임을 끊고 원래 모습에서 다시 시작한다(연타해도 커지거나 작아지지 않게).
public class FeelTween : MonoBehaviour
{
    private Vector3 baseScale;
    private Vector3 baseLocalPosition;
    private bool captured;
    private Coroutine running;

    public static FeelTween On(Transform target)
    {
        FeelTween tween = target.GetComponent<FeelTween>();
        return tween != null ? tween : target.gameObject.AddComponent<FeelTween>();
    }

    // 세로로 살짝 눌렸다 돌아온다 (착지·뜯기). 기준점(밑동)을 축으로 줄어든다
    public void Squash(FeelConfig feel)
    {
        Play(SquashRoutine(feel));
    }

    // 아래에서 자라나듯 세로로 커지고 끝에 살짝 넘쳤다 돌아온다 (놓기·심기)
    public void Grow(FeelConfig feel)
    {
        Play(GrowRoutine(feel));
    }

    // 나온 곳(worldFrom)에서 지금 자리까지 낮은 포물선으로 날아와 착지하며 눌린다 (떨어지기)
    public void Arc(Vector3 worldFrom, FeelConfig feel)
    {
        Play(ArcRoutine(worldFrom, feel));
    }

    // 그 자리에서 작아지며 사라지고, 다 작아지면 destroyRoot를 없앤다 (줍기)
    public void ShrinkAndDestroy(GameObject destroyRoot, FeelConfig feel)
    {
        Play(ShrinkRoutine(destroyRoot, feel));
    }

    private void Play(IEnumerator routine)
    {
        Capture();
        if (running != null)
        {
            StopCoroutine(running);
            Restore();
        }
        running = StartCoroutine(routine);
    }

    private void Capture()
    {
        if (captured)
        {
            return;
        }
        baseScale = transform.localScale;
        baseLocalPosition = transform.localPosition;
        captured = true;
    }

    private void Restore()
    {
        transform.localScale = baseScale;
        transform.localPosition = baseLocalPosition;
    }

    private IEnumerator SquashRoutine(FeelConfig feel)
    {
        float duration = feel.SquashSeconds;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            // 0 → 가장 눌림 → 1. 처음에 빨리 눌리고 천천히 돌아온다
            float k = t / duration;
            float squash = Mathf.Lerp(feel.SquashScale, 1f, k * k);
            SetVertical(squash);
            yield return null;
        }
        Restore();
        running = null;
    }

    private IEnumerator GrowRoutine(FeelConfig feel)
    {
        float duration = feel.GrowSeconds;
        float overshoot = feel.GrowOvershoot;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float k = t / duration;
            // 앞 70% 동안 0 → overshoot, 나머지 30% 동안 overshoot → 1
            float vertical = k < 0.7f ? Mathf.SmoothStep(0f, overshoot, k / 0.7f) : Mathf.Lerp(overshoot, 1f, (k - 0.7f) / 0.3f);
            SetVertical(vertical);
            yield return null;
        }
        Restore();
        running = null;
    }

    private IEnumerator ArcRoutine(Vector3 worldFrom, FeelConfig feel)
    {
        Transform parent = transform.parent;
        Vector3 landing = parent != null ? parent.TransformPoint(baseLocalPosition) : baseLocalPosition;
        Vector3 offset = worldFrom - landing;
        offset.y = 0f;
        float duration = feel.DropSeconds;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float k = t / duration;
            Vector3 position = landing + offset * (1f - k) + Vector3.up * (feel.DropHeight * 4f * k * (1f - k));
            transform.position = position;
            yield return null;
        }
        Restore();
        running = StartCoroutine(SquashRoutine(feel));
    }

    private IEnumerator ShrinkRoutine(GameObject destroyRoot, FeelConfig feel)
    {
        float duration = feel.Strength > 0f ? feel.PickupShrinkSeconds : 0f;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            transform.localScale = baseScale * (1f - t / duration);
            yield return null;
        }
        Destroy(destroyRoot);
    }

    private void SetVertical(float vertical)
    {
        transform.localScale = new Vector3(baseScale.x, baseScale.y * vertical, baseScale.z);
    }

    private void OnDisable()
    {
        // 움직임 중에 꺼지면(저장 불러오기 등) 원래 모습으로 남긴다
        if (captured && running != null)
        {
            Restore();
            running = null;
        }
    }
}
