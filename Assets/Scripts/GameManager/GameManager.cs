using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    public int totalEnemies = 3;

    [Header("Mission Settings")]
    [Tooltip("เปิดใช้งานภารกิจทำลายวัตถุ")]
    public bool useMissionObjectives = true;

    [Tooltip("จำนวนวัตถุเป้าหมายที่ต้องทำลาย")]
    public int totalMissionObjects = 1;

    private int enemiesRemaining;
    private int missionObjectsRemaining;

    private bool gameEnded;
    private bool isPaused;

    [Header("Scene Names")]
    public string gameOverSceneName = "GameOver";
    public string victorySceneName = "WinScene";
    public string mainMenuSceneName = "MainMenu";

    [Header("Pause UI")]
    public GameObject pausePanel;

    public bool GameEnded => gameEnded;
    public bool IsPaused => isPaused;

    public int EnemiesRemaining => enemiesRemaining;
    public int MissionObjectsRemaining => missionObjectsRemaining;

    // ตรวจสอบ Objective ที่จำเป็นต้องทำให้ครบ
    public bool AllObjectivesComplete
    {
        get
        {
            if (useMissionObjectives)
            {
                return missionObjectsRemaining <= 0;
            }
            else
            {
                return enemiesRemaining <= 0;
            }
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Time.timeScale = 1f;

        gameEnded = false;
        isPaused = false;

        enemiesRemaining = Mathf.Max(0, totalEnemies);
        missionObjectsRemaining = Mathf.Max(0, totalMissionObjects);

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (gameEnded)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    // Player ตาย
    public void PlayerDied()
    {
        if (gameEnded)
            return;

        gameEnded = true;
        isPaused = false;

        Time.timeScale = 1f;
        SceneManager.LoadScene(gameOverSceneName);
    }

    // Enemy ถูกกำจัด
    public void EnemyKilled()
    {
        if (gameEnded)
            return;

        enemiesRemaining = Mathf.Max(0, enemiesRemaining - 1);

        Debug.Log("Enemy เหลือ: " + enemiesRemaining);
    }

    // Mission Object ถูกทำลาย
    public void MissionObjectDestroyed()
    {
        if (gameEnded || !useMissionObjectives)
            return;

        if (missionObjectsRemaining <= 0)
            return;

        missionObjectsRemaining--;

        Debug.Log(
            "Mission Objects Remaining: " +
            missionObjectsRemaining + "/" +
            totalMissionObjects
        );
    }

    // ตรวจสอบ Mission เมื่อผู้เล่นเข้า Exit Zone
    public bool TryCompleteMission()
    {
        if (gameEnded)
            return false;

        if (!AllObjectivesComplete)
        {
            Debug.LogWarning(GetIncompleteMissionMessage());
            return false;
        }

        Debug.Log("Mission Complete! Player reached Exit Zone.");

        PlayerWon();
        return true;
    }

    // ข้อความแจ้งเตือนเมื่อ Mission ยังไม่ครบ
    public string GetIncompleteMissionMessage()
    {
        string message = "MISSION INCOMPLETE!\n";

        if (useMissionObjectives)
        {
            if (missionObjectsRemaining > 0)
            {
                message += "- Destroy Mission Objects (" +
                           missionObjectsRemaining +
                           " remaining)\n";
            }
        }
        else
        {
            if (enemiesRemaining > 0)
            {
                message += "- Defeat Enemies (" +
                           enemiesRemaining +
                           " remaining)\n";
            }
        }

        return message;
    }

    // Player ชนะ
    public void PlayerWon()
    {
        if (gameEnded)
            return;

        if (!AllObjectivesComplete)
        {
            Debug.LogWarning("ยังชนะไม่ได้! กรุณาทำ Mission ให้ครบ");
            return;
        }

        gameEnded = true;
        isPaused = false;

        Time.timeScale = 1f;

        SceneManager.LoadScene(victorySceneName);

        // ปลดล็อกด่านถัดไป
        LevelProgress.UnlockNextLevel();

        // ไปหน้า Win
        SceneManager.LoadScene("Win");
    }

    // เปิด/ปิด Pause
    public void TogglePause()
    {
        if (gameEnded)
            return;

        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    // หยุดเกม
    public void PauseGame()
    {
        if (gameEnded || isPaused)
            return;

        isPaused = true;
        Time.timeScale = 0f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }
    }

    // เล่นต่อ
    public void ResumeGame()
    {
        if (gameEnded || !isPaused)
            return;

        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    // Restart
    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    // กลับหน้าเมนูหลัก
    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // ออกจากเกม
    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();

        Debug.Log("Quit Game");
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}