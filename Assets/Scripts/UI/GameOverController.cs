
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    public int maxLevel = 6;

    [Header("Pause Settings")]
    public GameObject pausePanel;
    public GameObject pauseMenu;

    // Resume เกม
    public void ResumeGame()
    {
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (pauseMenu != null)
            pauseMenu.SetActive(false);

        Debug.Log("Resume Game!");
    }

    // Retry กลับไปเริ่ม Scene เดิมที่เล่นก่อน GameOver
    public void Retry()
    {
        LoadLevel(LevelManager.currentLevel);
    }

    // ไปด่านถัดไป
    public void NextLevel()
    {
        int nextLevel = LevelManager.currentLevel + 1;

        if (nextLevel > maxLevel)
        {
            MainMenu();
            return;
        }

        LoadLevel(nextLevel);
    }

    // โหลด Scene
    private void LoadLevel(int level)
    {
        Time.timeScale = 1f;

        string sceneName = "Game" + level;

        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }
        else
        {
            Debug.LogError("ไม่พบ Scene: " + sceneName);
        }
    }

    // กลับหน้า Main Menu
    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    // ออกจากเกม
    public void ExitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();

        Debug.Log("Quit Game");
    }
}
