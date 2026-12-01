
using UnityEngine;

public class LevelInitializer : MonoBehaviour
{
    private void Start()
    {
        string sceneName = UnityEngine.SceneManagement
            .SceneManager.GetActiveScene().name;

        if (sceneName.StartsWith("Game"))
        {
            string number = sceneName.Substring(4);

            if (int.TryParse(number, out int level))
            {
                LevelManager.SetLevel(level);
                Debug.Log("Current Level: " + level);
            }
        }
    }
}
