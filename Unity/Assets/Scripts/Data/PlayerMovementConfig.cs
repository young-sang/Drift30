using UnityEngine;

// 플레이어 이동 수치. 플레이 테스트 뒤 코드 수정 없이 인스펙터에서 바꾸려고 에셋으로 뺐다.
[CreateAssetMenu(fileName = "PlayerMovementConfig", menuName = "Drift30/Player Movement Config")]
public class PlayerMovementConfig : ScriptableObject
{
    [Tooltip("이동 속도 (칸/초). 세부 기획서 001: 4")]
    [SerializeField] private float moveSpeed = 4f;

    [Tooltip("걷기 그림 한 장을 보여 주는 시간 (초). ART-01: 0.15 (4프레임 한 바퀴 0.6초)")]
    [SerializeField] private float walkFrameInterval = 0.15f;

    [Tooltip("발 쪽 원형 충돌체 반지름 (유닛). 0.3 = 지름 0.6칸이라 한 칸짜리 길도 지나간다")]
    [SerializeField] private float colliderRadius = 0.3f;

    public float MoveSpeed => moveSpeed;
    public float WalkFrameInterval => walkFrameInterval;
    public float ColliderRadius => colliderRadius;

    private void OnValidate()
    {
        moveSpeed = Mathf.Max(0.1f, moveSpeed);
        walkFrameInterval = Mathf.Max(0.02f, walkFrameInterval);
        // 0.5를 넘으면 한 칸짜리 길에서 끼므로 막는다
        colliderRadius = Mathf.Clamp(colliderRadius, 0.1f, 0.5f);
    }
}
