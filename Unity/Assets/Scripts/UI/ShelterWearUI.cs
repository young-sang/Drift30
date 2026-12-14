using System.Collections.Generic;
using UnityEngine;

// 펼친 은신처마다 머리 위에 남은 횟수 막대를 띄운다 (세부 기획서 NOM-01). 인벤토리 칸 막대(WearBar)와 같은 모양.
// 은신처는 몇 개 안 되므로 은신처 수만큼 막대를 만들어 두고 매 프레임 자리만 옮긴다.
public class ShelterWearUI : MonoBehaviour
{
    [SerializeField] private Camera worldCamera;

    [Tooltip("막대를 담는 칸 크기 (1920×1080 기준 픽셀). 막대는 이 칸 폭의 72%, 높이의 7%로 그려진다(WearBar)")]
    [SerializeField] private Vector2 holderSize = new Vector2(120f, 100f);

    [Tooltip("자는 동안 숨긴다")]
    [SerializeField] private ShelterUser sleeper;

    private readonly List<RectTransform> holders = new List<RectTransform>();
    private readonly List<RectTransform> fills = new List<RectTransform>();
    private RectTransform canvasRect;

    private void Awake()
    {
        canvasRect = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
    }

    private void LateUpdate()
    {
        IReadOnlyList<Shelter> shelters = Shelter.Active;
        bool hidden = sleeper != null && sleeper.IsSleeping;
        while (holders.Count < shelters.Count)
        {
            AddHolder();
        }
        for (int i = 0; i < holders.Count; i++)
        {
            bool show = !hidden && i < shelters.Count && Place(holders[i], shelters[i]);
            if (holders[i].gameObject.activeSelf != show)
            {
                holders[i].gameObject.SetActive(show);
            }
            if (show)
            {
                ShelterData data = shelters[i].Data;
                WearBar.Set(fills[i], data.Item, shelters[i].Used);
            }
        }
    }

    // 카메라 뒤면 숨긴다
    private bool Place(RectTransform holder, Shelter shelter)
    {
        Vector3 screen = worldCamera.WorldToScreenPoint(shelter.BarPoint);
        if (screen.z <= 0f)
        {
            return false;
        }
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screen, null, out Vector2 local))
        {
            holder.position = canvasRect.TransformPoint(local);
        }
        return true;
    }

    private void AddHolder()
    {
        GameObject go = new GameObject("ShelterWear", typeof(RectTransform));
        go.transform.SetParent(transform, false);
        RectTransform holder = (RectTransform)go.transform;
        holder.anchorMin = holder.anchorMax = new Vector2(0.5f, 0.5f);
        holder.sizeDelta = holderSize;
        fills.Add(WearBar.Create(holder));
        holders.Add(holder);
    }
}
