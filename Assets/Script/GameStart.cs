using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStart : MonoBehaviour
{
    public string gameSceneName = "Level_1";
    public string instructionsSceneName = "Instrucoes";

    void OnGUI()
    {
        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 30;

        int width = 200;
        int height = 60;

        int offsetX = 200; 


        if (GUI.Button(
            new Rect(Screen.width / 2 - width / 2 + offsetX, Screen.height / 2 - 80, width, height),
            "Começar",
            buttonStyle))
        {
            SceneManager.LoadScene(gameSceneName);
        }

        if (GUI.Button(
            new Rect(Screen.width / 2 - width / 2 + offsetX, Screen.height / 2 + 10, width, height),
            "Instruções",
            buttonStyle))
        {
            SceneManager.LoadScene(instructionsSceneName);
        }
    }
}