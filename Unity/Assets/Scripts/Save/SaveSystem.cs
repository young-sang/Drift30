using System.IO;
using UnityEngine;

// 저장 파일 읽기·쓰기·지우기 (세부 기획서 SAV-01). 저장 칸은 하나: persistentDataPath/save.json.
public static class SaveSystem
{
    private const string FileName = "save.json";

    public static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

    // 읽을 수 있고 형식 번호가 맞는 저장이 있을 때만 true
    public static bool HasSave => Load() != null;

    public static void Write(SaveData data)
    {
        File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
    }

    public static SaveData Load()
    {
        if (!File.Exists(FilePath))
        {
            return null;
        }
        try
        {
            SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
            return data != null && data.Version == SaveData.CurrentVersion ? data : null;
        }
        catch (System.Exception exception)
        {
            // 깨진 파일은 없는 것으로 친다(새로 시작은 가능하게)
            Debug.LogWarning($"저장 파일을 읽지 못했다: {exception.Message}");
            return null;
        }
    }

    public static void Delete()
    {
        if (File.Exists(FilePath))
        {
            File.Delete(FilePath);
        }
    }
}

// 시작 화면에서 고른 것을 섬 씬으로 넘긴다. 섬 씬을 바로 켜면(에디터 테스트) 비어 있어 새 섬이 된다.
public static class GameSession
{
    // 이어할 저장. null이면 새 섬
    public static SaveData PendingSave;

    // 제목 화면 [새로 시작]으로 들어왔는지. 켜져 있으면 섬에서 조작법 카드를 한 번 띄우고 끈다 (UX-04)
    public static bool ShowGuide;
}
