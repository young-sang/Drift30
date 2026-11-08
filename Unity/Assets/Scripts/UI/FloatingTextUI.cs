using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 플레이어 머리 위에 "+2 나뭇가지", "도끼가 필요하다", "+12 배고픔" 같은 글자를 띄워 위로 떠오르며 사라지게 한다.
// 카메라 이동 뒤 위치로 맞추려고 GatherPromptUI처럼 실행 순서를 늦춘다.
[DefaultExecutionOrder(100)]
public class FloatingTextUI : MonoBehaviour
{
    private class Entry
    {
        public Text Label;
        public float Elapsed;
    }

    [SerializeField] private ResourceGatherer gatherer;
    [SerializeField] private ItemConsumer consumer;
    [SerializeField] private Crafter crafter;
    [SerializeField] private TorchHolder torchHolder;
    [SerializeField] private GatheringConfig config;
    [SerializeField] private InventoryConfig inventoryConfig;
    [SerializeField] private Camera worldCamera;

    [Tooltip("글자가 따라다닐 대상 (플레이어)")]
    [SerializeField] private Transform anchor;

    [Tooltip("복제해서 쓰는 꺼진 글자 원본")]
    [SerializeField] private Text template;

    private readonly List<Entry> entries = new List<Entry>();

    private void OnEnable()
    {
        gatherer.Gathered += HandleGathered;
        gatherer.ToolMissing += HandleToolMissing;
        gatherer.InventoryFull += HandleInventoryFull;
        gatherer.Drank += HandleDrank;
        consumer.Consumed += HandleConsumed;
        gatherer.ContainerFilled += HandleContainerFilled;
        gatherer.Feedback += Spawn;
        crafter.Crafted += HandleCrafted;
        crafter.CraftFailed += HandleCraftFailed;
        torchHolder.Feedback += Spawn;
    }

    private void OnDisable()
    {
        gatherer.Gathered -= HandleGathered;
        gatherer.ToolMissing -= HandleToolMissing;
        gatherer.InventoryFull -= HandleInventoryFull;
        gatherer.Drank -= HandleDrank;
        consumer.Consumed -= HandleConsumed;
        gatherer.ContainerFilled -= HandleContainerFilled;
        gatherer.Feedback -= Spawn;
        crafter.Crafted -= HandleCrafted;
        crafter.CraftFailed -= HandleCraftFailed;
        torchHolder.Feedback -= Spawn;
    }

    private void HandleContainerFilled(ItemData container)
    {
        Spawn(string.Format(config.ContainerFilledFormat, container.DisplayName));
    }

    private void HandleCrafted(RecipeData recipe)
    {
        Spawn(string.Format(config.GatheredFormat, recipe.ResultCount, recipe.Result.DisplayName));
    }

    // 재료 부족·모닥불 조건은 목록에서 이미 보이므로, 눌렀을 때 알려 줄 것은 가방이 찬 경우뿐이다
    private void HandleCraftFailed(RecipeData recipe, CraftBlock block)
    {
        if (block == CraftBlock.NoRoom)
        {
            Spawn(inventoryConfig.InventoryFullText);
        }
    }

    // 가득이라 실제로 덜 올라도 아이템 회복량을 그대로 보인다 (세부 기획서 005 Q2)
    private void HandleConsumed(ItemData item)
    {
        Spawn(ItemEffectText.Gain(item));
    }

    private void HandleDrank(float amount)
    {
        Spawn(ItemEffectText.Gain(StatType.Thirst, amount));
    }

    private void HandleInventoryFull(ItemData item)
    {
        Spawn(inventoryConfig.InventoryFullText);
    }

    private void HandleGathered(ItemData item, int amount)
    {
        Spawn(string.Format(config.GatheredFormat, amount, item.DisplayName));
    }

    private void HandleToolMissing(ResourceNodeData node)
    {
        Spawn(node.ToolMissingText);
    }

    private void Spawn(string message)
    {
        // 같은 문구를 연타해도 겹쳐 쌓이지 않게, 남아 있는 글자는 새 글자에 자리를 내준다
        foreach (Entry old in entries)
        {
            Destroy(old.Label.gameObject);
        }
        entries.Clear();

        Text label = Instantiate(template, template.transform.parent);
        label.text = message;
        label.gameObject.SetActive(true);
        entries.Add(new Entry { Label = label });
        Place(entries[0]);
    }

    private void LateUpdate()
    {
        for (int i = entries.Count - 1; i >= 0; i--)
        {
            Entry entry = entries[i];
            entry.Elapsed += Time.deltaTime;
            if (entry.Elapsed >= config.FloatingTextDuration)
            {
                Destroy(entry.Label.gameObject);
                entries.RemoveAt(i);
                continue;
            }
            Place(entry);
        }
    }

    private void Place(Entry entry)
    {
        float t = entry.Elapsed / config.FloatingTextDuration;
        float height = config.FloatingTextStartHeight + config.FloatingTextRise * t;
        entry.Label.rectTransform.position = worldCamera.WorldToScreenPoint(anchor.position + Vector3.up * height);

        // 뒤쪽 절반 동안 흐려진다
        Color color = entry.Label.color;
        color.a = Mathf.Clamp01((1f - t) * 2f);
        entry.Label.color = color;
    }
}
