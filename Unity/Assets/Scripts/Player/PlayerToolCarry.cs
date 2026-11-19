using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlayerToolCarry : MonoBehaviour
{
    public enum Tool
    {
        EmptyHand,
        StoneAxe,
        Pickaxe
    }

    [SerializeField] private Tool equippedTool;
    [SerializeField] private ToolCarryPoses poses;
    [SerializeField] private SpriteRenderer animatedBody;
    [SerializeField] private SpriteRenderer carryBody;
    [SerializeField] private SpriteRenderer toolRenderer;
    [SerializeField] private Sprite stoneAxe;
    [SerializeField] private Sprite pickaxe;

    private readonly Dictionary<Sprite, ToolCarryPoses.Frame> frames = new();

    // 휘두르기(ACT-01)가 읽는 지금 든 도구
    public Tool EquippedTool => equippedTool;

    // 휘두르기가 손에 든 각도에 더하는 값 (도). ART-03 애니메이션이 오기 전 임시 휘두르기용
    public float SwingAngle { get; set; }

    private void Awake()
    {
        foreach (ToolCarryPoses.Frame frame in poses.Frames)
        {
            frames.Add(frame.Source, frame);
        }
    }

    private void LateUpdate()
    {
        Sprite tool = equippedTool switch
        {
            Tool.StoneAxe => stoneAxe,
            Tool.Pickaxe => pickaxe,
            _ => null
        };

        // Animator가 갱신한 원본 프레임을 읽어 몸과 손잡이를 같은 화면에 표시한다.
        if (tool == null || animatedBody.sprite == null ||
            !frames.TryGetValue(animatedBody.sprite, out ToolCarryPoses.Frame frame))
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
        toolRenderer.transform.SetLocalPositionAndRotation(
            new Vector3(frame.Grip.x * side, frame.Grip.y, 0f),
            Quaternion.Euler(0f, 0f, (frame.Angle + SwingAngle) * side));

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
