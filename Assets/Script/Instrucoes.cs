using UnityEngine;
using UnityEngine.SceneManagement;

public class Instrucoes : MonoBehaviour
{
    public string menuSceneName = "GameStart"; 

    void OnGUI()
    {
        GUIStyle titleStyle = new GUIStyle();
        titleStyle.fontSize = 40;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.white;

        GUIStyle textStyle = new GUIStyle();
        textStyle.fontSize = 25;
        textStyle.alignment = TextAnchor.UpperLeft;
        textStyle.normal.textColor = Color.white;

        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 25;



        if (GUI.Button(
            new Rect(Screen.width / 2 - 100, Screen.height - 100, 200, 60),
            "Voltar",
            buttonStyle))
        {
            SceneManager.LoadScene(menuSceneName);
        }
    }
}