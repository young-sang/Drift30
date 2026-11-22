using UnityEngine;

// 머리 위 혼잣말의 시간·움직임 (세부 기획서 UX-01 R6·4장).
[CreateAssetMenu(fileName = "SpeechConfig", menuName = "Drift30/Speech Config")]
public class SpeechConfig : ScriptableObject
{
    [Tooltip("말이 떠 있는 기본 시간 (초). UX-01: 1.0")]
    [SerializeField] private float baseSeconds = 1f;

    [Tooltip("글자 하나마다 늘어나는 시간 (초). 혼잣말은 짧은 안내보다 길어서 읽을 시간을 준다. UX-01: 0.07")]
    [SerializeField] private float secondsPerChar = 0.07f;

    [Tooltip("아무리 길어도 이 시간 안에 사라진다 (초). UX-01: 3.5")]
    [SerializeField] private float maxSeconds = 3.5f;

    [Tooltip("마지막에 흐려지며 사라지는 시간 (초). UX-01: 0.3")]
    [SerializeField] private float fadeSeconds = 0.3f;

    [Tooltip("머리 위 시작 높이 (칸)")]
    [SerializeField] private float heightAbove = 1.6f;

    [Tooltip("떠 있는 동안 위로 떠오르는 거리 (칸). UX-01: 0.3")]
    [SerializeField] private float riseCells = 0.3f;

    [Tooltip("차례를 기다리는 말의 최대 수. 넘치면 가장 오래된 말을 버린다. UX-01: 2")]
    [SerializeField] private int maxQueued = 2;

    public float FadeSeconds => fadeSeconds;
    public float HeightAbove => heightAbove;
    public float RiseCells => riseCells;
    public int MaxQueued => maxQueued;

    public float DurationFor(string text)
    {
        int length = string.IsNullOrEmpty(text) ? 0 : text.Length;
        return Mathf.Min(maxSeconds, baseSeconds + secondsPerChar * length);
    }

    private void OnValidate()
    {
        baseSeconds = Mathf.Max(0.1f, baseSeconds);
        secondsPerChar = Mathf.Max(0f, secondsPerChar);
        maxSeconds = Mathf.Max(baseSeconds, maxSeconds);
        fadeSeconds = Mathf.Clamp(fadeSeconds, 0f, baseSeconds);
        maxQueued = Mathf.Max(0, maxQueued);
    }
}
