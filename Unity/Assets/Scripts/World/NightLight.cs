using System.Collections.Generic;
using UnityEngine;

// 밤 어둠을 밝히는 빛 하나 (세부 기획서 CRF-03). 켜진 빛은 정적 목록에 들어가고, 밤 덮개(NightOverlayUI)가 읽는다.
// 모닥불이 먼저 쓰고, 나중의 횃불·거처 등도 같은 목록에 넣으면 된다.
public class NightLight : MonoBehaviour
{
    private static readonly List<NightLight> active = new List<NightLight>();

    public static IReadOnlyList<NightLight> Active => active;

    // 밝게 비추는 반경과 바깥 부드러운 폭 (칸)
    public float Radius { get; private set; }
    public float Feather { get; private set; }

    public void TurnOn(float radius, float feather)
    {
        Radius = radius;
        Feather = feather;
        if (!active.Contains(this))
        {
            active.Add(this);
        }
    }

    public void TurnOff()
    {
        active.Remove(this);
    }

    private void OnDisable()
    {
        TurnOff();
    }
}
