using UnityEngine;
using UnityEngine.SceneManagement;

public class Vitoria2 : MonoBehaviour
{
    void OnGUI()
    {
        GUIStyle textStyle = new GUIStyle();
        textStyle.fontSize = 30;
        textStyle.alignment = TextAnchor.UpperRight;
        textStyle.normal.textColor = Color.white;

        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 25;

        int width = 200;
        int height = 60;
        int margin = 20;

        GUI.Label(
            new Rect(Screen.width - 300 - margin, margin, 300, 60),
            "Score Final: " + LevelController.instance.score,
            textStyle
        );

        if (GUI.Button(
            new Rect(Screen.width - width - margin, margin + 70, width, height),
            "Menu",
            buttonStyle))
        {
            LevelController.instance.GoToMenu(); 
        }
    }
}