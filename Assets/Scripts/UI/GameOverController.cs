
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    public int maxLevel = 6;

    public void Retry()
    {
        LoadLevel(1);
    }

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

    private void LoadLevel(int level)
    {
        Time.timeScale = 1f;

        string sceneName = "Game" + level;

        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError("‰¡Ëæ∫ Scene: " + sceneName);
        }
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}
