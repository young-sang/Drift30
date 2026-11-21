using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlayerToolCarry : MonoBehaviour
{
    private static readonly int SideSwingState = Animator.StringToHash("Base Layer.SideToolSwing");

    public enum Tool
    {
        EmptyHand,
        StoneAxe,
        Pickaxe,
        // 휘두르지 않고 손에 들기만 한다. 스페이스는 맨손과 같다 (LIT-01 Q5)
        Torch
    }

    [Tooltip("손 칸이 든 도구를 정한다 (INV-02). 인스펙터로 바꾸던 테스트 칸은 없앴다")]
    [SerializeField] private PlayerEquipment equipment;
    [SerializeField] private ToolCarryPoses poses;
    [SerializeField] private ToolCarryPoses swingPoses;
    [SerializeField] private Animator swingAnimator;
    [SerializeField] private SpriteRenderer animatedBody;
    [SerializeField] private SpriteRenderer carryBody;
    [SerializeField] private SpriteRenderer toolRenderer;
    [SerializeField] private Sprite stoneAxe;
    [SerializeField] private Sprite pickaxe;

    [Tooltip("손에 든 횃불 그림 (LIT-01). 도끼와 같은 손잡이 기준점·자세 데이터로 얹는다")]
    [SerializeField] private Sprite torch;

    private readonly Dictionary<Sprite, ToolCarryPoses.Frame> frames = new();
    private bool useSideSwing;
    private float swingProgress;
    private float swingAngle;

    // 휘두르기(ACT-01)가 읽는 지금 든 도구. 손 칸(INV-02)을 따른다
    public Tool EquippedTool => equipment != null ? equipment.HandTool : Tool.EmptyHand;

    public void BeginSwing(bool facingSide)
    {
        useSideSwing = facingSide && swingAnimator != null && swingPoses != null;
    }

    public void SetSwingPose(float progress, float angle)
    {
        swingProgress = progress;
        swingAngle = angle;
    }

    public void EndSwing()
    {
        useSideSwing = false;
        SetSwingPose(0f, 0f);
    }

    private void Awake()
    {
        if (swingAnimator != null)
        {
            swingAnimator.speed = 0f;
        }
        foreach (ToolCarryPoses.Frame frame in poses.Frames)
        {
            frames.Add(frame.Source, frame);
        }
        if (swingPoses != null)
        {
            foreach (ToolCarryPoses.Frame frame in swingPoses.Frames)
            {
                frames.Add(frame.Source, frame);
            }
        }
    }

    private void LateUpdate()
    {
        Sprite tool = EquippedTool switch
        {
            Tool.StoneAxe => stoneAxe,
            Tool.Pickaxe => pickaxe,
            Tool.Torch => torch,
            _ => null
        };

        // 타격 시간은 도구 사용 로직이 정하고, 클립은 그 시간에 해당하는 자세를 표시한다.
        Sprite source = animatedBody.sprite;
        if (tool != null && useSideSwing)
        {
            swingAnimator.Play(SideSwingState, 0, swingProgress);
            swingAnimator.Update(0f);
            source = carryBody.sprite;
        }
        if (tool == null || source == null ||
            !frames.TryGetValue(source, out ToolCarryPoses.Frame frame))
        {
            ShowEmptyHand();
            return;
        }

        bool mirrored = animatedBody.flipX;
        float side = mirrored ? -1f : 1f;
        carryBody.sprite = frame.Pose;
        carryBody.flipX = mirrored;
        toolRenderer.sprite = tool;
        toolRenderer.flipX = frame.FlipTool ^ mirrored;
        toolRenderer.sortingOrder = carryBody.sortingOrder + (frame.ToolInFront ? 1 : -1);
        toolRenderer.transform.SetLocalPositionAndRotation(
            new Vector3(frame.Grip.x * side, frame.Grip.y, 0f),
            Quaternion.Euler(0f, 0f, (frame.Angle + (useSideSwing ? 0f : swingAngle)) * side));

        animatedBody.forceRenderingOff = true;
        carryBody.enabled = true;
        toolRenderer.enabled = true;
    }

    private void OnDisable()
    {
        ShowEmptyHand();
    }

    private void ShowEmptyHand()
    {
        animatedBody.forceRenderingOff = false;
        carryBody.enabled = false;
        toolRenderer.enabled = false;
    }
}
