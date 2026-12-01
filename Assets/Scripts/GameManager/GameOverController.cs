
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    // Retry ด่านปัจจุบัน
    public void Retry()
    {
        Time.timeScale = 1f;

        string currentScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentScene);
    }

    // ไปด่านถัดไป
    public void NextLevel()
    {
        Time.timeScale = 1f;

        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene.StartsWith("Game"))
        {
            int currentLevel = int.Parse(currentScene.Replace("Game", ""));
            int nextLevel = currentLevel + 1;

            string nextScene = "Game" + nextLevel;

            if (Application.CanStreamedLevelBeLoaded(nextScene))
            {
                SceneManager.LoadScene(nextScene);
            }
            else
            {
                Debug.Log("ไม่มี Scene ด่านถัดไป: " + nextScene);
            }
        }
    }

    // กลับหน้า Main Menu
    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
