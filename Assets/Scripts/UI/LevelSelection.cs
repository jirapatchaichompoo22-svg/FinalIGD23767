
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelection : MonoBehaviour
{
    [Header("Level Buttons")]
    public Button[] levelButtons;

    private void Start()
    {
        UpdateLevelButtons();
    }

    // Õ—ª‡¥µªÿË¡¥Ë“π 1-6
    public void UpdateLevelButtons()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int level = i + 1;

            if (levelButtons[i] != null)
            {
                levelButtons[i].interactable =
                    LevelProgress.IsLevelUnlocked(level);
            }
        }
    }

    public void PlayLevel1() { PlayLevel(1); }
    public void PlayLevel2() { PlayLevel(2); }
    public void PlayLevel3() { PlayLevel(3); }
    public void PlayLevel4() { PlayLevel(4); }
    public void PlayLevel5() { PlayLevel(5); }
    public void PlayLevel6() { PlayLevel(6); }

    private void PlayLevel(int level)
    {
        if (!LevelProgress.IsLevelUnlocked(level))
        {
            Debug.Log("¥Ë“ππ’È¬—ß‰¡Ëª≈¥≈ÁÕ°!");
            return;
        }

        Time.timeScale = 1f;
        LevelManager.SetLevel(level);

        SceneManager.LoadScene("Game" + level);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
