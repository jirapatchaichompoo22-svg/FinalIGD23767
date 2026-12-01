
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    // Retry กลับไปเริ่ม Game1 ใหม่
    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game1");
    }

    // ไปด่านถัดไป
    public void NextLevel()
    {
        Time.timeScale = 1f;

        int nextLevel = LevelManager.currentLevel + 1;
        string nextScene = "Game" + nextLevel;

        if (Application.CanStreamedLevelBeLoaded(nextScene))
        {
            LevelManager.SetLevel(nextLevel);
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            Debug.Log("ไม่มีด่านถัดไป: " + nextScene);
        }
    }

    // กลับหน้าเมนู
    public void MainMenu()
    {
        Time.timeScale = 1f;
        LevelManager.SetLevel(1);
        SceneManager.LoadScene("MainMenu");
    }
}
