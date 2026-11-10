using System;

// 새벽 자동 저장 한 번에 담는 내용 (세부 기획서 009 Q3). JsonUtility로 그대로 글자로 바뀐다.
// 아이템은 에셋 대신 ItemData.Id로 적어, 불러올 때 SaveConfig의 목록에서 다시 찾는다.
[Serializable]
public class SaveData
{
    public int version = 1;
    public float elapsedSeconds;
    public float playerX;
    public float playerY;
    public float health;
    public float hunger;
    public float thirst;
    public float temperature;
    public SlotSave[] slots;
    // 씬의 ResourceNodes 아래 순서와 같다
    public NodeSave[] nodes;
    public PlacedSave[] placed;
    public string torchItem;
    public float torchSeconds;
    public int craftCount;
}

[Serializable]
public class SlotSave
{
    public string item;
    public int count;
    public int charges;
}

[Serializable]
public class NodeSave
{
    public int hitsLeft;
    public bool available;
    public bool waiting;
    public float timeLeft;
}

[Serializable]
public class PlacedSave
{
    public string item;
    public float x;
    public float y;
    // 모닥불 남은 연료
    public float fuel;
    // 빗물받이 고인 물과 다음 1회분까지 쌓인 시간
    public int charges;
    public float timer;
}
