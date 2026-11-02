using System;
using System.Collections.Generic;
using UnityEngine;

// 인벤토리(003) 전까지 채집한 자원을 개수만 쌓아 두는 임시 보관함.
// 003에서 진짜 인벤토리로 바꿔 끼우므로 기능은 최소로 둔다.
public class TemporaryStash : MonoBehaviour
{
    private readonly Dictionary<ItemData, int> counts = new Dictionary<ItemData, int>();
    // 화면 글자가 매번 같은 순서로 보이게 처음 들어온 순서를 기억한다
    private readonly List<ItemData> order = new List<ItemData>();

    public event Action Changed;

    public IReadOnlyList<ItemData> Items => order;

    public void Add(ItemData item, int amount)
    {
        if (item == null || amount <= 0)
        {
            return;
        }

        if (counts.TryGetValue(item, out int current))
        {
            counts[item] = current + amount;
        }
        else
        {
            counts[item] = amount;
            order.Add(item);
        }

        Changed?.Invoke();
    }

    public int GetCount(ItemData item)
    {
        return item != null && counts.TryGetValue(item, out int count) ? count : 0;
    }
}
