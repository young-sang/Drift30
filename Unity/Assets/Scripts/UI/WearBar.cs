using UnityEngine;
using UnityEngine.UI;

// 칸 아래쪽에 남은 시간 막대를 그린다 (세부 기획서 LIT-01 쓰던 횃불). 인벤토리 칸과 손 칸이 함께 쓴다.
// 닳는 아이템(ItemData.HasWear: 횃불의 시간, NOM-01 은신처의 횟수)이 있을 때만 보이고, 남은 비율만큼 채운다.
// 펼친 은신처 머리 위 막대(ShelterWearUI)도 같은 모양을 쓴다.
public static class WearBar
{
    private static readonly Color BackColor = new Color(0f, 0f, 0f, 0.65f);
    private static readonly Color FillColor = new Color(1f, 0.72f, 0.25f, 1f);

    // 칸 안에 막대를 만들고 채움 이미지를 돌려준다 (배경은 그 부모)
    public static RectTransform Create(Transform slot)
    {
        RectTransform back = NewRect("WearBar", slot);
        back.anchorMin = new Vector2(0.14f, 0.07f);
        back.anchorMax = new Vector2(0.86f, 0.14f);
        back.offsetMin = back.offsetMax = Vector2.zero;
        Image backImage = back.gameObject.AddComponent<Image>();
        backImage.color = BackColor;
        backImage.raycastTarget = false;

        RectTransform fill = NewRect("Fill", back);
        fill.anchorMin = Vector2.zero;
        fill.anchorMax = Vector2.one;
        fill.offsetMin = fill.offsetMax = Vector2.zero;
        Image fillImage = fill.gameObject.AddComponent<Image>();
        fillImage.color = FillColor;
        fillImage.raycastTarget = false;

        back.gameObject.SetActive(false);
        return fill;
    }

    public static void Set(RectTransform fill, ItemData item, float used)
    {
        bool show = item != null && item.HasWear;
        GameObject back = fill.parent.gameObject;
        if (back.activeSelf != show)
        {
            back.SetActive(show);
        }
        if (show)
        {
            fill.anchorMax = new Vector2(Mathf.Clamp01(1f - used / item.WearMax), 1f);
        }
    }

    private static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }
}
