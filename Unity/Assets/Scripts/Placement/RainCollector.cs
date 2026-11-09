using UnityEngine;

// 놓인 빗물받이 (GAME_SPEC 5-3). 일정 시간마다 물이 1회분씩 최대까지 고인다.
// 물을 꺼내 쓰는 규칙(물병 채우기 우선, 없으면 한 모금)은 샘물과 같게 ResourceGatherer가 처리한다 (세부 기획서 007 Q4).
public class RainCollector : Interactable
{
    [SerializeField] private PlaceablesConfig config;

    private float timer;

    public int Charges { get; private set; }
    public int MaxCharges => config.RainMaxCharges;

    // 다음 1회분까지 쌓인 시간. 저장이 쓴다
    public float Timer => timer;

    public void LoadState(int charges, float elapsedTimer)
    {
        Charges = Mathf.Clamp(charges, 0, config.RainMaxCharges);
        timer = Mathf.Max(0f, elapsedTimer);
    }

    public override bool IsAvailable => true;

    private void Update()
    {
        if (Charges >= config.RainMaxCharges)
        {
            // 가득 찬 동안은 시간이 쌓이지 않는다. 꺼내 쓰면 그때부터 다시 고인다
            timer = 0f;
            return;
        }

        timer += Time.deltaTime;
        if (timer >= config.RainSecondsPerCharge)
        {
            timer -= config.RainSecondsPerCharge;
            Charges++;
        }
    }

    // 꺼낸 만큼 돌려준다
    public int Take(int amount)
    {
        int taken = Mathf.Clamp(amount, 0, Charges);
        Charges -= taken;
        return taken;
    }

    public override string GetPromptDetail()
    {
        return string.Format(config.RainAmountFormat, Charges, config.RainMaxCharges);
    }
}
