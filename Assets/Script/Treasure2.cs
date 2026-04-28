using UnityEngine;
using UnityEngine.SceneManagement;

public class Treasure2 : MonoBehaviour
{
    public int value = 100;
    public string victorySceneName = "Vitoria_2"; 

    private bool collected = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !collected)
        {
            collected = true;

            LevelController.instance.AddScore(value);

            gameObject.SetActive(false);


            Invoke("LoadVictoryScene", 3f);
        }
    }

    void LoadVictoryScene()
    {
        SceneManager.LoadScene(victorySceneName);
    }
}