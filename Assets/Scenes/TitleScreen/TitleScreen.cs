using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    void Start()
    {
        
    }


    public void ClickStartGame()
    {

        SceneManager.LoadScene("MainScene");
    }

    public void ClickQuitGame()
    {
        Application.Quit();
    }
}
