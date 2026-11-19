using UnityEngine;

// 플레이어 이동·표현 수치. 플레이 테스트 뒤 코드 수정 없이 인스펙터에서 바꾸려고 에셋으로 뺐다.
[CreateAssetMenu(fileName = "PlayerMovementConfig", menuName = "Drift30/Player Movement Config")]
public class PlayerMovementConfig : ScriptableObject
{
    [Tooltip("이동 속도 (칸/초). 세부 기획서 001: 4")]
    [SerializeField] private float moveSpeed = 4f;

    [Tooltip("몸통 충돌체 반지름 (유닛). 0.3 = 지름 0.6칸이라 한 칸짜리 길도 지나간다")]
    [SerializeField] private float colliderRadius = 0.3f;

    [Tooltip("배율 1일 때 퍼펫 기준점(골반)에서 발바닥까지 거리 (유닛). 그림을 기울여도 발이 땅에 닿게 기준점을 이만큼 올린다")]
    [SerializeField] private float puppetFootOffset = 0.5f;

    [Tooltip("퍼펫 크기 배율. 원본 퍼펫 키가 약 0.9칸이라 SYS-03의 키 약 1.2칸에 맞춰 1.32")]
    [SerializeField] private float puppetScale = 1.32f;

    [Tooltip("이 속도(칸/초)보다 느리면 멈춘 것으로 보고 대기 동작을 한다")]
    [SerializeField] private float idleSpeed = 0.1f;

    public float MoveSpeed => moveSpeed;
    public float ColliderRadius => colliderRadius;
    public float PuppetFootOffset => puppetFootOffset;
    public float PuppetScale => puppetScale;
    public float IdleSpeed => idleSpeed;

    private void OnValidate()
    {
        moveSpeed = Mathf.Max(0.1f, moveSpeed);
        // 0.5를 넘으면 한 칸짜리 길에서 끼므로 막는다
        colliderRadius = Mathf.Clamp(colliderRadius, 0.1f, 0.5f);
        puppetFootOffset = Mathf.Max(0f, puppetFootOffset);
        puppetScale = Mathf.Max(0.1f, puppetScale);
        idleSpeed = Mathf.Max(0f, idleSpeed);
    }
}
