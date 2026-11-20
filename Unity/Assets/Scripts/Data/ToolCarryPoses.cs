using System;
using UnityEngine;

public sealed class ToolCarryPoses : ScriptableObject
{
    [Serializable]
    public struct Frame
    {
        [SerializeField] private Sprite source;
        [SerializeField] private Sprite pose;
        [SerializeField] private Vector2 grip;
        [SerializeField] private float angle;
        [SerializeField] private bool flipTool;

        [Tooltip("도구를 몸 앞에 그린다. 끄면 몸 뒤 (FIX-01 앞·뒤 휘두르기: 머리 뒤로 넘길 때·앞으로 내려칠 때가 다름)")]
        [SerializeField] private bool toolInFront;

        public Sprite Source => source;
        public Sprite Pose => pose;
        public Vector2 Grip => grip;
        public float Angle => angle;
        public bool FlipTool => flipTool;
        public bool ToolInFront => toolInFront;
    }

    [SerializeField] private Frame[] frames = Array.Empty<Frame>();

    public Frame[] Frames => frames;
}
