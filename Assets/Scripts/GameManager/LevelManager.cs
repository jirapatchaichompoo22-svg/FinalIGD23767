
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static int currentLevel = 1;

    public static void SetLevel(int level)
    {
        currentLevel = level;
    }
}
