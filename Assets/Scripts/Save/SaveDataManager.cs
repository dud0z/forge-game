using UnityEngine;
using System.IO;

/// <summary>
/// 세이브 데이터 관리 유틸리티.
/// 현재는 세이브 파일 존재 여부 확인만 담당하며,
/// 추후 실제 세이브/로드 로직이 추가될 예정.
/// </summary>
public static class SaveDataManager
{
    private static readonly string SaveFileName = "savegame.json";

    /// <summary>
    /// 세이브 파일이 존재하는지 확인한다.
    /// </summary>
    public static bool SaveFileExists()
    {
        string fullPath = Path.Combine(Application.persistentDataPath, SaveFileName);
        return File.Exists(fullPath);
    }

    /// <summary>
    /// 세이브 파일의 전체 경로를 반환한다.
    /// </summary>
    public static string GetSaveFilePath()
    {
        return Path.Combine(Application.persistentDataPath, SaveFileName);
    }
}
