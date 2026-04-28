using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{
    public static LevelController instance;

    public int score = 0;
    public int lives = 2;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void ResetGame()
    {
        lives = 2;
        score = 0;
    }

    public void AddScore(int value)
    {
        score += value;
    }

    public void LoseLife()
    {
        lives--;

        if (lives <= 0)
        {
            GameOver();
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void GameOver()
    {
        SceneManager.LoadScene("GameOver");
    }

    public void GoToMenu()
    {
        ResetGame();
        SceneManager.LoadScene("GameStart");
    }

    public void RestartLevel()
    {
        ResetGame();
        SceneManager.LoadScene("Level_1");
    }

    public void LoadLevel2()
    {
        ResetGame(); 
        SceneManager.LoadScene("Level_2");
    }

    void OnGUI()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == "Vitoria_1" ||
            currentScene == "Vitoria2" ||
            currentScene == "GameOver" ||
            currentScene == "GameStart")
            return;

        GUIStyle style = new GUIStyle();
        style.fontSize = 30;
        style.normal.textColor = Color.yellow;

        GUI.Label(new Rect(20, 80, 200, 40), "Score: " + score, style);
        GUI.Label(new Rect(20, 120, 200, 40), "Vidas: " + lives, style);
    }
}