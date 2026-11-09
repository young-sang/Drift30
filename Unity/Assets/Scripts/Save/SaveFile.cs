using System;
using System.IO;
using UnityEngine;

// 저장 파일 하나를 읽고 쓰고 지운다 (GAME_SPEC 3장: JsonUtility + 파일 저장). 무엇을 담을지는 GameSaver가 정한다.
// 파일은 기기의 앱 데이터 폴더(Application.persistentDataPath)에 둔다.
public static class SaveFile
{
    public static string PathFor(string fileName)
    {
        return Path.Combine(Application.persistentDataPath, fileName);
    }

    public static bool Exists(string fileName)
    {
        return TryRead(fileName, out _);
    }

    public static void Write(string fileName, SaveData data)
    {
        // 쓰다 꺼져도 앞 저장이 깨지지 않게 임시 파일에 다 쓴 뒤 바꿔 끼운다
        string path = PathFor(fileName);
        string temp = path + ".tmp";
        File.WriteAllText(temp, JsonUtility.ToJson(data, true));
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        File.Move(temp, path);
    }

    // 깨졌거나 읽을 수 없는 파일은 없는 것으로 본다 (spec Edge Cases)
    public static bool TryRead(string fileName, out SaveData data)
    {
        data = null;
        string path = PathFor(fileName);
        if (!File.Exists(path))
        {
            return false;
        }
        try
        {
            data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
        }
        catch (Exception e)
        {
            Debug.LogWarning("저장 파일을 읽지 못했다: " + e.Message);
            data = null;
        }
        return data != null;
    }

    public static void Delete(string fileName)
    {
        string path = PathFor(fileName);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
