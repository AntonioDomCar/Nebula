using UnityEngine;

public static class LevelProgress
{
    private const string Key = "LevelsCompleted";

    public static int Completed => PlayerPrefs.GetInt(Key, 0);

    // El nivel 1 siempre está abierto. Cada uno se abre al pasar el anterior.
    public static bool IsUnlocked(int level) => level <= Completed + 1;

    public static void CompleteLevel(int level)
    {
        if (level <= Completed) return;
        PlayerPrefs.SetInt(Key, level);
        PlayerPrefs.Save();
    }

    public static void UnlockAll(int totalLevels)
    {
        PlayerPrefs.SetInt(Key, totalLevels);
        PlayerPrefs.Save();
    }

    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(Key);
        PlayerPrefs.Save();
    }
}