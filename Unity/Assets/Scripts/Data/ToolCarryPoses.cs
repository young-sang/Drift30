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

        public Sprite Source => source;
        public Sprite Pose => pose;
        public Vector2 Grip => grip;
        public float Angle => angle;
        public bool FlipTool => flipTool;
    }

    [SerializeField] private Frame[] frames = Array.Empty<Frame>();

    public Frame[] Frames => frames;
}
