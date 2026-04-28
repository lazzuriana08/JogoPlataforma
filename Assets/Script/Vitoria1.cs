using UnityEngine;
using UnityEngine.SceneManagement;

public class Vitoria1 : MonoBehaviour
{
    void OnGUI()
    {

        GUIStyle titleStyle = new GUIStyle();
        titleStyle.fontSize = 50;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.green;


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
            new Rect(Screen.width - width - margin, Screen.height / 2 - 50, width, height),
            "Menu",
            buttonStyle))
        {
            SceneManager.LoadScene("GameStart");
        }

        if (GUI.Button(
            new Rect(Screen.width - width - margin, Screen.height / 2 + 30, width, height),
            "Próximo Level",
            buttonStyle))
        {
            LevelController.instance.LoadLevel2(); 
        }
    }
}