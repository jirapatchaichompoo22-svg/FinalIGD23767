
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelectionController : MonoBehaviour
{
    [Header("Level Buttons")]
    public Button[] levelButtons;

    private void Start()
    {
        UpdateLevelButtons();
    }

    // อัปเดตสถานะปุ่มแต่ละด่าน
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

    // เลือกด่าน
    public void PlayLevel(int level)
    {
        if (!LevelProgress.IsLevelUnlocked(level))
        {
            Debug.Log("ด่านนี้ยังไม่ปลดล็อก!");
            return;
        }

        Time.timeScale = 1f;

        LevelManager.SetLevel(level);

        string sceneName = "Game" + level;

        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError("ไม่พบ Scene: " + sceneName);
        }
    }

    // กลับหน้าเมนู
    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
