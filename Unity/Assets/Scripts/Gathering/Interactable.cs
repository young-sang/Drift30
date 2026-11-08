using UnityEngine;

// E로 상호작용할 수 있는 것(자원, 샘물)의 공통 기반. 감지·대상 고르기·E 표시가 종류와 상관없이 같은 규칙을 쓰게 한다.
public abstract class Interactable : MonoBehaviour
{
    public abstract bool IsAvailable { get; }

    // E 표시를 띄울 기준점. 자원은 밑동, 넓은 연못은 보는 사람에게 가장 가까운 가장자리
    public virtual Vector2 GetPromptAnchor(Vector2 viewer)
    {
        return transform.position;
    }

    // E 표시 아래 덧붙일 상태 글자 (모닥불 "남은 6:30", 빗물받이 "물 1/2"). 없으면 null
    public virtual string GetPromptDetail()
    {
        return null;
    }

    // 가장 가까운 대상을 고를 때 쓰는 거리. 자원은 밑동까지, 넓은 연못은 가장자리까지 잰다
    public virtual float DistanceTo(Vector2 point)
    {
        return Vector2.Distance(transform.position, point);
    }
}
