using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    void OnGUI()
    {
        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 25;

        int width = 200;
        int height = 60;
        int margin = 20;

        if (GUI.Button(
            new Rect(Screen.width - width - margin, margin, width, height),
            "Menu",
            buttonStyle))
        {
            LevelController.instance.GoToMenu(); 
        }
    }
}