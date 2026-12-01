
using UnityEngine;

public static class LevelProgress
{
    private const string UnlockKey = "UnlockedLevel";

    // ด่านสูงสุดที่ปลดล็อก
    public static int UnlockedLevel
    {
        get
        {
            return PlayerPrefs.GetInt(UnlockKey, 1);
        }
    }

    // ปลดล็อกด่านถัดไป
    public static void UnlockNextLevel()
    {
        int nextLevel = LevelManager.currentLevel + 1;

        if (nextLevel > UnlockedLevel)
        {
            PlayerPrefs.SetInt(UnlockKey, nextLevel);
            PlayerPrefs.Save();

            Debug.Log("ปลดล็อก Game" + nextLevel + " สำเร็จ!");
        }
    }

    // ตรวจสอบว่าด่านนี้เล่นได้หรือไม่
    public static bool IsLevelUnlocked(int level)
    {
        return level <= UnlockedLevel;
    }
}
