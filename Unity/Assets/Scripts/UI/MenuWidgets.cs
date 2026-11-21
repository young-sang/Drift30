using System;
using UnityEngine;
using UnityEngine.UI;

// 시작 화면·Esc 메뉴가 함께 쓰는 단순한 UI 조각 (세부 기획서 SAV-01). 게임 오버 화면과 같은 모양으로 맞춘다.
public static class MenuWidgets
{
    public static readonly Color DimColor = new Color(0f, 0f, 0f, 0.75f);
    public static readonly Color ButtonColor = new Color(0.55f, 0.42f, 0.28f, 1f);

    // 화면 전체를 어둡게 덮고 아래 UI 클릭을 막는 판
    public static RectTransform Panel(string name, Transform parent, Color color)
    {
        RectTransform rect = Rect(name, parent);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = true;
        return rect;
    }

    public static Text Label(string name, Transform parent, Font font, int size, Vector2 position, Vector2 boxSize, string text)
    {
        RectTransform rect = Rect(name, parent);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = boxSize;
        rect.anchoredPosition = position;
        Text label = rect.gameObject.AddComponent<Text>();
        label.font = font;
        label.fontSize = size;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.raycastTarget = false;
        label.text = text;
        rect.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.9f);
        return label;
    }

    public static Button Button(string name, Transform parent, Font font, Vector2 position, string text, Action onClick)
    {
        RectTransform rect = Rect(name, parent);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(260f, 60f);
        rect.anchoredPosition = position;
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = ButtonColor;
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(() => onClick());
        Text label = Label("Label", rect, font, 28, Vector2.zero, rect.sizeDelta, text);
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
        return button;
    }

    public static RectTransform Rect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }
}
